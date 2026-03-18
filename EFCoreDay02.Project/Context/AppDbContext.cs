using EFCoreDay02.Project.Configuration;
using EFCoreDay02.Project.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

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

            // Where(IsDeleted == false)
            //modelBuilder.Entity<Instructor>().HasQueryFilter(i => !i.IsDeleted);
        }
        /*------------------------------------------------------------------*/
        public override int SaveChanges()
        {
            // Validation before saving
            var enitites = from e in ChangeTracker.Entries()
                           where e.State == EntityState.Modified || e.State == EntityState.Added
                           select e.Entity;

            foreach (var item in enitites)
            {
                // Validate
                var validationContext = new ValidationContext(item);
                Validator.ValidateObject(item, validationContext, true);
            }

            // Keep
            return base.SaveChanges();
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

// CreatedOn Time
// CreatedBy User
// ModifiedOn
// ModifiedBy
// IsDeleted
// DeletedOn

// LastPasswordChangeAt
// LastPPChangedAt
// LastLoginAt

// Identity
// AppUser : IdentityUser