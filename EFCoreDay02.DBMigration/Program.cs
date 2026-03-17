using EFCoreDay02.DBMigration.Context;
using EFCoreDay02.DBMigration.Models;

namespace EFCoreDay02.DBMigration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            AppDbContext db = new AppDbContext();
            /*------------------------------------------------------------------*/
            #region Db Creation Strategy
            // Migration

            // Add-Migration
            // Name
            // Add-Migration <Name>

            // Update-DataBase

            // Remove-Migration
            #endregion
            /*------------------------------------------------------------------*/
            #region Crud
            //Department department = new Department { Name = "SD" };
            //db.Add(department);

            //Employee e1 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };
            //Employee e2 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };
            //Employee e3 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };
            //Employee e4 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };
            //Employee e5 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };

            //db.AddRange(e1, e2, e3, e4, e5);
            //db.SaveChanges();

            //var emp = db.Employees.ToList().First();
            //Console.WriteLine(emp);
            #endregion
            /*------------------------------------------------------------------*/
            #region TestGuid
            //// 02A9D44A-1985-4D2C-7AFB-08DE84268D2F
            //var test1 = new TestGuid();
            //var test2 = new TestGuid { Id = Guid.NewGuid() };
            //db.Add(test1);
            //db.Add(test2);
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
