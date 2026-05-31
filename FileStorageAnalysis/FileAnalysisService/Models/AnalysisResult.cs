using System;
using System.ComponentModel.DataAnnotations;

namespace FileAnalysisService.Models
{
    public class AnalysisResult
    {
        [Key]
        public int Id { get; set; }
        public Guid FileId { get; set; }
        public int WordCount { get; set; }
        public int UniqueWordsCount { get; set; }
        public double AverageWordLength { get; set; }
        public DateTime Timestamp { get; set; }
    }
}