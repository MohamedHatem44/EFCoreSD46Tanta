using EFCoreDay02.OneToOnePP.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay02.OneToOnePP.Context
{
    // EF Run Time
    public class AppDbContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;DataBase=SDTandaD02OnePP;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        // Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity Tables
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<EmployeeCar>().HasKey(ec => new { ec.EmployeeId, ec.CarId });
        }
        /*------------------------------------------------------------------*/
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<EmployeeCar> EmployeeCars { get; set; }
        /*------------------------------------------------------------------*/
    }
}