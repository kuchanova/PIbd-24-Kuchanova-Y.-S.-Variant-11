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
    public class LibraryCardRepository : ILibraryCardRepository
    {
        public IEnumerable<LibraryCard> GetAll()
        {
            using var context = new DataContext();

            return context.LibraryCards.AsNoTracking().ToList();
        }

        public LibraryCard GetById(int id)
        {
            using var context = new DataContext();

            return context.LibraryCards.Find(id) ?? throw new Exception("Читательский билет не найден");
        }

        public void Add(LibraryCard card)
        {
            using var context = new DataContext();

            context.LibraryCards.Add(card);
            context.SaveChanges();
        }

        public void Update(LibraryCard card)
        {
            using var context = new DataContext();

            context.LibraryCards.Update(card);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new DataContext();

            var card = context.LibraryCards.Find(id) ?? throw new Exception("Читательский билет не найден");

            context.LibraryCards.Remove(card);
            context.SaveChanges();
        }
    }
}
