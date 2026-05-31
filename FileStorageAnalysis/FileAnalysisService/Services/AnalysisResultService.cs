using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FileAnalysisService.Models;
using FileAnalysisService.Data;

namespace FileAnalysisService.Services
{
    public class AnalysisResultService : IAnalysisResultService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AnalysisResultService> _logger;

        public AnalysisResultService(
            ApplicationDbContext context,
            ILogger<AnalysisResultService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SaveResult(Guid fileId, AnalysisResult result)
        {
            try
            {
                _logger.LogInformation($"Сохранение результата анализа для файла с ID: {fileId}");
                var analysisResult = new AnalysisResult
                {
                    FileId = fileId,
                    WordCount = result.WordCount,
                    UniqueWordsCount = result.UniqueWordsCount,
                    AverageWordLength = result.AverageWordLength,
                    Timestamp = DateTime.UtcNow
                };

                _context.AnalysisResults.Add(analysisResult);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Результат анализа для файла с ID {fileId} успешно сохранен");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при сохранении результата анализа для файла с ID {fileId}");
                throw;
            }
        }

        public async Task<AnalysisResult> GetResult(Guid fileId)
        {
            try
            {
                _logger.LogInformation($"Получение результата анализа для файла с ID: {fileId}");
                var result = await _context.AnalysisResults
                    .Where(r => r.FileId == fileId)
                    .OrderByDescending(r => r.Timestamp)
                    .FirstOrDefaultAsync();

                if (result == null)
                {
                    _logger.LogWarning($"Результат анализа для файла с ID {fileId} не найден");
                    return null;
                }

                _logger.LogInformation($"Результат анализа для файла с ID {fileId} успешно получен");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении результата анализа для файла с ID {fileId}");
                throw;
            }
        }

        public async Task<IEnumerable<AnalysisResult>> GetHistory(Guid fileId)
        {
            try
            {
                _logger.LogInformation($"Получение истории анализа для файла с ID: {fileId}");
                var history = await _context.AnalysisResults
                    .Where(r => r.FileId == fileId)
                    .OrderByDescending(r => r.Timestamp)
                    .ToListAsync();

                _logger.LogInformation($"История анализа для файла с ID {fileId} успешно получена. Количество записей: {history.Count}");
                return history;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении истории анализа для файла с ID {fileId}");
                throw;
            }
        }
    }
}