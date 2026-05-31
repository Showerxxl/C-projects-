using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace FileAnalysisService.Tests
{
    public class AnalysisControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public AnalysisControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostAnalyzeFile_ReturnsNotFound_OnInvalidId()
        {
            var response = await _client.PostAsync($"/api/analysis/analyze/invalid-guid", null);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostCompareFiles_ReturnsNotFound_OnInvalidIds()
        {
            var response = await _client.PostAsync($"/api/analysis/compare/invalid1/invalid2", null);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task PostGenerateWordCloud_ReturnsNotFound_OnInvalidId()
        {
            var response = await _client.PostAsync($"/api/analysis/wordcloud/invalid-guid", null);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetAnalysisHistory_ReturnsNotFound_OnInvalidId()
        {
            var response = await _client.GetAsync($"/api/analysis/history/invalid-guid");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
} 