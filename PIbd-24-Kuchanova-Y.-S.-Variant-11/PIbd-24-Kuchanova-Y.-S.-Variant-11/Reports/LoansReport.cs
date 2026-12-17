using Library.Data.Interfaces;
using LibraryApp.Builders;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace LibraryApp.Reports
{
    public class LoansReport
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IThemeRepository _themeRepository;
        private readonly ILogger<LoansReport> _logger;

        public LoansReport(ILoanRepository loanRepository, IThemeRepository themeRepository, ILogger<LoansReport> logger)
        {
            _loanRepository = loanRepository ?? throw new ArgumentNullException(nameof(loanRepository));
            _themeRepository = themeRepository ?? throw new ArgumentNullException(nameof(themeRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Generate(string fileName, DateTime date)
        {
            try
            {
                date = date.Date;

                _logger.LogInformation("Формирование отчета по выдачам за {Date}", date);

                var themes = _themeRepository.GetAll().ToDictionary(theme => theme.Id, theme => theme.Name);

                var reportData = _loanRepository.GetAll()
                    .Where(loan => loan.IssueDate.Date == date)
                    .GroupBy(loan => loan.Publication.ThemeId)
                    .Select(group => new
                    {
                        ThemeName = themes[group.Key],
                        Count = group.Count()
                    })
                    .OrderByDescending(item => item.Count)
                    .ToList();

                var builder = new PdfBuilder();

                builder.AddHeader("Распределение выдач по тематикам");
                builder.AddText($"Дата: {date:dd.MM.yyyy}");
                builder.AddText($"Всего выдано изданий: {reportData.Sum(item => item.Count)}");

                builder.AddPieChart(reportData.Select(item => item.ThemeName), reportData.Select(item => (double)item.Count));

                builder.Save(fileName);

                _logger.LogInformation("Отчет по выдачам успешно сформирован: {FileName}", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка формирования отчета по выдачам");
                throw;
            }
        }
    }
}