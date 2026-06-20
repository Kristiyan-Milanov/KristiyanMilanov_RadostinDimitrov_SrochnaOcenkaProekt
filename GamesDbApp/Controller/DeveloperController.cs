using GamesDbApp.Data;
using GamesDbApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesDbApp.Controller
{
    public class DeveloperController
    {
        private readonly GamesContext context;

        public DeveloperController(GamesContext _context)
        {
            context = _context;
        }

        public List<Developer> GetAll()
        {
            return context.Developers.ToList();
        }

        public Developer? GetById(int id)
        {
            return context.Developers.Find(id);
        }

        public void Add(Developer developer)
        {
            context.Developers.Add(developer);
            context.SaveChanges();
        }

        public void Update(Developer updatedDeveloper)
        {
            var existing = context.Developers.Find(updatedDeveloper.DeveloperId);
            if (existing != null)
            {
                context.Entry(existing).CurrentValues.SetValues(updatedDeveloper);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var developer = context.Developers.Find(id);
            if (developer != null)
            {
                context.Developers.Remove(developer);
                context.SaveChanges();
            }
        }
    }
}
