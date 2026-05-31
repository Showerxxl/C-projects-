using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using FileAnalysisService.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Moq.Protected;
using System.Threading;

namespace FileAnalysisService.Tests
{
    public class FileAnalysisServiceUnitTests
    {
        private Services.FileAnalysisService CreateService(HttpClient? httpClient = null, IMemoryCache? cache = null)
        {
            var logger = new Mock<ILogger<Services.FileAnalysisService>>();
            return new Services.FileAnalysisService(
                httpClient ?? new HttpClient(),
                cache ?? new Mock<IMemoryCache>().Object,
                logger.Object
            );
        }

        [Fact]
        public async Task AnalyzeContent_ReturnsCorrectWordCount()
        {
            var service = CreateService();
            var text = "hello world hello";
            var resultJson = await service.AnalyzeContent(text);
            Assert.Contains("\"WordCount\":3", resultJson);
            Assert.Contains("\"UniqueWords\":2", resultJson);
        }

        [Fact]
        public async Task CompareContents_ReturnsCorrectSimilarity()
        {
            var service = CreateService();
            var text1 = "apple banana apple";
            var text2 = "banana orange apple";
            var resultJson = await service.CompareContents(text1, text2);
            Assert.Contains("\"CommonWords\":2", resultJson);
            Assert.Contains("\"UniqueWords1\":0", resultJson);
            Assert.Contains("\"UniqueWords2\":1", resultJson);
        }

