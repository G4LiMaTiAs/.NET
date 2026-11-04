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
            }
        );

        // Seedowanie aktorów
        modelBuilder.Entity<Actor>().HasData(
            new Actor { Id = 1, FullName = "Leonardo DiCaprio", Stage1ImageHash = "leo_px_16", Stage2ImageHash = "leo_px_64", FullImageHash = "leo_full" },
            new Actor { Id = 2, FullName = "Cillian Murphy", Stage1ImageHash = "cillian_px_16", Stage2ImageHash = "cillian_px_64", FullImageHash = "cillian_full" },
            new Actor { Id = 3, FullName = "Marlon Brando", Stage1ImageHash = "brando_px_16", Stage2ImageHash = "brando_px_64", FullImageHash = "brando_full" },
            new Actor { Id = 4, FullName = "Al Pacino", Stage1ImageHash = "pacino_px_16", Stage2ImageHash = "pacino_px_64", FullImageHash = "pacino_full" },
            new Actor { Id = 5, FullName = "John Travolta", Stage1ImageHash = "travolta_px_16", Stage2ImageHash = "travolta_px_64", FullImageHash = "travolta_full" },
            new Actor { Id = 6, FullName = "Samuel L. Jackson", Stage1ImageHash = "slj_px_16", Stage2ImageHash = "slj_px_64", FullImageHash = "slj_full" }
        );

        // Seedowanie tabeli łączącej N:M (MovieActor)
        modelBuilder.Entity<MovieActor>().HasData(
            new MovieActor { MovieId = 1, ActorId = 1, CharacterName = "Dom Cobb" },
            new MovieActor { MovieId = 1, ActorId = 2, CharacterName = "Robert Fischer" },
            new MovieActor { MovieId = 2, ActorId = 3, CharacterName = "Don Vito Corleone" },
            new MovieActor { MovieId = 2, ActorId = 4, CharacterName = "Michael Corleone" },
            new MovieActor { MovieId = 3, ActorId = 5, CharacterName = "Vincent Vega" },
            new MovieActor { MovieId = 3, ActorId = 6, CharacterName = "Jules Winnfield" }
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
            }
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