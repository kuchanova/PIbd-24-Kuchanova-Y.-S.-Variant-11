using Library.Data.Interfaces;
using Library.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<LoanRepository> _logger;

        public LoanRepository(Func<DataContext> contextFactory, ILogger<LoanRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Loan> GetAll()
        {
            _logger.LogInformation("Получение списка выдач изданий");

            try
            {
                using var context = _contextFactory();

                var loans = context.Loans
                    .Include(l => l.Reader)
                    .Include(l => l.Publication)
                    .Include(l => l.Librarian)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено выдач изданий: {Count}", loans.Count);

                return loans;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка выдач изданий");
                throw;
            }
        }

        public void Add(Loan loan)
        {
            _logger.LogInformation("Оформление выдачи. Id читателя: {ReaderId}, Id издания: {PublicationId}, Id библиотекаря: {LibrarianId}, дата выдачи: {IssueDate}, срок возврата: {DueDate}", loan.ReaderId, loan.PublicationId, loan.LibrarianId, loan.IssueDate, loan.DueDate);

            try
            {
                using var context = _contextFactory();

                var reader = context.Readers
                    .Include(r => r.LibraryCard)
                    .FirstOrDefault(r => r.Id == loan.ReaderId) ?? throw new Exception("Читатель не найден");

                if (loan.IssueDate.Date < reader.LibraryCard.StartDate.Date || loan.IssueDate.Date > reader.LibraryCard.FinishDate.Date)
                {
                    _logger.LogWarning("Читательский билет читателя с Id {ReaderId} недействителен", loan.ReaderId);

                    throw new Exception("Читательский билет недействителен");
                }

                _logger.LogInformation("Проверка срока действия читательского билета пройдена");

                var publication = context.Publications.Find(loan.PublicationId) ?? throw new Exception("Издание не найдено");

                bool hasPermission = context.LibrarianThemes.Any(lt =>
                    lt.LibrarianId == loan.LibrarianId &&
                    lt.ThemeId == publication.ThemeId);

                if (!hasPermission)
                {
                    _logger.LogWarning("Библиотекарь с Id {LibrarianId} не имеет доступа к тематике с Id {ThemeId}", loan.LibrarianId, publication.ThemeId);

                    throw new Exception("Библиотекарь не имеет права выдавать издания данной тематики");
                }

                _logger.LogInformation("Проверка разрешённой тематики пройдена");

                context.Loans.Add(loan);
                context.SaveChanges();

                _logger.LogInformation("Выдача издания успешно оформлена. Id: {Id}", loan.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка оформления выдачи издания с Id {PublicationId} читателю с Id {ReaderId}", loan.PublicationId, loan.ReaderId);
                throw;
            }
        }
    }
}
