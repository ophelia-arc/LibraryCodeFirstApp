namespace LibraryCodeFirstApp.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<LibraryCodeFirstApp.LibraryContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(LibraryCodeFirstApp.LibraryContext context)
        {
            context.Authors.AddOrUpdate(a => a.FullName,
                new Author { AuthorId = 1, FullName = "Nizami Gəncəvi" },
                new Author { AuthorId = 2, FullName = "Fyodor Dostoyevski" },
                new Author { AuthorId = 3, FullName = "Corc Oruell" }
            );
            context.SaveChanges();

            context.Books.AddOrUpdate(b => b.Title,
                new Book { Title = "Xəmsə", Price = 25.50m, AuthorId = 1 },
                new Book { Title = "Yeddi Gözəl", Price = 18.00m, AuthorId = 1 },
                new Book { Title = "Cinayət və Cəza", Price = 22.00m, AuthorId = 2 },
                new Book { Title = "İdiot", Price = 20.50m, AuthorId = 2 },
                new Book { Title = "1984", Price = 15.00m, AuthorId = 3 },
                new Book { Title = "Heyvanıstan", Price = 12.50m, AuthorId = 3 }
            );

            context.Members.AddOrUpdate(m => m.Email,
                new Member { FullName = "Əli Məmmədov", Email = "ali@mail.com" },
                new Member { FullName = "Aysel Həsənova", Email = "aysel@mail.com" }
            );
        } 
    }
}
