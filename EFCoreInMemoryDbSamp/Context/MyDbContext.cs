using EFCoreInMemoryDbSamp.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFCoreInMemoryDbSamp.Context;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
    {
    }

    public DbSet<Author> Authors { get; set; }

    public DbSet<Book> Books { get; set; }


    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId);

        base.OnModelCreating(modelBuilder);
       
    }
}
