using Microsoft.EntityFrameworkCore;
using BibliotekaK32.Models;

namespace BibliotekaK32.Data
{
    public class LibraryContext : DbContext // tu tworzymy tabele sql
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Copy> Copies { get; set; }


        protected override void OnModelCreating (ModelBuilder modelBuilder)//tu okreslam wymagania co do kolumn w sql
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>(entity =>
            {

                entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
                entity.HasOne(b => b.Author)//kazda ksiazka ma jednego autora
                    .WithMany(a => a.Books)//kazdy autor ma wiele ksiazek
                    .HasForeignKey(b => b.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);

            });
            
            modelBuilder.Entity<Copy>(entity =>
            {
             
                entity.HasOne(c => c.Book)//kazda kopa ma jedna ksiazke
                .WithMany(b => b.Copies)
                .HasForeignKey(c => c.BookId)
                .OnDelete (DeleteBehavior.Cascade);
                
 
            });

            modelBuilder.Entity<Author>( entity =>
                {
                    entity.Property(a => a.FirstName).IsRequired().HasMaxLength(30);
                    entity.Property(a => a.LastName).IsRequired().HasMaxLength(30);
                });
        }

    }
}
