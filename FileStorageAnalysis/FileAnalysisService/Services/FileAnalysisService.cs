using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using FileAnalysisService.Models;

namespace FileAnalysisService.Services
{
    public class FileAnalysisService : IFileAnalysisService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<FileAnalysisService> _logger;
        private readonly string _fileStoringServiceUrl;
        
        public FileAnalysisService(
            HttpClient httpClient, 
            IMemoryCache cache, 
            ILogger<FileAnalysisService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
            _fileStoringServiceUrl = configuration["FileStoringService:BaseUrl"] ?? "http://filestoringservice:5001";
        }

        public async Task<string> GetFileContent(Guid fileId)
        {
            try
            {
                _logger.LogInformation($"Получение содержимого файла с ID: {fileId}");
                var response = await _httpClient.GetAsync($"/api/file/{fileId}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation($"Содержимое файла с ID {fileId} успешно получено");
                    return content;
                }
                _logger.LogWarning($"Не удалось получить содержимое файла с ID {fileId}. Статус: {response.StatusCode}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении содержимого файла с ID {fileId}");
                return null;
            }
        }

        public async Task<AnalysisResult> AnalyzeContent(string content)
        {
            try
            {
                _logger.LogInformation("Начало анализа содержимого");
                var words = content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var uniqueWords = words.Distinct();
                var averageLength = words.Average(w => w.Length);

                var result = new AnalysisResult
                {
                    WordCount = words.Length,
                    UniqueWordsCount = uniqueWords.Count(),
                    AverageWordLength = averageLength
                };

                _logger.LogInformation($"Анализ завершен. Слов: {result.WordCount}, уникальных слов: {result.UniqueWordsCount}, средняя длина: {result.AverageWordLength}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при анализе содержимого");
                throw;
            }
        }

        public async Task<ComparisonResult> CompareContents(string content1, string content2)
        {
            try
            {
                _logger.LogInformation("Начало сравнения содержимого");
                var words1 = content1.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Distinct();
                var words2 = content2.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Distinct();

                var commonWords = words1.Intersect(words2).ToList();
                var uniqueWords1 = words1.Except(words2).ToList();
                var uniqueWords2 = words2.Except(words1).ToList();

                var similarity = (double)commonWords.Count / (words1.Count() + words2.Count() - commonWords.Count) * 100;

                var result = new ComparisonResult
                {
                    SimilarityPercentage = similarity,
                    CommonWords = commonWords,
                    UniqueWordsInFirst = uniqueWords1,
                    UniqueWordsInSecond = uniqueWords2
                };

                _logger.LogInformation($"Сравнение завершено. Схожесть: {result.SimilarityPercentage}%");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сравнении содержимого");
                throw;
            }
        }

        public async Task<string> GenerateWordCloud(Guid fileId)
        {
            try
            {
                _logger.LogInformation($"Генерация облака слов для файла с ID: {fileId}");
                var content = await GetFileContent(fileId);
                if (content == null)
                {
                    _logger.LogWarning($"Не удалось получить содержимое файла с ID {fileId} для генерации облака слов");
                    return null;
                }

                // Здесь должна быть реальная логика генерации облака слов
                // Сейчас просто возвращаем заглушку
                _logger.LogInformation($"Облако слов для файла с ID {fileId} сгенерировано");
                return "wordcloud.png";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при генерации облака слов для файла с ID {fileId}");
                return null;
            }
        }

        public async Task<string?> GenerateWordCloudAsync(Guid fileId)
        {
            if (_cache.TryGetValue(fileId, out string? cachedUrl))
            {
                _logger.LogInformation("Returning cached word cloud for file {FileId}", fileId);
                return cachedUrl;
            }
            
            var content = await GetFileContentAsync(fileId);
            if (string.IsNullOrWhiteSpace(content))
            {
                _logger.LogWarning("Empty content for file {FileId}", fileId);
                return null;
            }
            // Подсчёт частот слов
            var words = content.Split(new[] { ' ', '\n', '\r', '\t', ',', '.', ';', ':', '!', '?', '"', '\'', '(', ')', '[', ']', '{', '}', '<', '>', '/', '\\', '|', '-', '_', '=' }, StringSplitOptions.RemoveEmptyEntries);
            var freq = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var word in words)
            {
                var w = word.Trim();
                if (w.Length < 2) continue;
                if (freq.ContainsKey(w)) freq[w]++;
                else freq[w] = 1;
            }
            // Формируем payload для внешнего API
            var payload = new { words = freq };
            var json = JsonSerializer.Serialize(payload);
            var httpContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            // Пример: обращение к внешнему Word Cloud API (замените на реальный URL и параметры)
            var response = await _httpClient.PostAsync("https://api.wordcloudapi.com/generate", httpContent);
            if (!response.IsSuccessStatusCode)
                return null;
            // Ожидаем, что API вернёт ссылку на изображение облака слов
            var resultJson = await response.Content.ReadAsStringAsync();
            try
            {
            using var doc = JsonDocument.Parse(resultJson);
            if (doc.RootElement.TryGetProperty("url", out var urlProp))
            {
                var url = urlProp.GetString();
                _cache.Set(fileId, url, TimeSpan.FromMinutes(30));
                _logger.LogInformation("Word cloud generated for file {FileId}", fileId);
                return url;
                }
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse JSON response for file {FileId}", fileId);
                return null;
            }
            
            _logger.LogError("Failed to generate word cloud for file {FileId}", fileId);
            return null;
        }

        public async Task<string?> GetFileContentAsync(Guid fileId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_fileStoringServiceUrl}/api/file/{fileId}");
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;
                response.EnsureSuccessStatusCode();
                var bytes = await response.Content.ReadAsByteArrayAsync();
                return System.Text.Encoding.UTF8.GetString(bytes);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to get file content for file {FileId}", fileId);
                return null;
            }
        }
    }
}