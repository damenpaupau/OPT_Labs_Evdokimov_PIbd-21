using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITServiceAccounting.interfaces;
using ITServiceAccounting.Models;
using System.Globalization;

namespace ITServiceAccounting.Reports
{
    public class TableReport
    {
        private readonly IContractRepository _contractRepo;

        public TableReport(IContractRepository contractRepo)
        {
            _contractRepo = contractRepo;
        }

        public void CreateReport(string filePath, Service selectedService, DateTime startDate, DateTime endDate)
        {
            var from = startDate.Date;
            var to = endDate.Date;

            // Загружаем все договоры со связанными услугами, клиентами и исполнителями
            var allContracts = _contractRepo.GetAll();

            // Операция 1: Заключение (старт) договоров с выбранной услугой за период
            var startedContracts = allContracts
                .Where(c => c.StartDate.Date >= from
                         && c.StartDate.Date <= to
                         && c.ContractServices.Any(cs => cs.ServiceId == selectedService.Id))
                .Select(c =>
                {
                    var linkedService = c.ContractServices
                        .FirstOrDefault(cs => cs.ServiceId == selectedService.Id)?.Service ?? selectedService;

                    return new
                    {
                        EventDate = c.StartDate.Date,
                        OperationType = "Заключение договора",
                        ClientName = c.Client?.Name ?? "-",
                        ExecutorName = c.ResponsibleExecutor?.FullName ?? "-",
                        ServiceCost = linkedService.BaseCost,
                        ContractAmount = c.TotalAmount
                    };
                });

            // Операция 2: Завершение договоров с выбранной услугой за период
            var endedContracts = allContracts
                .Where(c => c.EndDate.Date >= from
                         && c.EndDate.Date <= to
                         && c.ContractServices.Any(cs => cs.ServiceId == selectedService.Id))
                .Select(c =>
                {
                    var linkedService = c.ContractServices
                        .FirstOrDefault(cs => cs.ServiceId == selectedService.Id)?.Service ?? selectedService;

                    return new
                    {
                        EventDate = c.EndDate.Date,
                        OperationType = "Завершение договора",
                        ClientName = c.Client?.Name ?? "-",
                        ExecutorName = c.ResponsibleExecutor?.FullName ?? "-",
                        ServiceCost = linkedService.BaseCost,
                        ContractAmount = c.TotalAmount
                    };
                });

            // Объединяем выборки через Union и сортируем в хронологическом порядке
            var operations = startedContracts
                .Union(endedContracts)
                .OrderBy(x => x.EventDate)
                .ToList();

            string[] headers =
            {
                "Дата",
                "Операция",
                "Организация-заказчик",
                "Ответственный исполнитель",
                "Базовая стоимость услуги, руб.",
                "Общая сумма договора, руб."
            };

            bool[] numericColumns = { false, false, false, false, true, true };

            using var builder = new ExcelBuilder(filePath, "Движение по услуге");

            builder.AddTitle(
                $"Сводка по услуге «{selectedService.Name}» за период с {from:dd.MM.yyyy} по {to:dd.MM.yyyy}",
                headers.Length);

            builder.AddHeaderRow(headers);

            foreach (var op in operations)
            {
                builder.AddDataRow(new[]
                {
                    op.EventDate.ToString("dd.MM.yyyy"),
                    op.OperationType,
                    op.ClientName,
                    op.ExecutorName,
                    op.ServiceCost.ToString("F2", CultureInfo.InvariantCulture),
                    op.ContractAmount.ToString("F2", CultureInfo.InvariantCulture)
                }, numericColumns);
            }

            // Итоговая строка "Всего" с подсчетом сумм через .Sum()
            decimal totalServiceCost = operations.Sum(x => x.ServiceCost);
            decimal totalContractAmount = operations.Sum(x => x.ContractAmount);

            builder.AddTotalRow(new[]
            {
                "Всего",
                $"Операций: {operations.Count}",
                string.Empty,
                string.Empty,
                totalServiceCost.ToString("F2", CultureInfo.InvariantCulture),
                totalContractAmount.ToString("F2", CultureInfo.InvariantCulture)
            }, numericColumns);

            builder.Save();
        }
    }
}
