using Library.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Context
{
    public class LibraryDbContext : DbContext
    {
        
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
            : base(options)
        {
        }
        public DbSet<Books> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Member> Members { get; set; }    
        public DbSet<Borrow> Borrows { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Many-to-Many: Books ↔ Authors
            modelBuilder.Entity<Books>()
                .HasMany(b => b.Authors)
                .WithMany(a => a.Books)
                .UsingEntity(j => j.ToTable("BookAuthors"));

            // Concurrency Token
           
            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.Member)
                .WithMany(m => m.Borrows)
                .HasForeignKey(b => b.MemberId);

            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.Book)
                .WithMany(bk => bk.Borrows)
                .HasForeignKey(b => b.BookId);

            modelBuilder.Entity<Borrow>()
                .Property(b => b.BorrowDate)
                .HasDefaultValueSql("GETDATE()");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True;"
                );
            }
        }
    }
}