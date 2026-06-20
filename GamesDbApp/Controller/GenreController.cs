using GamesDbApp.Data;
using GamesDbApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesDbApp.Controller
{
    public class GenreController
    {
        private readonly GamesContext context;

        public GenreController(GamesContext _context)
        {
            context = _context;
        }

        public List<Genre> GetAll()
        {
            return context.Genres.ToList();
        }

        public Genre? GetById(int id)
        {
            return context.Genres.Find(id);
        }

        public void Add(Genre genre)
        {
            context.Genres.Add(genre);
            context.SaveChanges();
        }

        public void Update(Genre updatedGenre)
        {
            var existing = context.Genres.Find(updatedGenre.GenreId);
            if (existing != null)
            {
                context.Entry(existing).CurrentValues.SetValues(updatedGenre);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var genre = context.Genres.Find(id);
            if (genre != null)
            {
                context.Genres.Remove(genre);
                context.SaveChanges();
            }
        }
    }
}
