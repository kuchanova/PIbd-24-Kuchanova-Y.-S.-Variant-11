using Library.Data.Interfaces;
using LibraryApp.Builders;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Reports
{
    public class LibrariansReport
    {
        private readonly ILibrarianRepository _librarianRepository;
        private readonly ILibrarianThemeRepository _librarianThemeRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly ILogger<LibrariansReport> _logger;

        public LibrariansReport(ILibrarianRepository librarianRepository, ILibrarianThemeRepository librarianThemeRepository, ILoanRepository loanRepository, ILogger<LibrariansReport> logger)
        {
            _librarianRepository = librarianRepository ?? throw new ArgumentNullException(nameof(librarianRepository));
            _librarianThemeRepository = librarianThemeRepository ?? throw new ArgumentNullException(nameof(librarianThemeRepository));
            _loanRepository = loanRepository ?? throw new ArgumentNullException(nameof(loanRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Generate(string fileName, DateTime startDate, DateTime finishDate, List<int> selectedLibrarianIds)
        {
            try
            {
                startDate = startDate.Date;
                finishDate = finishDate.Date;

                if (startDate > finishDate)
                    throw new ArgumentException("Дата начала не может быть позже даты окончания.");

                if (selectedLibrarianIds == null || selectedLibrarianIds.Count == 0)
                    throw new ArgumentException("Выберите хотя бы одного библиотекаря.");

                _logger.LogInformation("Формирование отчета библиотекарей за период с {StartDate} по {FinishDate}. Выбранные библиотекари: {LibrarianIds}", startDate, finishDate, string.Join(", ", selectedLibrarianIds));

                var librarians = _librarianRepository.GetAll();
                var librarianThemes = _librarianThemeRepository.GetAll().ToList();
                var loans = _loanRepository.GetAll().ToList();

                var reportData = librarians
                    .Where(librarian => selectedLibrarianIds.Contains(librarian.Id))
                    .OrderBy(librarian => librarian.FullName)
                    .Select(librarian => new
                    {
                        FullName = librarian.FullName,

                        ThemeCount = librarianThemes.Count(theme =>
                            theme.LibrarianId == librarian.Id),

                        LoanCount = loans.Count(loan =>
                            loan.LibrarianId == librarian.Id &&
                            loan.IssueDate.Date >= startDate &&
                            loan.IssueDate.Date <= finishDate),

                        ReturnCount = loans.Count(loan =>
                            loan.LibrarianId == librarian.Id &&
                            loan.ActualReturnDate.HasValue &&
                            loan.ActualReturnDate.Value.Date >= startDate &&
                            loan.ActualReturnDate.Value.Date <= finishDate),

                        OverdueCount = loans.Count(loan =>
                            loan.LibrarianId == librarian.Id &&
                            loan.IssueDate.Date <= finishDate &&
                            loan.DueDate.Date < finishDate &&
                            (!loan.ActualReturnDate.HasValue ||
                             loan.ActualReturnDate.Value.Date > finishDate))
                    })
                    .ToList();

                var rows = new List<object[]>
                {
                    new object[]
                    {
                        "Библиотекарь",
                        "Тематики на текущий момент",
                        "Выдано",
                        "Возвращено",
                        "Просрочено на конец периода"
                    }
                };

                rows.AddRange(reportData.Select(item => new object[]
                {
                    item.FullName,
                    item.ThemeCount,
                    item.LoanCount,
                    item.ReturnCount,
                    item.OverdueCount
                }));

                var totalRow = new object[]
                {
                    "ИТОГО",
                    reportData.Sum(item => item.ThemeCount),
                    reportData.Sum(item => item.LoanCount),
                    reportData.Sum(item => item.ReturnCount),
                    reportData.Sum(item => item.OverdueCount)
                };

                var builder = new ExcelBuilder();

                builder.AddHeader("Отчет о работе библиотекарей");
                builder.AddText($"Период: {startDate:dd.MM.yyyy} - {finishDate:dd.MM.yyyy}");
                builder.AddTable(rows, totalRow);

                builder.Save(fileName);

                _logger.LogInformation("Отчет библиотекарей успешно сформирован: {FileName}", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета библиотекарей");
                throw;
            }
        }
    }
}