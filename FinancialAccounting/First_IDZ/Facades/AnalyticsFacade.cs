using System;
using System.Collections.Generic;

namespace FinanceApp.Facades
{
    public class AnalyticsFacade
    {
        private OperationFacade operationFacade;
        private CategoryFacade categoryFacade;

        public AnalyticsFacade(OperationFacade operationFacade, CategoryFacade categoryFacade)
        {
            this.operationFacade = operationFacade;
            this.categoryFacade = categoryFacade;
        }

        public double CalculateIncomeExpenseDifference(DateTime startDate, DateTime endDate)
        {
            var operations = operationFacade.ListOperations();
            double diff = 0.0;
            foreach (var op in operations)
            {
                if (op.Date >= startDate && op.Date <= endDate)
                {
                    diff += (op.Type == "income") ? op.Amount : -op.Amount;
                }
            }
            return diff;
        }

        public Dictionary<string, double> GroupByCategory()
        {
            var operations = operationFacade.ListOperations();
            var grouped = new Dictionary<string, double>();
            foreach (var op in operations)
            {
                var category = categoryFacade.GetCategory(op.CategoryId);
                if (category != null)
                {
                    if (!grouped.ContainsKey(category.Name))
                        grouped[category.Name] = 0.0;
                    grouped[category.Name] += (op.Type == "income") ? op.Amount : -op.Amount;
                }
            }
            return grouped;
        }
    }
}