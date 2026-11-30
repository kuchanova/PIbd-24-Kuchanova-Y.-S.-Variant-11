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
    public class ReaderRepository : IReaderRepository
    {
        public IEnumerable<Reader> GetAll()
        {
            using var context = new DataContext();

            return context.Readers
                .Include(r => r.LibraryCard)
                .AsNoTracking()
                .ToList();
        }

        public Reader GetById(int id)
        {
            using var context = new DataContext();

            return context.Readers
                .Include(r => r.LibraryCard)
                .AsNoTracking()
                .FirstOrDefault(r => r.Id == id) ?? throw new Exception("Читатель не найден");
        }

        public void Add(Reader reader)
        {
            using var context = new DataContext();

            context.Readers.Add(reader);
            context.SaveChanges();
        }

        public void Update(Reader reader)
        {
            using var context = new DataContext();

            context.Readers.Update(reader);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new DataContext();

            var reader = context.Readers.Find(id) ?? throw new Exception("Читатель не найден");

            context.Readers.Remove(reader);
            context.SaveChanges();
        }
    }
}
