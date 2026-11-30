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
    public class LibrarianThemeRepository : ILibrarianThemeRepository
    {
        public IEnumerable<LibrarianTheme> GetAll()
        {
            using var context = new DataContext();

            return context.LibrarianThemes
                .Include(lt => lt.Librarian)
                .Include(lt => lt.Theme)
                .AsNoTracking()
                .ToList();
        }

        public void Add(LibrarianTheme librarianTheme)
        {
            using var context = new DataContext();
            using var transaction = context.Database.BeginTransaction();

            try
            {
                if (context.LibrarianThemes.Any(lt => lt.LibrarianId == librarianTheme.LibrarianId &&
                    lt.ThemeId == librarianTheme.ThemeId))
                {
                    throw new Exception("Данная тематика уже закреплена за библиотекарем");
                }

                context.LibrarianThemes.Add(librarianTheme);
                context.SaveChanges();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
