using EFCoreDay01.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay01.Context
{
    // EF Run Time
    public class AppDbContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;DataBase=SDTandaD01;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder
                .UseLazyLoadingProxies()
                .UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        // Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // modelBuilder.Entity<Employee>().HasKey(e => e.Emp_Id);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DeptId)
                .IsRequired();

            //modelBuilder.Entity<Department>()
            //    .HasMany(d => d.Employees)
            //    .WithOne(e => e.Department)
            //    .HasForeignKey(e => e.DeptId)
            //    .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        // 1- Class => Table DB
        // 2- Local Container
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        /*------------------------------------------------------------------*/
    }
}