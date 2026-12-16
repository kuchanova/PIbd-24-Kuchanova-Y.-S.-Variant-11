using System;
using System.Windows.Forms;

namespace LibraryApp.Reports
{
    public partial class LibrariansReportForm : Form
    {
        private readonly LibrariansReport _report;

        public LibrariansReportForm(LibrariansReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value.Date > dtpFinishDate.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Документ Excel (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "Отчет о работе библиотекарей.xlsx";
                saveFileDialog.DefaultExt = "xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _report.Generate(saveFileDialog.FileName, dtpStartDate.Value.Date, dtpFinishDate.Value.Date);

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