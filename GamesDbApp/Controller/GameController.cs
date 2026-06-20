using GamesDbApp.Data;
using GamesDbApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesDbApp.Controller
{
    public class GameController
    {
        private readonly GamesContext context;

        public GameController(GamesContext _context)
        {
            context = _context;
        }

        public List<Game> GetAll()
        {
            return context.Games.ToList();
        }

        public Game? GetById(int id)
        {
            return context.Games.FirstOrDefault(g => g.GameId == id);
        }

        public void Add(Game game)
        {
            context.Games.Add(game);
            context.SaveChanges();
        }

        public void Update(Game updatedGame)
        {
            var existing = context.Games.Find(updatedGame.GameId);
            if (existing != null)
            {
                context.Entry(existing).CurrentValues.SetValues(updatedGame);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var game = context.Games.Find(id);
            if (game != null)
            {
                context.Games.Remove(game);
                context.SaveChanges();
            }
        }
    }
}
