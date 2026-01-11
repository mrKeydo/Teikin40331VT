using Teikin40331Labs.Domain.Entites;

namespace Teikin40331Labs.Api.Data
{
    public static class DbInit
    {
        public static async Task StupAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            using var db = scope.ServiceProvider.GetService<AppDbContext>();

            await db.Authors.AddRangeAsync([
                new Author {Name = "А. Пушкин", NormalizedName = "pushkin" },
                new Author {Name = "Л. Толстой", NormalizedName = "tolstoy" },
                new Author {Name = "Ф. Достоевский", NormalizedName = "dostoevsky" },
                new Author {Name = "М. Булгаков", NormalizedName = "bulgakov" }
                ]);
            await db.SaveChangesAsync();
            await db.Books.AddRangeAsync([
               new Book {Title = "Евгений Онегин", Description = "Роман в стихах", Rating = 9, CoverImage = "/Images/Onegin.jpg", AuthorId = db.Authors.First(a => a.NormalizedName == "pushkin").Id },
               new Book {Title = "Война и мир", Description = "Эпопея", Rating = 10, CoverImage = "/Images/WarAndPeace.jpg", AuthorId = db.Authors.First(a => a.NormalizedName == "tolstoy").Id },
               new Book {Title = "Преступление и наказание", Description = "Психологический роман", Rating = 9, CoverImage = "/Images/CrimeAndPunishment.jpg", AuthorId = db.Authors.First(a => a.NormalizedName == "dostoevsky").Id },
               new Book {Title = "Мастер и Маргарита", Description = "Фантастическая повесть", Rating = 10, CoverImage = "/Images/MasterAndMargarita.jpg", AuthorId = db.Authors.First(a => a.NormalizedName == "bulgakov").Id }
               ]);
            await db.SaveChangesAsync();

        }
    }
}
