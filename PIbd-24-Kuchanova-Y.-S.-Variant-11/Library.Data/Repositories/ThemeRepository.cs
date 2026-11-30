using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.Data.Interfaces;
using Library.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Repositories
{
    public class ThemeRepository : IThemeRepository
    {
        public IEnumerable<Theme> GetAll()
        {
            using var context = new DataContext();

            return context.Themes.AsNoTracking().ToList();
        }

        public Theme GetById(int id)
        {
            using var context = new DataContext();

            return context.Themes.Find(id) ?? throw new Exception("Тематика не найдена");
        }

        public void Add(Theme theme)
        {
            using var context = new DataContext();

            context.Themes.Add(theme);
            context.SaveChanges();
        }

        public void Update(Theme theme)
        {
            using var context = new DataContext();

            context.Themes.Update(theme);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new DataContext();

            var theme = context.Themes.Find(id) ?? throw new Exception("Тематика не найдена");

            context.Themes.Remove(theme);
            context.SaveChanges();
        }
    }
}
