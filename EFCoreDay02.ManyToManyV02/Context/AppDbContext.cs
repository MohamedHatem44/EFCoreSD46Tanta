using EFCoreDay02.ManyToManyV02.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay02.ManyToManyV02.Context
{
    // EF Run Time
    public class AppDbContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;DataBase=SDTandaD02MMV02;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        // Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department_Instructor>()
                .HasKey(di => new { di.DepartmentId, di.InstructorId });
        }
        /*------------------------------------------------------------------*/
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instructor> Instructors { get; set; }
        public virtual DbSet<Department_Instructor> Department_Instructors { get; set; }
        /*------------------------------------------------------------------*/
    }
}