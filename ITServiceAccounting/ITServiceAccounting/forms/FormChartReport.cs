using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ITServiceAccounting.Reports;

namespace ITServiceAccounting.forms
{
    public partial class FormChartReport : Form
    {
        private readonly ChartReport _chartReport;

        public FormChartReport(ChartReport chartReport)
        {
            InitializeComponent();
            _chartReport = chartReport;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            var selectedDate = dtpDate.Value.Date;

            // Проверяем, есть ли данные на выбранную дату, чтобы не строить пустую диаграмму
            var data = _chartReport.GetChartData(selectedDate);
            if (data.Count == 0)
            {
                MessageBox.Show(
                    $"На дату {selectedDate:dd.MM.yyyy} не найдено заключённых договоров для построения диаграммы.",
                    "Нет данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Pdf Files | *.pdf",
                DefaultExt = "pdf",
                FileName = $"Диаграмма_договоров_{selectedDate:dd_MM_yyyy}.pdf"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _chartReport.CreateReport(saveDialog.FileName, selectedDate);

                MessageBox.Show(
                    "PDF-отчет с круговой диаграммой успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при формировании PDF-отчета: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
