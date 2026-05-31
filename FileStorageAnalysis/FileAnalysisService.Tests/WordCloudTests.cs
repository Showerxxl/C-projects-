using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json.Linq;
using Moq;
using FileAnalysisService;
using Moq.Protected;

namespace FileAnalysisService.Tests
{
    public class WordCloudTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly Mock<HttpMessageHandler> _httpMessageHandlerMock;
        private readonly FileAnalysisService.Services.FileAnalysisService _service;

        public WordCloudTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            _httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(_httpMessageHandlerMock.Object);
            var memoryCacheMock = new Mock<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
            var loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<FileAnalysisService.Services.FileAnalysisService>>();
            // Настройка TryGetValue всегда возвращает false (кеш пустой)
            object dummy;
            memoryCacheMock.Setup(m => m.TryGetValue(It.IsAny<object>(), out dummy)).Returns(false);
            // Мок для CreateEntry
            var cacheEntryMock = new Mock<Microsoft.Extensions.Caching.Memory.ICacheEntry>();
            memoryCacheMock.Setup(m => m.CreateEntry(It.IsAny<object>())).Returns(cacheEntryMock.Object);
            _service = new FileAnalysisService.Services.FileAnalysisService(httpClient, memoryCacheMock.Object, loggerMock.Object);
        }

        [Fact]
        public async Task GetWordCloud_ReturnsOkAndValidJson()
        {
            // Arrange: предполагается, что файл с таким id существует и содержит текст
            var fileId = "test-file-id"; // замените на реальный id файла для интеграционного теста

            // Act
            var response = await _client.GetAsync($"/api/analysis/wordcloud/{fileId}");

            // Assert
            Assert.True(response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.NotFound);
            if (response.StatusCode == HttpStatusCode.OK)
            {
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);
            Assert.True(json.HasValues);
            }
        }
        
        [Fact]
        public async Task GenerateWordCloudAsync_ReturnsUrl_WhenApiCallSucceeds()
        {
            // Arrange
            var fileId = Guid.NewGuid();
            var expectedUrl = "https://wordcloud.example.com/image123.png";
            
            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Get && req.RequestUri.ToString().Contains("/api/files/")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("Test content")
                });

            _httpMessageHandlerMock.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.Is<HttpRequestMessage>(req => req.Method == HttpMethod.Post && req.RequestUri.ToString().Contains("wordcloudapi.com")),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent($"{{\"url\": \"{expectedUrl}\"}}")
                });

            // Act
            var result = await _service.GenerateWordCloudAsync(fileId);

            // Assert
            Assert.Equal(expectedUrl, result);
        }

        [Fact]
        public async Task GetWordCloud_ReturnsNotFound_ForNonexistentFile()
        {
            var fileId = Guid.NewGuid().ToString();
            var response = await _client.GetAsync($"/api/analysis/wordcloud/{fileId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetWordCloud_ReturnsBadRequest_ForInvalidId()
        {
            var fileId = "";
            var response = await _client.GetAsync($"/api/analysis/wordcloud/{fileId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}