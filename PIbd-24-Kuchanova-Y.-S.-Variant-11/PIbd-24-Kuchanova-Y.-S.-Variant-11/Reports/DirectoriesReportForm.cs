using System;
using System.Windows.Forms;

namespace LibraryApp.Reports
{
    public partial class DirectoriesReportForm : Form
    {
        private readonly DirectoriesReport _report;

        public DirectoriesReportForm(DirectoriesReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (!chkThemes.Checked && !chkLibrarians.Checked && !chkCards.Checked && !chkReaders.Checked && !chkPublications.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Документ Word (*.docx)|*.docx";
                saveFileDialog.FileName = "Справочники библиотеки.docx";
                saveFileDialog.DefaultExt = "docx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _report.Generate(saveFileDialog.FileName, chkThemes.Checked, chkLibrarians.Checked, chkCards.Checked, chkReaders.Checked, chkPublications.Checked);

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