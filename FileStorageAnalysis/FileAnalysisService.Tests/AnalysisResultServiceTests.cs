using FileAnalysisService.Models;
using FileAnalysisService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FileAnalysisService.Tests
{
    public class AnalysisResultServiceTests
    {
        private readonly FileDbContext _dbContext;
        private readonly AnalysisResultService _service;

        public AnalysisResultServiceTests()
        {
            var options = new DbContextOptionsBuilder<FileDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _dbContext = new FileDbContext(options);
            _service = new AnalysisResultService(_dbContext);
        }

        [Fact]
        public async Task SaveAnalysisResultAsync_ShouldSaveResult()
        {
            // Arrange
            var fileId = Guid.NewGuid();
            var resultJson = "{\"key\": \"value\"}";

            // Act
            await _service.SaveAnalysisResultAsync(fileId, resultJson);

            // Assert
            var savedResult = await _dbContext.AnalysisResults.FirstOrDefaultAsync(r => r.FileId == fileId);
            Assert.NotNull(savedResult);
            Assert.Equal(resultJson, savedResult.ResultJson);
        }

        [Fact]
        public async Task GetAnalysisResultAsync_ShouldReturnResult()
        {
            // Arrange
            var fileId = Guid.NewGuid();
            var resultJson = "{\"key\": \"value\"}";
            var analysisResult = new AnalysisResult
            {
                FileId = fileId,
                ResultJson = resultJson,
                AnalyzedAt = DateTime.UtcNow
            };
            _dbContext.AnalysisResults.Add(analysisResult);
            await _dbContext.SaveChangesAsync();

            // Act
            var result = await _service.GetAnalysisResultAsync(fileId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(resultJson, result.ResultJson);
        }

        [Fact]
        public async Task GetAnalysisHistoryAsync_ShouldReturnHistory()
        {
            // Arrange
            var fileId = Guid.NewGuid();
            var results = new List<AnalysisResult>
            {
                new AnalysisResult { FileId = fileId, ResultJson = "{\"key1\": \"value1\"}", AnalyzedAt = DateTime.UtcNow.AddHours(-1) },
                new AnalysisResult { FileId = fileId, ResultJson = "{\"key2\": \"value2\"}", AnalyzedAt = DateTime.UtcNow }
            };
            _dbContext.AnalysisResults.AddRange(results);
            await _dbContext.SaveChangesAsync();

            // Act
            var history = await _service.GetAnalysisHistoryAsync(fileId);

            // Assert
            Assert.Equal(2, history.Count);
            Assert.Equal("{\"key2\": \"value2\"}", history[0].ResultJson);
            Assert.Equal("{\"key1\": \"value1\"}", history[1].ResultJson);
        }
    }
} 