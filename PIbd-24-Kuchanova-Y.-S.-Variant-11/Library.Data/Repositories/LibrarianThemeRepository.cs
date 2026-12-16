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
    public class LibrarianThemeRepository : ILibrarianThemeRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<LibrarianThemeRepository> _logger;

        public LibrarianThemeRepository(Func<DataContext> contextFactory, ILogger<LibrarianThemeRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<LibrarianTheme> GetAll()
        {
            _logger.LogInformation("Получение списка закреплённых тематик");

            try
            {
                using var context = _contextFactory();

                var librarianThemes = context.LibrarianThemes
                    .Include(lt => lt.Librarian)
                    .Include(lt => lt.Theme)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено закреплённых тематик: {Count}", librarianThemes.Count);

                return librarianThemes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка закреплённых тематик");
                throw;
            }
        }

        public void Add(LibrarianTheme librarianTheme)
        {
            _logger.LogInformation("Закрепление тематики с Id {ThemeId} за библиотекарем с Id {LibrarianId}", librarianTheme.ThemeId, librarianTheme.LibrarianId);

            try
            {
                using var context = _contextFactory();
                using var transaction = context.Database.BeginTransaction();

                _logger.LogInformation("Начало транзакции");

                try
                {
                    if (context.LibrarianThemes.Any(lt =>
                        lt.LibrarianId == librarianTheme.LibrarianId &&
                        lt.ThemeId == librarianTheme.ThemeId))
                    {
                        throw new Exception("Данная тематика уже закреплена за библиотекарем");
                    }

                    context.LibrarianThemes.Add(librarianTheme);
                    context.SaveChanges();

                    transaction.Commit();

                    _logger.LogInformation("Транзакция успешно завершена");
                    _logger.LogInformation("Тематика с Id {ThemeId} закреплена за библиотекарем с Id {LibrarianId}", librarianTheme.ThemeId, librarianTheme.LibrarianId);
                }
                catch
                {
                    transaction.Rollback();

                    _logger.LogWarning("Транзакция отменена");

                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка закрепления тематики с Id {ThemeId} за библиотекарем с Id {LibrarianId}", librarianTheme.ThemeId, librarianTheme.LibrarianId);
                throw;
            }
        }
    }
}
