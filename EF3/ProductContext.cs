using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2
{
    internal class ProductContext: DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Electronics> Electronics { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Your_Connection_String_Here");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TPC – Table per Concrete class
            modelBuilder.Entity<Book>().ToTable("Books");
            modelBuilder.Entity<Electronics>().ToTable("Electronics");
        }
    }
}
