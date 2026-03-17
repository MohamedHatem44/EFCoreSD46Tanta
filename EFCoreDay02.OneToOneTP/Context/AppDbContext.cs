using EFCoreDay02.OneToOneTP.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace EFCoreDay02.OneToOneTP.Context
{
    // EF Run Time
    public class AppDbContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;DataBase=SDTandaD02OneTP;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        // Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.Entity<Blog>()
            //    .HasOne(e => e.Header)
            //    .WithOne(e => e.Blog)
            //    .HasForeignKey<BlogHeader>(e => e.BlogId)
            //    .IsRequired();

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Car)
                .WithOne(e => e.Employee)
                .HasForeignKey<Car>(c => c.EmployeeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
        }
        /*------------------------------------------------------------------*/
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Car> Cars { get; set; }
        /*------------------------------------------------------------------*/
    }
}