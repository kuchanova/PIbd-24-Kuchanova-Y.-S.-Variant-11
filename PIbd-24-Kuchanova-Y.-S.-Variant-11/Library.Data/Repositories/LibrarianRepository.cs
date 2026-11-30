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
    public class LibrarianRepository : ILibrarianRepository
    {
        public IEnumerable<Librarian> GetAll()
        {
            using var context = new DataContext();

            return context.Librarians.AsNoTracking().ToList();
        }

        public Librarian GetById(int id)
        {
            using var context = new DataContext();

            return context.Librarians.Find(id) ?? throw new Exception("Библиотекарь не найден");
        }

        public void Add(Librarian librarian)
        {
            using var context = new DataContext();

            context.Librarians.Add(librarian);
            context.SaveChanges();
        }

        public void Update(Librarian librarian)
        {
            using var context = new DataContext();

            context.Librarians.Update(librarian);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new DataContext();

            var librarian = context.Librarians.Find(id) ?? throw new Exception("Библиотекарь не найден");

            context.Librarians.Remove(librarian);
            context.SaveChanges();
        }
    }
}
