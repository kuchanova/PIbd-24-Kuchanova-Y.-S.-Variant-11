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
    public class PublicationRepository : IPublicationRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<PublicationRepository> _logger;

        public PublicationRepository(Func<DataContext> contextFactory, ILogger<PublicationRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Publication> GetAll()
        {
            _logger.LogInformation("Получение списка изданий");

            try
            {
                using var context = _contextFactory();

                var publications = context.Publications
                    .Include(p => p.Theme)
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено изданий: {Count}", publications.Count);

                return publications;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка изданий");
                throw;
            }
        }

        public Publication GetById(int id)
        {
            _logger.LogInformation("Получение издания с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var publication = context.Publications
                    .Include(p => p.Theme)
                    .AsNoTracking()
                    .FirstOrDefault(p => p.Id == id) ?? throw new Exception("Издание не найдено");

                _logger.LogInformation("Получено издание: {Title}", publication.Title);

                return publication;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения издания с Id {Id}", id);
                throw;
            }
        }

        public void Add(Publication publication)
        {
            _logger.LogInformation("Добавление издания. Название: {Title}, тип: {Type}, Id тематики: {ThemeId}", publication.Title, publication.Type, publication.ThemeId);

            try
            {
                using var context = _contextFactory();

                context.Publications.Add(publication);
                context.SaveChanges();

                _logger.LogInformation("Издание добавлено. Id: {Id}", publication.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления издания");
                throw;
            }
        }

        public void Update(Publication publication)
        {
            _logger.LogInformation("Изменение издания. Id: {Id}, название: {Title}, тип: {Type}, Id тематики: {ThemeId}", publication.Id, publication.Title, publication.Type, publication.ThemeId);

            try
            {
                using var context = _contextFactory();

                var existingPublication = context.Publications.Find(publication.Id) ?? throw new Exception("Издание не найдено");

                context.Entry(existingPublication).CurrentValues.SetValues(publication);
                context.SaveChanges();

                _logger.LogInformation("Издание с Id {Id} успешно изменено", publication.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка изменения издания с Id {Id}", publication.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление издания с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var publication = context.Publications.Find(id) ?? throw new Exception("Издание не найдено");

                context.Publications.Remove(publication);
                context.SaveChanges();

                _logger.LogInformation("Издание с Id {Id} успешно удалено", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления издания с Id {Id}", id);
                throw;
            }
        }
    }
}
