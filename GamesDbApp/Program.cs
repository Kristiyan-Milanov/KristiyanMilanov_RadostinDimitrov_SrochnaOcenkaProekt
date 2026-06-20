using GamesDbApp.Controller;
using GamesDbApp.Data;
using GamesDbApp.Data.Models;

namespace GamesDbApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using GamesContext context = new GamesContext();
            GameController gameController = new GameController(context);

            while (true)
            {
                Console.WriteLine("1. Show all games");
                Console.WriteLine("2. Add game");
                Console.WriteLine("3. Update game");
                Console.WriteLine("4. Delete game");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        foreach (var game in gameController.GetAll())
                        {
                            Console.WriteLine($"{game.GameId}. {game.Title} - {game.Platform} - {game.ReleaseYear} - {game.Rating}/10 - {game.Price:F2} euro.");
                        }
                        break;

                    case "2":
                        Game newGame = new Game();
                        Console.Write("Title: ");
                        newGame.Title = Console.ReadLine();
                        Console.Write("Release year: ");
                        newGame.ReleaseYear = int.Parse(Console.ReadLine());
                        Console.Write("Price: ");
                        newGame.Price = decimal.Parse(Console.ReadLine());
                        Console.Write("Platform: ");
                        newGame.Platform = Console.ReadLine();
                        Console.Write("Rating (0-10): ");
                        newGame.Rating = double.Parse(Console.ReadLine());
                        gameController.Add(newGame);
                        Console.WriteLine("Game added.");
                        break;

                    case "3":
                        Console.Write("Game ID: ");
                        int updateId = int.Parse(Console.ReadLine());
                        Game updatedGame = new Game();
                        updatedGame.GameId = updateId;
                        Console.Write("Title: ");
                        updatedGame.Title = Console.ReadLine();
                        Console.Write("Release year: ");
                        updatedGame.ReleaseYear = int.Parse(Console.ReadLine());
                        Console.Write("Price: ");
                        updatedGame.Price = decimal.Parse(Console.ReadLine());
                        Console.Write("Platform: ");
                        updatedGame.Platform = Console.ReadLine();
                        Console.Write("Rating (0-10): ");
                        updatedGame.Rating = double.Parse(Console.ReadLine());
                        gameController.Update(updatedGame);
                        Console.WriteLine("Game updated.");
                        break;

                    case "4":
                        Console.Write("Game ID: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        gameController.Delete(deleteId);
                        Console.WriteLine("Game deleted.");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                Console.WriteLine();
            }


        }
    }
}
