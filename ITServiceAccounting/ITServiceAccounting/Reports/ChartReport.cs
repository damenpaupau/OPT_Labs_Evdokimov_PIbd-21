using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITServiceAccounting.interfaces;

namespace ITServiceAccounting.Reports
{
    public class ChartReport
    {
        private readonly IContractRepository _contractRepo;

        public ChartReport(IContractRepository contractRepo)
        {
            _contractRepo = contractRepo;
        }

        public List<(string Caption, double Value)> GetChartData(DateTime date)
        {
            var targetDate = date.Date;

            return _contractRepo.GetAll()
                .Where(c => c.StartDate.Date == targetDate)
                .GroupBy(c => c.Client?.Name ?? "Не указана")
                .Select(group => (
                    Caption: $"{group.Key} ({group.Sum(c => c.TotalAmount):N2} руб.)",
                    Value: (double)group.Sum(c => c.TotalAmount)
                ))
                .Where(item => item.Value > 0)
                .ToList();
        }

        public void CreateReport(string filePath, DateTime date)
        {
            var chartData = GetChartData(date);

            new PdfBuilder()
                .AddPieChart($"Распределение суммы договоров по организациям на {date:dd.MM.yyyy}", chartData)
                .Save(filePath);
        }
    }
}
