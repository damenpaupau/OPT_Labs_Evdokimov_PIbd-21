using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITServiceAccounting.interfaces;

namespace ITServiceAccounting.Reports
{
    public class DocReport
    {
        private readonly IServiceRepository _serviceRepo;
        private readonly IExecutorRepository _executorRepo;
        private readonly IOrganizationRepository _orgRepo;

        public DocReport(
            IServiceRepository serviceRepo,
            IExecutorRepository executorRepo,
            IOrganizationRepository orgRepo)
        {
            _serviceRepo = serviceRepo;
            _executorRepo = executorRepo;
            _orgRepo = orgRepo;
        }

        public void CreateReport(string filePath, bool includeServices, bool includeExecutors, bool includeOrganizations)
        {
            using var builder = new WordBuilder(filePath);

            if (includeServices)
            {
                var services = _serviceRepo.GetAll();
                var tableData = new List<string[]>
                {
                    new[] { "Название услуги", "Категория", "Базовая стоимость (руб.)" }
                };
                tableData.AddRange(services.Select(s => new[]
                {
                    s.Name,
                    s.Category.ToString(),
                    s.BaseCost.ToString("N2")
                }));

                builder.AddHeader("Справочник: Услуги")
                       .AddTable(tableData);
            }

            if (includeExecutors)
            {
                var executors = _executorRepo.GetAll();
                var tableData = new List<string[]>
                {
                    new[] { "ФИО исполнителя", "Должность" }
                };
                tableData.AddRange(executors.Select(e => new[]
                {
                    e.FullName,
                    e.Position
                }));

                builder.AddHeader("Справочник: Исполнители")
                       .AddTable(tableData);
            }

            if (includeOrganizations)
            {
                var organizations = _orgRepo.GetAll();
                var tableData = new List<string[]>
                {
                    new[] { "Наименование организации", "ИНН", "Контактное лицо" }
                };
                tableData.AddRange(organizations.Select(o => new[]
                {
                    o.Name,
                    o.Inn,
                    o.ContactPerson
                }));

                builder.AddHeader("Справочник: Организации")
                       .AddTable(tableData);
            }

            builder.Save();
        }
    }
}
