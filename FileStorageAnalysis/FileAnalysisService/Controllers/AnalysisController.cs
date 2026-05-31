using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using FileAnalysisService.Services;
using FileAnalysisService.Models;
using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace FileAnalysisService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IFileAnalysisService _fileAnalysisService;
        private readonly IAnalysisResultService _analysisResultService;
        private readonly ILogger<AnalysisController> _logger;

        public AnalysisController(
            IFileAnalysisService fileAnalysisService,
            IAnalysisResultService analysisResultService,
            ILogger<AnalysisController> logger)
        {
            _fileAnalysisService = fileAnalysisService;
            _analysisResultService = analysisResultService;
            _logger = logger;
        }

        [HttpPost("analyze/{fileId}")]
        public async Task<IActionResult> AnalyzeFile(string fileId)
        {
            if (!Guid.TryParse(fileId, out var guid))
                return BadRequest("Некорректный идентификатор файла");
            try
            {
                _logger.LogInformation($"Начало анализа файла с ID: {guid}");
                
                var content = await _fileAnalysisService.GetFileContent(guid);
                if (content == null)
                {
                    _logger.LogWarning($"Файл с ID {guid} не найден");
                    return NotFound("Файл не найден");
                }

                _logger.LogInformation($"Получено содержимое файла с ID: {guid}");
                
                var result = await _fileAnalysisService.AnalyzeContent(content);
                await _analysisResultService.SaveResult(guid, result);

                _logger.LogInformation($"Анализ файла с ID {guid} успешно завершен");
                
                return Ok(new { FileId = fileId, Status = "Анализ завершён", Result = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при анализе файла с ID {guid}");
                return StatusCode(500, "Внутренняя ошибка сервера при анализе файла");
            }
        }

        [HttpGet("compare/{fileId1}/{fileId2}")]
        public async Task<IActionResult> CompareFiles(string fileId1, string fileId2)
        {
            if (!Guid.TryParse(fileId1, out var guid1) || !Guid.TryParse(fileId2, out var guid2))
                return BadRequest("Некорректные идентификаторы файлов");
            try
            {
                var content1 = await _fileAnalysisService.GetFileContent(guid1);
                var content2 = await _fileAnalysisService.GetFileContent(guid2);
                if (content1 == null || content2 == null)
                    return BadRequest("Не удалось получить содержимое файлов");
                var result = await _fileAnalysisService.CompareContents(content1, content2);
                return Ok(new { FileId1 = fileId1, FileId2 = fileId2, Result = result });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("result/{fileId}")]
        public async Task<IActionResult> GetAnalysisResult(string fileId)
        {
            if (!Guid.TryParse(fileId, out var guid))
                return BadRequest("Некорректный идентификатор файла");
            try
            {
                var result = await _analysisResultService.GetResult(guid);
                if (result == null)
                    return NotFound("Результат анализа не найден");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка получения результата: {ex.Message}");
            }
        }

        [HttpGet("history/{fileId}")]
        public async Task<IActionResult> GetAnalysisHistory(string fileId)
        {
            if (!Guid.TryParse(fileId, out var guid))
                return BadRequest("Некорректный идентификатор файла");
            try
            {
                var history = await _analysisResultService.GetHistory(guid);
                return Ok(history);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка получения истории: {ex.Message}");
            }
        }
        [HttpGet("wordcloud/{fileId}")]
        public async Task<IActionResult> GetWordCloud(string fileId)
        {
            if (!Guid.TryParse(fileId, out var guid))
                return BadRequest("Некорректный идентификатор файла");
            try
            {
                var result = await _fileAnalysisService.GenerateWordCloud(guid);
                if (string.IsNullOrEmpty(result))
                    return NotFound("Не удалось сгенерировать облако слов");
                return Ok(new { FileId = fileId, WordCloudUrl = result });
            }
            catch (Exception ex)
            {
                return BadRequest($"Ошибка генерации облака слов: {ex.Message}");
            }
        }
    }
}