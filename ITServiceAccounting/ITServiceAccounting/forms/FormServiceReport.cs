using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ITServiceAccounting.interfaces;
using ITServiceAccounting.Models;
using ITServiceAccounting.Reports;

namespace ITServiceAccounting.forms
{
    public partial class FormServiceReport : Form
    {
        private readonly TableReport _tableReport;
        private readonly IServiceRepository _serviceRepo;

        public FormServiceReport(TableReport tableReport, IServiceRepository serviceRepo)
        {
            InitializeComponent();
            _tableReport = tableReport;
            _serviceRepo = serviceRepo;
        }

        private void FormServiceReport_Load(object sender, EventArgs e)
        {
            cmbService.DataSource = _serviceRepo.GetAll();
            cmbService.DisplayMember = "Name";
            cmbService.ValueMember = "Id";

            dtpStartDate.Value = DateTime.Today.AddMonths(-1);
            dtpEndDate.Value = DateTime.Today;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbService.SelectedItem is not Service selectedService)
            {
                MessageBox.Show(
                    "Выберите услугу из справочника.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "Дата окончания периода не может быть меньше даты начала.",
                    "Ошибка диапазона дат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Excel Files | *.xlsx",
                DefaultExt = "xlsx",
                FileName = $"Отчет_по_услуге_{selectedService.Name}.xlsx"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _tableReport.CreateReport(
                    saveDialog.FileName,
                    selectedService,
                    dtpStartDate.Value,
                    dtpEndDate.Value);

                MessageBox.Show(
                    "Excel-отчет успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при формировании Excel-отчета: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
