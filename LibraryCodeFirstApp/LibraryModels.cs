using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;

namespace LibraryCodeFirstApp
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        public virtual ICollection<Book> Books { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        public decimal Price { get; set; }

        public int AuthorId { get; set; }
        public virtual Author Author { get; set; }

        public virtual ICollection<Loan> Loans { get; set; }
    }

    public class Member
    {
        public int MemberId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, MaxLength(100), Index(IsUnique = true)]
        public string Email { get; set; }

        public virtual ICollection<Loan> Loans { get; set; }
    }

    public class Loan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public virtual Book Book { get; set; }

        public int MemberId { get; set; }
        public virtual Member Member { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; } 
    }

    public class LibraryContext : DbContext
    {
        public LibraryContext() : base("name=LibraryContext")
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
} 