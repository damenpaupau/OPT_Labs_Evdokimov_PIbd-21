using ITServiceAccounting.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITServiceAccounting.forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly DocReport _docReport;

        public FormDirectoryReport(DocReport docReport)
        {
            InitializeComponent();
            _docReport = docReport;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!chkServices.Checked && !chkExecutors.Checked && !chkOrganizations.Checked)
            {
                MessageBox.Show(
                    "Выберите хотя бы один справочник для формирования отчета.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var saveDialog = new SaveFileDialog
            {
                Filter = "Docx Files | *.docx",
                DefaultExt = "docx",
                FileName = "Справочники.docx"
            };

            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _docReport.CreateReport(
                    saveDialog.FileName,
                    chkServices.Checked,
                    chkExecutors.Checked,
                    chkOrganizations.Checked);

                MessageBox.Show(
                    "Word-отчет успешно сформирован!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при формировании отчета: {ex.Message}",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
