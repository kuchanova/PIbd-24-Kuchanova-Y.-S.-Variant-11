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
    public class LibraryCardRepository : ILibraryCardRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<LibraryCardRepository> _logger;

        public LibraryCardRepository(Func<DataContext> contextFactory, ILogger<LibraryCardRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<LibraryCard> GetAll()
        {
            _logger.LogInformation("Получение списка читательских билетов");

            try
            {
                using var context = _contextFactory();

                var cards = context.LibraryCards
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено читательских билетов: {Count}", cards.Count);

                return cards;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка читательских билетов");
                throw;
            }
        }

        public LibraryCard GetById(int id)
        {
            _logger.LogInformation("Получение читательского билета с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var card = context.LibraryCards.Find(id) ?? throw new Exception("Читательский билет не найден");

                _logger.LogInformation("Получен читательский билет с Id {Id}", card.Id);

                return card;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения читательского билета с Id {Id}", id);
                throw;
            }
        }

        public void Add(LibraryCard card)
        {
            _logger.LogInformation("Добавление читательского билета. Начало действия: {StartDate}, окончание действия: {FinishDate}", card.StartDate, card.FinishDate);

            try
            {
                using var context = _contextFactory();

                context.LibraryCards.Add(card);
                context.SaveChanges();

                _logger.LogInformation("Читательский билет добавлен. Id: {Id}", card.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления читательского билета");
                throw;
            }
        }

        public void Update(LibraryCard card)
        {
            _logger.LogInformation("Изменение читательского билета с Id {Id}. Начало действия: {StartDate}, окончание действия: {FinishDate}", card.Id, card.StartDate, card.FinishDate);

            try
            {
                using var context = _contextFactory();

                context.LibraryCards.Update(card);
                context.SaveChanges();

                _logger.LogInformation("Читательский билет с Id {Id} успешно изменён", card.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка изменения читательского билета с Id {Id}", card.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление читательского билета с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var card = context.LibraryCards.Find(id) ?? throw new Exception("Читательский билет не найден");

                context.LibraryCards.Remove(card);
                context.SaveChanges();

                _logger.LogInformation("Читательский билет с Id {Id} успешно удалён", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления читательского билета с Id {Id}", id);
                throw;
            }
        }
    }
}
