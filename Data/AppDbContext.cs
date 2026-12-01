using Filmdle.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Filmdle.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<MovieActor> MovieActors => Set<MovieActor>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<GameHistory> GameHistories => Set<GameHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Konfiguracja User i relacji 1:N (User -> GameHistories)
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasMany(u => u.GameHistories)
                  .WithOne(gh => gh.User)
                  .HasForeignKey(gh => gh.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 2. Konfiguracja Movie i relacji 1:N (Movie -> Quotes)
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.HasMany(m => m.Quotes)
                  .WithOne(q => q.Movie)
                  .HasForeignKey(q => q.MovieId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 3. Konfiguracja relacji N:M (Movie <-> Actor przez MovieActor z kluczem złożonym)
        modelBuilder.Entity<MovieActor>(entity =>
        {
            entity.HasKey(ma => new { ma.MovieId, ma.ActorId });

            entity.HasOne(ma => ma.Movie)
                  .WithMany(m => m.MovieActors)
                  .HasForeignKey(ma => ma.MovieId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ma => ma.Actor)
                  .WithMany(a => a.MovieActors)
                  .HasForeignKey(ma => ma.ActorId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // 4. Deklaratywne seedowanie we Fluent API (HasData)
        var hasher = new PasswordHasher<User>();
        var seedDate = new DateTime(2026, 10, 1, 12, 0, 0, DateTimeKind.Utc);

        var adminUser = new User
        {
            Id = 1,
            Username = "admin",
            Email = "admin@Filmdle.pl",
            Role = "Admin",
            AvatarUrl = "/img/avatars/mayor-lewis.png",
            CreatedAt = seedDate
        };
        adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin123!");

        var regularUser = new User
        {
            Id = 2,
            Username = "gracz",
            Email = "gracz@Filmdle.pl",
            Role = "User",
            AvatarUrl = "/img/avatars/junimo-star.png",
            CreatedAt = seedDate
        };
        regularUser.PasswordHash = hasher.HashPassword(regularUser, "User123!");

        modelBuilder.Entity<User>().HasData(adminUser, regularUser);

        // Seedowanie 3 filmów
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                Id = 1,
                Title = "Inception",
                Year = 2010,
                Genre = "Sci-Fi / Thriller",
                Country = "USA / UK",
                Studio = "Warner Bros.",
                Director = "Christopher Nolan",
                LeadingActor = "Leonardo DiCaprio",
                Logline = "Złodziej wykradający sekrety z podświadomości podczas snu otrzymuje zadanie zaszczepienia idei w umyśle spadkobiercy korporacji.",
                CreatedAt = seedDate
            },
            new Movie
            {
                Id = 2,
                Title = "The Godfather",
                Year = 1972,
                Genre = "Crime / Drama",
                Country = "USA",
                Studio = "Paramount Pictures",
                Director = "Francis Ford Coppola",
                LeadingActor = "Marlon Brando",
                Logline = "Starzejący się patriarcha nowojorskiej dynastii mafijnej przekazuje kontrolę nad podziemnym imperium swojemu niechętnemu synowi.",
                CreatedAt = seedDate
            },
            new Movie
            {
                Id = 3,
                Title = "Pulp Fiction",
                Year = 1994,
                Genre = "Crime / Comedy",
                Country = "USA",
                Studio = "Miramax",
                Director = "Quentin Tarantino",
                LeadingActor = "John Travolta",
                Logline = "Losy dwóch płatnych morderców z Los Angeles, boksera, żony gangstera oraz pary rabusiów splatają się w czterech opowieściach o przemocy i odkupieniu.",
                CreatedAt = seedDate
            },
            // --- Osoba 1: nowe filmy ---
            new Movie { Id = 4, Title = "The Shawshank Redemption", Year = 1994, Genre = "Drama", Country = "USA", Studio = "Columbia Pictures", Director = "Frank Darabont", LeadingActor = "Tim Robbins", Logline = "Bankier skazany za zabójstwo, którego nie popełnił, przez lata zachowuje nadzieję w więzieniu Shawshank.", CreatedAt = seedDate },
            new Movie { Id = 5, Title = "The Dark Knight", Year = 2008, Genre = "Action / Crime", Country = "USA / UK", Studio = "Warner Bros.", Director = "Christopher Nolan", LeadingActor = "Christian Bale", Logline = "Batman staje do walki z anarchistycznym przestępcą, który pogrąża Gotham w chaosie.", CreatedAt = seedDate },
            new Movie { Id = 6, Title = "Forrest Gump", Year = 1994, Genre = "Drama / Romance", Country = "USA", Studio = "Paramount Pictures", Director = "Robert Zemeckis", LeadingActor = "Tom Hanks", Logline = "Prostoduszny mężczyzna z Alabamy mimowolnie uczestniczy w najważniejszych wydarzeniach historii USA.", CreatedAt = seedDate },
            new Movie { Id = 7, Title = "The Matrix", Year = 1999, Genre = "Sci-Fi / Action", Country = "USA / Australia", Studio = "Warner Bros.", Director = "The Wachowskis", LeadingActor = "Keanu Reeves", Logline = "Haker odkrywa, że świat jest symulacją stworzoną przez maszyny, i dołącza do buntu ludzi.", CreatedAt = seedDate },
            new Movie { Id = 8, Title = "Titanic", Year = 1997, Genre = "Drama / Romance", Country = "USA", Studio = "20th Century Fox", Director = "James Cameron", LeadingActor = "Leonardo DiCaprio", Logline = "Ubogi artysta i arystokratka zakochują się w sobie na pokładzie pechowego transatlantyku.", CreatedAt = seedDate },
            new Movie { Id = 9, Title = "Gladiator", Year = 2000, Genre = "Action / Drama", Country = "USA / UK", Studio = "DreamWorks Pictures", Director = "Ridley Scott", LeadingActor = "Russell Crowe", Logline = "Zdradzony rzymski generał jako gladiator szuka zemsty na cesarzu, który zamordował jego rodzinę.", CreatedAt = seedDate },
            new Movie { Id = 10, Title = "Fight Club", Year = 1999, Genre = "Drama / Thriller", Country = "USA", Studio = "20th Century Fox", Director = "David Fincher", LeadingActor = "Edward Norton", Logline = "Znudzony pracownik biurowy i charyzmatyczny sprzedawca mydła zakładają podziemny klub walk.", CreatedAt = seedDate },
            new Movie { Id = 11, Title = "Interstellar", Year = 2014, Genre = "Sci-Fi / Drama", Country = "USA / UK", Studio = "Paramount Pictures", Director = "Christopher Nolan", LeadingActor = "Matthew McConaughey", Logline = "Astronauci wyruszają przez tunel czasoprzestrzenny w poszukiwaniu nowego domu dla ludzkości.", CreatedAt = seedDate },
            new Movie { Id = 12, Title = "The Lord of the Rings: The Fellowship of the Ring", Year = 2001, Genre = "Fantasy / Adventure", Country = "New Zealand / USA", Studio = "New Line Cinema", Director = "Peter Jackson", LeadingActor = "Elijah Wood", Logline = "Młody hobbit wyrusza z drużyną w niebezpieczną podróż, by zniszczyć pierścień władzy.", CreatedAt = seedDate },
            new Movie { Id = 13, Title = "Star Wars", Year = 1977, Genre = "Sci-Fi / Adventure", Country = "USA", Studio = "Lucasfilm", Director = "George Lucas", LeadingActor = "Mark Hamill", Logline = "Chłopak z pustynnej planety, przemytnik i księżniczka próbują zniszczyć Gwiazdę Śmierci.", CreatedAt = seedDate },
            new Movie { Id = 14, Title = "Jurassic Park", Year = 1993, Genre = "Sci-Fi / Adventure", Country = "USA", Studio = "Universal Pictures", Director = "Steven Spielberg", LeadingActor = "Sam Neill", Logline = "Naukowcy odwiedzają park z wyhodowanymi dinozaurami tuż przed awarią zabezpieczeń.", CreatedAt = seedDate },
            new Movie { Id = 15, Title = "Joker", Year = 2019, Genre = "Crime / Drama", Country = "USA", Studio = "Warner Bros.", Director = "Todd Phillips", LeadingActor = "Joaquin Phoenix", Logline = "Niespełniony komik z Gotham, odrzucany przez społeczeństwo, osuwa się w szaleństwo.", CreatedAt = seedDate }
        );

        // Seedowanie aktorów
        modelBuilder.Entity<Actor>().HasData(
            new Actor { Id = 1, FullName = "Leonardo DiCaprio", Stage1ImageHash = "leo_px_16", Stage2ImageHash = "leo_px_64", FullImageHash = "leo_full" },
            new Actor { Id = 2, FullName = "Cillian Murphy", Stage1ImageHash = "cillian_px_16", Stage2ImageHash = "cillian_px_64", FullImageHash = "cillian_full" },
            new Actor { Id = 3, FullName = "Marlon Brando", Stage1ImageHash = "brando_px_16", Stage2ImageHash = "brando_px_64", FullImageHash = "brando_full" },
            new Actor { Id = 4, FullName = "Al Pacino", Stage1ImageHash = "pacino_px_16", Stage2ImageHash = "pacino_px_64", FullImageHash = "pacino_full" },
            new Actor { Id = 5, FullName = "John Travolta", Stage1ImageHash = "travolta_px_16", Stage2ImageHash = "travolta_px_64", FullImageHash = "travolta_full" },
            new Actor { Id = 6, FullName = "Samuel L. Jackson", Stage1ImageHash = "slj_px_16", Stage2ImageHash = "slj_px_64", FullImageHash = "slj_full" },
            // --- Osoba 1: nowi aktorzy ---
            new Actor { Id = 7, FullName = "Tim Robbins", Stage1ImageHash = "robbins_px_16", Stage2ImageHash = "robbins_px_64", FullImageHash = "robbins_full" },
            new Actor { Id = 8, FullName = "Morgan Freeman", Stage1ImageHash = "freeman_px_16", Stage2ImageHash = "freeman_px_64", FullImageHash = "freeman_full" },
            new Actor { Id = 9, FullName = "Christian Bale", Stage1ImageHash = "bale_px_16", Stage2ImageHash = "bale_px_64", FullImageHash = "bale_full" },
            new Actor { Id = 10, FullName = "Heath Ledger", Stage1ImageHash = "ledger_px_16", Stage2ImageHash = "ledger_px_64", FullImageHash = "ledger_full" },
            new Actor { Id = 11, FullName = "Tom Hanks", Stage1ImageHash = "hanks_px_16", Stage2ImageHash = "hanks_px_64", FullImageHash = "hanks_full" },
            new Actor { Id = 12, FullName = "Keanu Reeves", Stage1ImageHash = "reeves_px_16", Stage2ImageHash = "reeves_px_64", FullImageHash = "reeves_full" },
            new Actor { Id = 13, FullName = "Laurence Fishburne", Stage1ImageHash = "fishburne_px_16", Stage2ImageHash = "fishburne_px_64", FullImageHash = "fishburne_full" },
            new Actor { Id = 14, FullName = "Kate Winslet", Stage1ImageHash = "winslet_px_16", Stage2ImageHash = "winslet_px_64", FullImageHash = "winslet_full" },
            new Actor { Id = 15, FullName = "Russell Crowe", Stage1ImageHash = "crowe_px_16", Stage2ImageHash = "crowe_px_64", FullImageHash = "crowe_full" },
            new Actor { Id = 16, FullName = "Joaquin Phoenix", Stage1ImageHash = "phoenix_px_16", Stage2ImageHash = "phoenix_px_64", FullImageHash = "phoenix_full" },
            new Actor { Id = 17, FullName = "Brad Pitt", Stage1ImageHash = "pitt_px_16", Stage2ImageHash = "pitt_px_64", FullImageHash = "pitt_full" },
            new Actor { Id = 18, FullName = "Edward Norton", Stage1ImageHash = "norton_px_16", Stage2ImageHash = "norton_px_64", FullImageHash = "norton_full" },
            new Actor { Id = 19, FullName = "Matthew McConaughey", Stage1ImageHash = "mcconaughey_px_16", Stage2ImageHash = "mcconaughey_px_64", FullImageHash = "mcconaughey_full" },
            new Actor { Id = 20, FullName = "Anne Hathaway", Stage1ImageHash = "hathaway_px_16", Stage2ImageHash = "hathaway_px_64", FullImageHash = "hathaway_full" },
            new Actor { Id = 21, FullName = "Elijah Wood", Stage1ImageHash = "wood_px_16", Stage2ImageHash = "wood_px_64", FullImageHash = "wood_full" },
            new Actor { Id = 22, FullName = "Ian McKellen", Stage1ImageHash = "mckellen_px_16", Stage2ImageHash = "mckellen_px_64", FullImageHash = "mckellen_full" },
            new Actor { Id = 23, FullName = "Mark Hamill", Stage1ImageHash = "hamill_px_16", Stage2ImageHash = "hamill_px_64", FullImageHash = "hamill_full" },
            new Actor { Id = 24, FullName = "Harrison Ford", Stage1ImageHash = "ford_px_16", Stage2ImageHash = "ford_px_64", FullImageHash = "ford_full" },
            new Actor { Id = 25, FullName = "Sam Neill", Stage1ImageHash = "neill_px_16", Stage2ImageHash = "neill_px_64", FullImageHash = "neill_full" },
            new Actor { Id = 26, FullName = "Jeff Goldblum", Stage1ImageHash = "goldblum_px_16", Stage2ImageHash = "goldblum_px_64", FullImageHash = "goldblum_full" }
        );

        // Seedowanie tabeli łączącej N:M (MovieActor)
        modelBuilder.Entity<MovieActor>().HasData(
            new MovieActor { MovieId = 1, ActorId = 1, CharacterName = "Dom Cobb" },
            new MovieActor { MovieId = 1, ActorId = 2, CharacterName = "Robert Fischer" },
            new MovieActor { MovieId = 2, ActorId = 3, CharacterName = "Don Vito Corleone" },
            new MovieActor { MovieId = 2, ActorId = 4, CharacterName = "Michael Corleone" },
            new MovieActor { MovieId = 3, ActorId = 5, CharacterName = "Vincent Vega" },
            new MovieActor { MovieId = 3, ActorId = 6, CharacterName = "Jules Winnfield" },
            // --- Osoba 1: obsada nowych filmów ---
            new MovieActor { MovieId = 4, ActorId = 7, CharacterName = "Andy Dufresne" },
            new MovieActor { MovieId = 4, ActorId = 8, CharacterName = "Ellis 'Red' Redding" },
            new MovieActor { MovieId = 5, ActorId = 9, CharacterName = "Bruce Wayne" },
            new MovieActor { MovieId = 5, ActorId = 10, CharacterName = "Joker" },
            new MovieActor { MovieId = 6, ActorId = 11, CharacterName = "Forrest Gump" },
            new MovieActor { MovieId = 7, ActorId = 12, CharacterName = "Neo" },
            new MovieActor { MovieId = 7, ActorId = 13, CharacterName = "Morpheus" },
            new MovieActor { MovieId = 8, ActorId = 1, CharacterName = "Jack Dawson" },
            new MovieActor { MovieId = 8, ActorId = 14, CharacterName = "Rose DeWitt Bukater" },
            new MovieActor { MovieId = 9, ActorId = 15, CharacterName = "Maximus" },
            new MovieActor { MovieId = 9, ActorId = 16, CharacterName = "Commodus" },
            new MovieActor { MovieId = 10, ActorId = 17, CharacterName = "Tyler Durden" },
            new MovieActor { MovieId = 10, ActorId = 18, CharacterName = "Narrator" },
            new MovieActor { MovieId = 11, ActorId = 19, CharacterName = "Cooper" },
            new MovieActor { MovieId = 11, ActorId = 20, CharacterName = "Amelia Brand" },
            new MovieActor { MovieId = 12, ActorId = 21, CharacterName = "Frodo Baggins" },
            new MovieActor { MovieId = 12, ActorId = 22, CharacterName = "Gandalf" },
            new MovieActor { MovieId = 13, ActorId = 23, CharacterName = "Luke Skywalker" },
            new MovieActor { MovieId = 13, ActorId = 24, CharacterName = "Han Solo" },
            new MovieActor { MovieId = 14, ActorId = 25, CharacterName = "Alan Grant" },
            new MovieActor { MovieId = 14, ActorId = 26, CharacterName = "Ian Malcolm" },
            new MovieActor { MovieId = 15, ActorId = 16, CharacterName = "Arthur Fleck" }
        );

        // Seedowanie cytatów 1:N (Quote)
        modelBuilder.Entity<Quote>().HasData(
            new Quote
            {
                Id = 1,
                MovieId = 1,
                QuoteText = "You mustn't be afraid to dream a little bigger, darling.",
                CorrectCharacter = "Eames",
                Distractor1 = "Dom Cobb",
                Distractor2 = "Arthur",
                Distractor3 = "Saito"
            },
            new Quote
            {
                Id = 2,
                MovieId = 2,
                QuoteText = "I'm gonna make him an offer he can't refuse.",
                CorrectCharacter = "Don Vito Corleone",
                Distractor1 = "Sonny Corleone",
                Distractor2 = "Tom Hagen",
                Distractor3 = "Luca Brasi"
            },
            new Quote
            {
                Id = 3,
                MovieId = 3,
                QuoteText = "Say 'what' again. I dare you, I double dare you!",
                CorrectCharacter = "Jules Winnfield",
                Distractor1 = "Vincent Vega",
                Distractor2 = "Marsellus Wallace",
                Distractor3 = "Butch Coolidge"
            },
            // --- Osoba 1: nowe cytaty ---
            new Quote { Id = 4, MovieId = 4, QuoteText = "Hope is a good thing, maybe the best of things, and no good thing ever dies.", CorrectCharacter = "Andy Dufresne", Distractor1 = "Ellis 'Red' Redding", Distractor2 = "Warden Norton", Distractor3 = "Brooks Hatlen" },
            new Quote { Id = 5, MovieId = 5, QuoteText = "Why so serious?", CorrectCharacter = "Joker", Distractor1 = "Harvey Dent", Distractor2 = "Bruce Wayne", Distractor3 = "Alfred Pennyworth" },
            new Quote { Id = 6, MovieId = 6, QuoteText = "Life was like a box of chocolates. You never know what you're gonna get.", CorrectCharacter = "Forrest Gump", Distractor1 = "Lieutenant Dan", Distractor2 = "Jenny Curran", Distractor3 = "Bubba" },
            new Quote { Id = 7, MovieId = 7, QuoteText = "Welcome to the real world.", CorrectCharacter = "Morpheus", Distractor1 = "Neo", Distractor2 = "Trinity", Distractor3 = "Agent Smith" },
            new Quote { Id = 8, MovieId = 8, QuoteText = "I'm the king of the world!", CorrectCharacter = "Jack Dawson", Distractor1 = "Rose DeWitt Bukater", Distractor2 = "Cal Hockley", Distractor3 = "Fabrizio" },
            new Quote { Id = 9, MovieId = 9, QuoteText = "Are you not entertained?", CorrectCharacter = "Maximus", Distractor1 = "Commodus", Distractor2 = "Proximo", Distractor3 = "Juba" },
            new Quote { Id = 10, MovieId = 10, QuoteText = "The first rule of Fight Club is: you do not talk about Fight Club.", CorrectCharacter = "Tyler Durden", Distractor1 = "Narrator", Distractor2 = "Marla Singer", Distractor3 = "Robert Paulson" },
            new Quote { Id = 11, MovieId = 11, QuoteText = "Love is the one thing we're capable of perceiving that transcends dimensions of time and space.", CorrectCharacter = "Amelia Brand", Distractor1 = "Cooper", Distractor2 = "Murph", Distractor3 = "Professor Brand" },
            new Quote { Id = 12, MovieId = 12, QuoteText = "You shall not pass!", CorrectCharacter = "Gandalf", Distractor1 = "Aragorn", Distractor2 = "Frodo Baggins", Distractor3 = "Boromir" },
            new Quote { Id = 13, MovieId = 13, QuoteText = "Help me, Obi-Wan Kenobi. You're my only hope.", CorrectCharacter = "Princess Leia", Distractor1 = "Luke Skywalker", Distractor2 = "Han Solo", Distractor3 = "C-3PO" },
            new Quote { Id = 14, MovieId = 14, QuoteText = "Life, uh, finds a way.", CorrectCharacter = "Ian Malcolm", Distractor1 = "Alan Grant", Distractor2 = "John Hammond", Distractor3 = "Ellie Sattler" }
        );

        // Seedowanie przykładowej historii gier 1:N (GameHistory)
        modelBuilder.Entity<GameHistory>().HasData(
            new GameHistory
            {
                Id = 1,
                UserId = 2,
                GameType = "Filmdle",
                Score = 100,
                PlayedAt = seedDate,
                IsDaily = true
            }
        );
    }

    /// <summary>
    /// Dodatkowa asekuracja seedowania przy starcie aplikacji, gwarantująca spójność
    /// nawet gdy plik bazy danych został wcześniej utworzony bez danych początkowych.
    /// </summary>
    public static async Task EnsureSeededAsync(AppDbContext context, IPasswordHasher<User> hasher)
    {
        if (!await context.Users.AnyAsync())
        {
            var admin = new User
            {
                Username = "admin",
                Email = "admin@Filmdle.pl",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var player = new User
            {
                Username = "gracz",
                Email = "gracz@Filmdle.pl",
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };
            player.PasswordHash = hasher.HashPassword(player, "User123!");

            context.Users.AddRange(admin, player);
            await context.SaveChangesAsync();
        }
    }
}