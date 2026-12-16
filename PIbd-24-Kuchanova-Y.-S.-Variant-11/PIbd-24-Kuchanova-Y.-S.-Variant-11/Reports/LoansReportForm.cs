using System;
using System.Windows.Forms;

namespace LibraryApp.Reports
{
    public partial class LoansReportForm : Form
    {
        private readonly LoansReport _report;

        public LoansReportForm(LoansReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Документ PDF (*.pdf)|*.pdf";
                saveFileDialog.FileName = "Распределение выдач по тематикам.pdf";
                saveFileDialog.DefaultExt = "pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _report.Generate(saveFileDialog.FileName, dtpDate.Value.Date);

                        MessageBox.Show("Отчет успешно сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Не удалось сформировать отчет.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}