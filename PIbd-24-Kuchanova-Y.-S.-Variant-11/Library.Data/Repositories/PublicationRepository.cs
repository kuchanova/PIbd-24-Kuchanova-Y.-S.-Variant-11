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
    public class PublicationRepository : IPublicationRepository
    {
        public IEnumerable<Publication> GetAll()
        {
            using var context = new DataContext();

            return context.Publications
                .Include(p => p.Theme)
                .AsNoTracking()
                .ToList();
        }

        public Publication GetById(int id)
        {
            using var context = new DataContext();

            return context.Publications
                .Include(p => p.Theme)
                .AsNoTracking()
                .FirstOrDefault(p => p.Id == id) ?? throw new Exception("Издание не найдено");
        }

        public void Add(Publication publication)
        {
            using var context = new DataContext();

            context.Publications.Add(publication);
            context.SaveChanges();
        }

        public void Update(Publication publication)
        {
            using var context = new DataContext();

            context.Publications.Update(publication);
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new DataContext();

            var publication = context.Publications.Find(id) ?? throw new Exception("Издание не найдено");

            context.Publications.Remove(publication);
            context.SaveChanges();
        }
    }
}
