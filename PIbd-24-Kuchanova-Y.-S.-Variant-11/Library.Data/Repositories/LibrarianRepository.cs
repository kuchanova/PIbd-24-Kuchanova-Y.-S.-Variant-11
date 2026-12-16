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
    public class LibrarianRepository : ILibrarianRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<LibrarianRepository> _logger;

        public LibrarianRepository(Func<DataContext> contextFactory, ILogger<LibrarianRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Librarian> GetAll()
        {
            _logger.LogInformation("Получение списка библиотекарей");

            try
            {
                using var context = _contextFactory();

                var librarians = context.Librarians
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено библиотекарей: {Count}", librarians.Count);

                return librarians;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка библиотекарей");
                throw;
            }
        }

        public Librarian GetById(int id)
        {
            _logger.LogInformation("Получение библиотекаря с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var librarian = context.Librarians.Find(id) ?? throw new Exception("Библиотекарь не найден");

                _logger.LogInformation("Получен библиотекарь с Id {Id}", librarian.Id);

                return librarian;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения библиотекаря с Id {Id}", id);
                throw;
            }
        }

        public void Add(Librarian librarian)
        {
            _logger.LogInformation("Добавление библиотекаря");

            try
            {
                using var context = _contextFactory();

                context.Librarians.Add(librarian);
                context.SaveChanges();

                _logger.LogInformation("Библиотекарь добавлен. Id: {Id}", librarian.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления библиотекаря");
                throw;
            }
        }

        public void Update(Librarian librarian)
        {
            _logger.LogInformation("Изменение библиотекаря с Id {Id}", librarian.Id);

            try
            {
                using var context = _contextFactory();

                context.Librarians.Update(librarian);
                context.SaveChanges();

                _logger.LogInformation("Библиотекарь с Id {Id} успешно изменён", librarian.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка изменения библиотекаря с Id {Id}", librarian.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление библиотекаря с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var librarian = context.Librarians.Find(id) ?? throw new Exception("Библиотекарь не найден");

                context.Librarians.Remove(librarian);
                context.SaveChanges();

                _logger.LogInformation("Библиотекарь с Id {Id} успешно удалён", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления библиотекаря с Id {Id}", id);
                throw;
            }
        }
    }
}

