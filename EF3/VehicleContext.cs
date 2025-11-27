using EF2.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EF2
{
    internal class VehicleContext
    {
        public DbSet<Vehicle> Vehicles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Your_Connection_String_Here");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // TPH – Single Table
            modelBuilder.Entity<Vehicle>()
                .HasDiscriminator<string>("VehicleType")
                .HasValue<Vehicle>("Vehicle")
                .HasValue<Car>("Car")
                .HasValue<Bus>("Bus");
        }
    }
}
