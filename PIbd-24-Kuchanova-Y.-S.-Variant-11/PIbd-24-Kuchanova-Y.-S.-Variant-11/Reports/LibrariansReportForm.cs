using Library.Data.Interfaces;
using Library.Domain.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace LibraryApp.Reports
{
    public partial class LibrariansReportForm : Form
    {
        private readonly LibrariansReport _report;
        private readonly ILibrarianRepository _librarianRepository;
        private List<Librarian> _librarians = new List<Librarian>();

        public LibrariansReportForm(LibrariansReport report, ILibrarianRepository librarianRepository)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
            _librarianRepository = librarianRepository ?? throw new ArgumentNullException(nameof(librarianRepository));

            LoadLibrarians();
        }

        private void LoadLibrarians()
        {
            _librarians = _librarianRepository.GetAll().OrderBy(librarian => librarian.FullName).ToList();

            clbLibrarians.Items.Clear();

            foreach (var librarian in _librarians)
            {
                clbLibrarians.Items.Add(librarian.FullName);
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            if (dtpStartDate.Value.Date > dtpFinishDate.Value.Date)
            {
                MessageBox.Show("Дата начала не может быть позже даты окончания.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clbLibrarians.CheckedItems.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного библиотекаря.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedLibrarianIds = clbLibrarians.CheckedIndices
                .Cast<int>()
                .Select(index => _librarians[index].Id)
                .ToList();

            using (var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Документ Excel (*.xlsx)|*.xlsx";
                saveFileDialog.FileName = "Отчет о работе библиотекарей.xlsx";
                saveFileDialog.DefaultExt = "xlsx";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _report.Generate(saveFileDialog.FileName, dtpStartDate.Value.Date, dtpFinishDate.Value.Date, selectedLibrarianIds);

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