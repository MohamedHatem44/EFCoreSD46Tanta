using EFCoreDay02.Project.Configuration;
using EFCoreDay02.Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay02.Project.Context
{
    // EF Run Time
    public class AppDbContext : DbContext
    {
        /*------------------------------------------------------------------*/
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "Server=MOHAMED-HATEM\\SQLEXPRESS;DataBase=SDTandaD02Project;Trusted_Connection=true;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connectionString);
        }
        /*------------------------------------------------------------------*/
        // Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student_Course>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<Instructor>().Ignore(i => i.NoOfCourses);

            #region Course => Old
            //modelBuilder.Entity<Course>()
            //    .HasKey(c => c.Crs_Id);

            //modelBuilder.Entity<Course>()
            //    .Property(c => c.Crs_Name)
            //    .HasMaxLength(250);

            //modelBuilder.Entity<Course>()
            //    .Property(c => c.Crs_Description)
            //    .HasMaxLength(250);
            #endregion

            #region Course => New
            modelBuilder.Entity<Course>(c =>
            {
                c.HasKey(c => c.Crs_Id);
                c.Property(c => c.Crs_Name).HasMaxLength(25);
                c.Property(c => c.Crs_Description).HasMaxLength(250);
            });
            #endregion

            // Configuration Files
            //modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Identity Tables
            base.OnModelCreating(modelBuilder);
        }
        /*------------------------------------------------------------------*/
        #region Tables
        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<Course> Courses { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Instructor> Instructors { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Student_Course> Student_Courses { get; set; } 
        #endregion
        /*------------------------------------------------------------------*/
    }
}