        [Fact]
        public async Task CompareContents_ThrowsOnNull()
        {
            var service = CreateService();
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.CompareContents(null, "abc"));
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.CompareContents("abc", null));
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsCachedUrl_WhenCacheHit()
        {
            var cache = new Mock<IMemoryCache>();
            var cacheEntry = new Mock<ICacheEntry>();
            string? cachedUrl = "https://example.com/cached.png";
            object? cachedValue = cachedUrl;
            cache.Setup(c => c.TryGetValue(It.IsAny<object>(), out cachedValue)).Returns(true);
            var service = CreateService(cache: cache.Object);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Equal(cachedUrl, result);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsNull_WhenFileContentIsEmpty()
        {
            var httpClient = new Mock<HttpClient>();
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("") });
            var client = new HttpClient(handler.Object);
            var service = CreateService(httpClient: client);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Null(result);
        }

        [Fact]
        public async Task GetFileContentAsync_ReturnsContent_WhenRequestSucceeds()
        {
            var handler = new Mock<HttpMessageHandler>();
            var expectedContent = "Test content";
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent(expectedContent) });
            var client = new HttpClient(handler.Object);
            var service = CreateService(httpClient: client);
            var fileId = Guid.NewGuid();
            var result = await service.GetFileContentAsync(fileId);
            Assert.Equal(expectedContent, result);
        }

        [Fact]
        public async Task GetFileContentAsync_ReturnsNull_WhenRequestFails()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ThrowsAsync(new HttpRequestException());
            var client = new HttpClient(handler.Object);
            var service = CreateService(httpClient: client);
            var fileId = Guid.NewGuid();
            var result = await service.GetFileContentAsync(fileId);
            Assert.Null(result);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsUrl_WhenApiCallSucceeds()
        {
            var handler = new Mock<HttpMessageHandler>();
            var expectedUrl = "https://example.com/wordcloud.png";
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("Test content") });
            
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage 
                { 
                    Content = new StringContent($"{{\"url\":\"{expectedUrl}\"}}") 
                });
            
            var client = new HttpClient(handler.Object);
            var cache = new Mock<IMemoryCache>();
            var cacheEntry = new Mock<ICacheEntry>();
            cache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntry.Object);
            var service = CreateService(httpClient: client, cache: cache.Object);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Equal(expectedUrl, result);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsNull_WhenApiCallFails()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("Test content") });
            
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { StatusCode = System.Net.HttpStatusCode.BadRequest });
            
            var client = new HttpClient(handler.Object);
            var service = CreateService(httpClient: client);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Null(result);
        }

        [Fact]
        public async Task AnalyzeContent_ReturnsZero_WhenContentIsEmpty()
        {
            var service = CreateService();
            var resultJson = await service.AnalyzeContent("");
            Assert.Contains("\"WordCount\":0", resultJson);
            Assert.Contains("\"UniqueWords\":0", resultJson);
            Assert.Contains("\"AverageWordLength\":0", resultJson);
        }

        [Fact]
        public async Task AnalyzeContent_HandlesSpecialCharacters()
        {
            var service = CreateService();
            var text = "hello, world! hello... world?";
            var resultJson = await service.AnalyzeContent(text);
            Assert.Contains("\"WordCount\":4", resultJson);
            Assert.Contains("\"UniqueWords\":2", resultJson);
        }

        [Fact]
        public async Task CompareContents_HandlesEmptyStrings()
        {
            var service = CreateService();
            var resultJson = await service.CompareContents("", "");
            Assert.Contains("\"SimilarityPercentage\":0", resultJson);
            Assert.Contains("\"CommonWords\":0", resultJson);
            Assert.Contains("\"UniqueWords1\":0", resultJson);
            Assert.Contains("\"UniqueWords2\":0", resultJson);
        }

        [Fact]
        public async Task CompareContents_HandlesOneEmptyString()
        {
            var service = CreateService();
            var resultJson = await service.CompareContents("hello world", "");
            Assert.Contains("\"SimilarityPercentage\":0", resultJson);
            Assert.Contains("\"CommonWords\":0", resultJson);
            Assert.Contains("\"UniqueWords1\":2", resultJson);
            Assert.Contains("\"UniqueWords2\":0", resultJson);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsNull_WhenApiReturnsInvalidJson()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("Test content") });
            
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage 
                { 
                    Content = new StringContent("invalid json") 
                });
            
            var client = new HttpClient(handler.Object);
            var cache = new Mock<IMemoryCache>();
            var cacheEntry = new Mock<ICacheEntry>();
            cache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntry.Object);
            var service = CreateService(httpClient: client, cache: cache.Object);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Null(result);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsNull_WhenApiReturnsEmptyJson()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("Test content") });
            
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage 
                { 
                    Content = new StringContent("{}") 
                });
            
            var client = new HttpClient(handler.Object);
            var cache = new Mock<IMemoryCache>();
            var cacheEntry = new Mock<ICacheEntry>();
            cache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntry.Object);
            var service = CreateService(httpClient: client, cache: cache.Object);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.Null(result);
        }

        [Fact]
        public async Task AnalyzeContent_HandlesLongWords()
        {
            var service = CreateService();
            var text = "supercalifragilisticexpialidocious pneumonoultramicroscopicsilicovolcanoconiosis";
            var resultJson = await service.AnalyzeContent(text);
            Assert.Contains("\"WordCount\":2", resultJson);
            Assert.Contains("\"UniqueWords\":2", resultJson);
            Assert.Contains("\"AverageWordLength\":39.5", resultJson);
        }

        [Fact]
        public async Task CompareContents_Returns100Percent_WhenContentsAreIdentical()
        {
            var service = CreateService();
            var text = "hello world";
            var resultJson = await service.CompareContents(text, text);
            Assert.Contains("\"SimilarityPercentage\":100", resultJson);
            Assert.Contains("\"CommonWords\":2", resultJson);
            Assert.Contains("\"UniqueWords1\":0", resultJson);
            Assert.Contains("\"UniqueWords2\":0", resultJson);
        }

        [Fact]
        public async Task CompareContents_HandlesCaseInsensitive()
        {
            var service = CreateService();
            var text1 = "Hello World";
            var text2 = "hello world";
            var resultJson = await service.CompareContents(text1, text2);
            Assert.Contains("\"SimilarityPercentage\":100", resultJson);
            Assert.Contains("\"CommonWords\":2", resultJson);
            Assert.Contains("\"UniqueWords1\":0", resultJson);
            Assert.Contains("\"UniqueWords2\":0", resultJson);
        }

        [Fact]
        public async Task GenerateWordCloudAsync_IgnoresShortWords()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage { Content = new StringContent("a b c hello world") });
            
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage 
                { 
                    Content = new StringContent("{\"url\":\"https://example.com/wordcloud.png\"}") 
                });
            
            var client = new HttpClient(handler.Object);
            var cache = new Mock<IMemoryCache>();
            var cacheEntry = new Mock<ICacheEntry>();
            cache.Setup(c => c.CreateEntry(It.IsAny<object>())).Returns(cacheEntry.Object);
            var service = CreateService(httpClient: client, cache: cache.Object);
            var fileId = Guid.NewGuid();
            var result = await service.GenerateWordCloudAsync(fileId);
            Assert.NotNull(result);
        }

        [Fact]
        public async Task CompareContents_HandlesPartialMatch()
        {
            var service = CreateService();
            var text1 = "apple banana orange";
            var text2 = "banana orange grape";
            var resultJson = await service.CompareContents(text1, text2);
            Assert.Contains("\"SimilarityPercentage\":66.66666666666667", resultJson);
            Assert.Contains("\"CommonWords\":2", resultJson);
            Assert.Contains("\"UniqueWords1\":1", resultJson);
            Assert.Contains("\"UniqueWords2\":1", resultJson);
        }

        [Fact]
        public async Task GetFileContentAsync_ReturnsNull_WhenUrlIsInvalid()
        {
            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ThrowsAsync(new HttpRequestException("Invalid URL"));
            
            var client = new HttpClient(handler.Object);
            var service = CreateService(httpClient: client);
            var fileId = Guid.NewGuid();
            var result = await service.GetFileContentAsync(fileId);
            Assert.Null(result);
        }
    }
}
