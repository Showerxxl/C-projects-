using System.Collections.Generic;

namespace FileAnalysisService.Models
{
    public class ComparisonResult
    {
        public ComparisonResult()
        {
            CommonWords = new List<string>();
            UniqueWordsInFirst = new List<string>();
            UniqueWordsInSecond = new List<string>();
        }

        public double SimilarityPercentage { get; set; }
        public List<string> CommonWords { get; set; }
        public List<string> UniqueWordsInFirst { get; set; }
        public List<string> UniqueWordsInSecond { get; set; }
    }
} 