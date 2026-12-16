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
    public class ThemeRepository : IThemeRepository
    {
        private readonly Func<DataContext> _contextFactory;
        private readonly ILogger<ThemeRepository> _logger;

        public ThemeRepository(Func<DataContext> contextFactory, ILogger<ThemeRepository> logger)
        {
            _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));

            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IEnumerable<Theme> GetAll()
        {
            _logger.LogInformation("Получение списка тематик");

            try
            {
                using var context = _contextFactory();

                var themes = context.Themes
                    .AsNoTracking()
                    .ToList();

                _logger.LogInformation("Получено тематик: {Count}", themes.Count);

                return themes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения списка тематик");
                throw;
            }
        }

        public Theme GetById(int id)
        {
            _logger.LogInformation("Получение тематики с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var theme = context.Themes.Find(id) ?? throw new Exception("Тематика не найдена");

                _logger.LogInformation("Получена тематика: {Name}", theme.Name);

                return theme;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка получения тематики с Id {Id}", id);
                throw;
            }
        }

        public void Add(Theme theme)
        {
            _logger.LogInformation("Добавление тематики: {Name}", theme.Name);

            try
            {
                using var context = _contextFactory();

                context.Themes.Add(theme);
                context.SaveChanges();

                _logger.LogInformation("Тематика добавлена. Id: {Id}", theme.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления тематики");
                throw;
            }
        }

        public void Update(Theme theme)
        {
            _logger.LogInformation("Изменение тематики. Id: {Id}, название: {Name}", theme.Id, theme.Name);

            try
            {
                using var context = _contextFactory();

                context.Themes.Update(theme);
                context.SaveChanges();

                _logger.LogInformation("Тематика с Id {Id} успешно изменена", theme.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка изменения тематики с Id {Id}", theme.Id);
                throw;
            }
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление тематики с Id {Id}", id);

            try
            {
                using var context = _contextFactory();

                var theme = context.Themes.Find(id) ?? throw new Exception("Тематика не найдена");

                context.Themes.Remove(theme);
                context.SaveChanges();

                _logger.LogInformation("Тематика с Id {Id} успешно удалена", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Ошибка удаления тематики с Id {Id}", id);
                throw;
            }
        }
    }
}
