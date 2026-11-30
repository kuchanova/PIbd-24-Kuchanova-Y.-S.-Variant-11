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
    public class ReaderRepository : IReaderRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<ReaderRepository> _logger;

        public ReaderRepository(Func<DataContext> contextFactory, ILogger<ReaderRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Reader> GetAll()
        {
            _logger.LogInformation("Получение списка читателей");

            try
            {
                using var context = _contextFactory();

                var readers = context.Readers
                    .Include(r => r.LibraryCard)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено читателей: {Count}", readers.Count);

                return readers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка читателей");
                throw;
            }
        }

        public Reader GetById(int id)
        {
            _logger.LogInformation("Получение читателя с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var reader = context.Readers
                    .Include(r => r.LibraryCard)
                    .AsNoTracking()
                    .FirstOrDefault(r => r.Id == id) ?? throw new Exception("Читатель не найден");

                _logger.LogInformation("Получен читатель с Id {Id}", reader.Id);

                return reader;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения читателя с Id {Id}", id);
                throw;
            }
        }

        public void Add(Reader reader)
        {
            _logger.LogInformation("Добавление читателя. Id читательского билета: {CardId}", reader.CardId);

            try
            {
                using var context = _contextFactory();

                context.Readers.Add(reader);
                context.SaveChanges();

                _logger.LogInformation("Читатель добавлен. Id: {Id}", reader.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления читателя");
                throw;
            }
        }

        public void Update(Reader reader)
        {
            _logger.LogInformation("Изменение читателя с Id {Id}. Id читательского билета: {CardId}", reader.Id, reader.CardId);

            try
            {
                using var context = _contextFactory();

                var existingReader = context.Readers.Find(reader.Id) ?? throw new Exception("Читатель не найден");

                context.Entry(existingReader).CurrentValues.SetValues(reader);
                context.SaveChanges();

                _logger.LogInformation("Читатель с Id {Id} успешно изменён", reader.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка изменения читателя с Id {Id}", reader.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление читателя с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var reader = context.Readers.Find(id) ?? throw new Exception("Читатель не найден");

                context.Readers.Remove(reader);
                context.SaveChanges();

                _logger.LogInformation("Читатель с Id {Id} успешно удалён", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления читателя с Id {Id}", id);
                throw;
            }
        }
    }
}
