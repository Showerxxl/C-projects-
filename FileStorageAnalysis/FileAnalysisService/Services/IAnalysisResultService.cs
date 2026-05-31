using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FileAnalysisService.Models;

namespace FileAnalysisService.Services
{
    public interface IAnalysisResultService
    {
        Task SaveResult(Guid fileId, AnalysisResult result);
        Task<AnalysisResult> GetResult(Guid fileId);
        Task<IEnumerable<AnalysisResult>> GetHistory(Guid fileId);
    }
} 