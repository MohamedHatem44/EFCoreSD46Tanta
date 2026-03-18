using EFCoreDay02.Project.Context;
using EFCoreDay02.Project.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay02.Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext db = new AppDbContext();

            Department department = new Department
            {
                DepartmentName = "SD",
                DepartmentDescription = "Test"
            };
            db.Add(department);
            db.SaveChanges();

            Instructor instructor = new Instructor
            {
                Ins_Name = "aaa",
                Ins_Description = "Test",
                Salary = 1500,
                Address = "TestTestTest",
                Email = "Test@mail.com",
                DeptId = 1
            };
            db.Add(instructor);
            db.SaveChanges();

            // Get All
            // IsDeleted = false only

            // AdminPanel
            // IsDeleted = Ture => Restore
            var inss = db.Instructors.IgnoreQueryFilters();
        }
    }
}
