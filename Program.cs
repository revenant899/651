using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace _651
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public decimal Price { get; set; }
        public double Rating { get; set; }
        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; } = null!;
        public List<Genre> Genres { get; set; } = new();
    }

    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public List<Game> Games { get; set; } = new();
    }

    public class Publisher
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public int YearFounded { get; set; }
        public string Website { get; set; } = string.Empty;
        public List<Game> Games { get; set; } = new();
    }

    public class GameDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("GameDb");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>()
                .HasMany(g => g.Genres)
                .WithMany(g => g.Games);
        }
    }

    public static class CrudService
    {
        public static void AddGame(GameDbContext db, Game game) { db.Games.Add(game); db.SaveChanges(); }
        public static void AddGenre(GameDbContext db, Genre genre) { db.Genres.Add(genre); db.SaveChanges(); }
        public static void AddPublisher(GameDbContext db, Publisher publisher) { db.Publishers.Add(publisher); db.SaveChanges(); }
        public static List<Game> GetAllGames(GameDbContext db) => db.Games.Include(g => g.Genres).ToList();
        public static List<Genre> GetAllGenres(GameDbContext db) => db.Genres.Include(g => g.Games).ToList();
        public static List<Publisher> GetAllPublishers(GameDbContext db) => db.Publishers.ToList();
        public static void UpdateGame(GameDbContext db, Game game) { db.Games.Update(game); db.SaveChanges(); }
        public static void UpdateGenre(GameDbContext db, Genre genre) { db.Genres.Update(genre); db.SaveChanges(); }
        public static void UpdatePublisher(GameDbContext db, Publisher publisher) { db.Publishers.Update(publisher); db.SaveChanges(); }
        public static void DeleteGame(GameDbContext db, int id) { var game = db.Games.Find(id); if (game != null) { db.Games.Remove(game); db.SaveChanges(); } }
        public static void DeleteGenre(GameDbContext db, int id) { var genre = db.Genres.Find(id); if (genre != null) { db.Genres.Remove(genre); db.SaveChanges(); } }
        public static void DeletePublisher(GameDbContext db, int id) { var publisher = db.Publishers.Find(id); if (publisher != null) { db.Publishers.Remove(publisher); db.SaveChanges(); } }
        public static List<Game> GetGamesByGenre(GameDbContext db, string genreName) => db.Games.Include(g => g.Genres).Where(g => g.Genres.Any(gn => gn.Name == genreName)).ToList();
        public static List<Genre> GetGenresByGame(GameDbContext db, string gameTitle) => db.Genres.Include(g => g.Games).Where(g => g.Games.Any(game => game.Title == gameTitle)).ToList();
        public static List<Game> GetGamesByPublisher(GameDbContext db, string publisherName) { var publisher = db.Publishers.FirstOrDefault(p => p.Name == publisherName); if (publisher == null) return new List<Game>(); db.Entry(publisher).Collection(p => p.Games).Load(); return publisher.Games; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new GameDbContext();

            var pub = new Publisher { Name = "Ubisoft", Country = "France", YearFounded = 1986, Website = "https://ubisoft.com" };
            CrudService.AddPublisher(db, pub);

            var genre1 = new Genre { Name = "Action", Description = "Fast-paced" };
            var genre2 = new Genre { Name = "RPG", Description = "Role-playing" };
            var genre3 = new Genre { Name = "Adventure", Description = "Exploration and story" };

            CrudService.AddGenre(db, genre1);
            CrudService.AddGenre(db, genre2);
            CrudService.AddGenre(db, genre3);

            var game1 = new Game { Title = "Assassin's Creed", ReleaseDate = new DateTime(2007, 11, 13), Price = 59.99m, Rating = 8.7, Publisher = pub, Genres = new List<Genre> { genre1, genre2 } };
            var game2 = new Game { Title = "Far Cry 3 - ♥", ReleaseDate = new DateTime(2012, 11, 29), Price = 49.99m, Rating = 9.0, Publisher = pub, Genres = new List<Genre> { genre1, genre3 } };
            var game3 = new Game { Title = "The Division", ReleaseDate = new DateTime(2016, 3, 8), Price = 39.99m, Rating = 7.8, Publisher = pub, Genres = new List<Genre> { genre1 } };
            var game4 = new Game { Title = "Watch Dogs", ReleaseDate = new DateTime(2014, 5, 27), Price = 29.99m, Rating = 8.1, Publisher = pub, Genres = new List<Genre> { genre1, genre3 } };

            CrudService.AddGame(db, game1);
            CrudService.AddGame(db, game2);
            CrudService.AddGame(db, game3);
            CrudService.AddGame(db, game4);

            Console.WriteLine("=== Повний звіт ===\n");

            foreach (var game in CrudService.GetAllGames(db))
            {
                Console.WriteLine($"Назва: {game.Title}");
                Console.WriteLine($"Видавець: {game.Publisher.Name} ({game.Publisher.Country}, {game.Publisher.YearFounded}, {game.Publisher.Website})");
                Console.WriteLine($"Дата релізу: {game.ReleaseDate:yyyy-MM-dd}");
                Console.WriteLine($"Ціна: {game.Price}$, Рейтинг: {game.Rating}");
                Console.WriteLine("Жанри: " + string.Join(", ", game.Genres.Select(g => g.Name)));
                Console.WriteLine(new string('-', 40));
            }
        }
    }
}
