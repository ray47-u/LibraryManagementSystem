using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext>options):base(options)
        {

        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Author
            modelBuilder.Entity<Author>(entity =>
            { entity.HasKey(a => a.Id);
                entity.Property(a=>a.FirstName)
                .IsRequired()
                .HasMaxLength(100);
                entity.Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(a => a.DateOfBirth)
                .IsRequired(false);

            }
            );

            //Books
            modelBuilder.Entity<Book>(entity=>
            {
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(b => b.ISBN)
                      .IsRequired()
                      .HasMaxLength(13);
                entity.HasIndex(b => b.ISBN)
                      .IsUnique();
                entity.Property(b => b.TotalCopies)
                      .IsRequired();
                entity.Property(b => b.AvailableCopies)
                      .IsRequired();

                entity.ToTable(tb =>
                    tb.HasCheckConstraint("CK_Books_AvailableCopies", "[AvailableCopies]<=[TotalCopies]")
                );

                entity.HasOne(b => b.Author)
                      .WithMany(a => a.Books)
                      .HasForeignKey(b => b.AuthorId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // BorrowRecord
            modelBuilder.Entity<BorrowRecord>(entity =>
            {
                entity.HasKey(br => br.Id);
                entity.Property(br => br.StudentName)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(br => br.BorrowDate)
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(br => br.ReturnDate)
                      .IsRequired(false);

                entity.HasOne(br => br.Book)
                      .WithMany(b => b.BorrowRecords)
                      .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            });
            // Seed Authors
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "George", LastName = "Orwell", DateOfBirth = new DateTime(1903, 6, 25) },
                new Author { Id = 2, FirstName = "J.K.", LastName = "Rowling", DateOfBirth = new DateTime(1965, 7, 31) },
                new Author { Id = 3, FirstName = "Jane", LastName = "Austen", DateOfBirth = new DateTime(1775, 12, 16) }
            );

            // Seed Books
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "1984",
                    ISBN = "1234567890123",
                    PublicationYear = 1949,
                    TotalCopies = 5,
                    AvailableCopies = 3,
                    AuthorId = 1
                },
                new Book
                {
                    Id = 2,
                    Title = "Animal Farm",
                    ISBN = "1234567890124",
                    PublicationYear = 1945,
                    TotalCopies = 4,
                    AvailableCopies = 2,
                    AuthorId = 1
                },
                new Book
                {
                    Id = 3,
                    Title = "Harry Potter and the Sorcerer's Stone",
                    ISBN = "1234567890125",
                    PublicationYear = 1997,
                    TotalCopies = 6,
                    AvailableCopies = 4,
                    AuthorId = 2
                },
                new Book
                {
                    Id = 4,
                    Title = "Pride and Prejudice",
                    ISBN = "1234567890126",
                    PublicationYear = 1813,
                    TotalCopies = 3,
                    AvailableCopies = 1,
                    AuthorId = 3
                }
            );

            // Seed BorrowRecords
            modelBuilder.Entity<BorrowRecord>().HasData(
                new BorrowRecord
                {
                    Id = 1,
                    BookId = 1,
                    StudentName = "Rahim Ahmed",
                    BorrowDate = new DateTime(2026, 3, 1),
                    DueDate = new DateTime(2026, 3, 15),
                    ReturnDate = null
                },
                new BorrowRecord
                {
                    Id = 2,
                    BookId = 1,
                    StudentName = "Karim Hasan",
                    BorrowDate = new DateTime(2026, 2, 20),
                    DueDate = new DateTime(2026, 3, 5),
                    ReturnDate = new DateTime(2026, 3, 4)
                },
                new BorrowRecord
                {
                    Id = 3,
                    BookId = 3,
                    StudentName = "Nusrat Jahan",
                    BorrowDate = new DateTime(2026, 3, 2),
                    DueDate = new DateTime(2026, 3, 16),
                    ReturnDate = null
                });
        }





    }
}
