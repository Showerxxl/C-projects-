using System;
using System.Threading.Tasks;
using FileAnalysisService.Models;

namespace FileAnalysisService.Services
{
    public interface IFileAnalysisService
    {
        Task<string> GetFileContent(Guid fileId);
        Task<AnalysisResult> AnalyzeContent(string content);
        Task<ComparisonResult> CompareContents(string content1, string content2);
        Task<string> GenerateWordCloud(Guid fileId);
    }
} 