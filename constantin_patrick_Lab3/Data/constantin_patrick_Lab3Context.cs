using Microsoft.EntityFrameworkCore;
using constantin_patrick_Lab3.Models;

namespace constantin_patrick_Lab3.Data;

public class constantin_patrick_Lab3Context : DbContext
{
    public constantin_patrick_Lab3Context(DbContextOptions<constantin_patrick_Lab3Context> options) : base(options)
    {
    }

    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();
    public DbSet<Author> Author => Set<Author>();
        public DbSet<Category> Category => Set<Category>();
        public DbSet<BookCategory> BookCategory => Set<BookCategory>();
}
