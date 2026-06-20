using GamesDbApp.Controller;
using GamesDbApp.Data;
using GamesDbApp.Data.Models;
using Microsoft.EntityFrameworkCore;


namespace GamesDbAppTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests
    {
        private GamesContext context = null!;
        private GameController controller = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<GamesContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            context = new GamesContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            // Seed a game
            var game = new Game
            {
                GameId = 1,
                Title = "Test Game",
                ReleaseYear = 2022,
                Price = 49.99m,
                Platform = "PC",
                Rating = 8.5
            };
            context.Games.Add(game);
            context.SaveChanges();

            controller = new GameController(context);
        }

        [TearDown]
        public void TearDown()
        {
            context.Dispose();
        }

        // --- READ tests ---

        [Test]
        public void GetAll_ReturnsAllGames()
        {
            var result = controller.GetAll();
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Title, Is.EqualTo("Test Game"));
        }

        [Test]
        public void GetById_ValidId_ReturnsGame()
        {
            var result = controller.GetById(1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Test Game"));
            Assert.That(result.Rating, Is.EqualTo(8.5));
        }

        [Test]
        public void GetById_InvalidId_ReturnsNull()
        {
            var result = controller.GetById(999);
            Assert.That(result, Is.Null);
        }

        // --- CREATE test ---

        [Test]
        public void Add_NewGame_AddsSuccessfully()
        {
            var newGame = new Game
            {
                GameId = 2,
                Title = "New Adventure",
                ReleaseYear = 2024,
                Price = 59.99m,
                Platform = "Console",
                Rating = 9.1
            };

            controller.Add(newGame);

            var allGames = controller.GetAll();
            Assert.That(allGames.Count, Is.EqualTo(2));

            var added = context.Games.FirstOrDefault(g => g.Title == "New Adventure");
            Assert.That(added, Is.Not.Null);
            Assert.That(added!.Price, Is.EqualTo(59.99m));
        }

        // --- UPDATE test ---

        [Test]
        public void Update_ExistingGame_UpdatesSuccessfully()
        {
            var updatedGame = new Game
            {
                GameId = 1,
                Title = "Test Game UPDATED",
                ReleaseYear = 2022,
                Price = 19.99m,
                Platform = "PC",
                Rating = 7.0
            };

            controller.Update(updatedGame);

            var result = context.Games.Find(1);
            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Title, Is.EqualTo("Test Game UPDATED"));
            Assert.That(result.Price, Is.EqualTo(19.99m));
            Assert.That(result.Rating, Is.EqualTo(7.0));
        }



        // --- DELETE test ---

        [Test]
        public void Delete_ExistingGame_RemovesSuccessfully()
        {
            controller.Delete(1);

            var deleted = context.Games.Find(1);
            Assert.That(deleted, Is.Null);

            var all = controller.GetAll();
            Assert.That(all.Count, Is.EqualTo(0));
        }

    }
}
