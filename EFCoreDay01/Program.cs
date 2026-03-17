using Azure;
using EFCoreDay01.Context;
using EFCoreDay01.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDay01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            AppDbContext db = new AppDbContext();
            /*------------------------------------------------------------------*/
            #region Db Creation Strategy
            // 1- EnsureCreated
            // 2- Migration

            // Dev Only
            // EnsureDeleted
            // ensures that the database for the context does not exist.
            // If it does not exist, no action is taken.
            // If it does exist then the database is deleted.
            db.Database.EnsureDeleted();

            // EnsureCreated
            // • If the database exists and has any tables, then no action is taken. Nothing
            // is done to ensure the database schema is compatible with the Entity Framework
            // model.
            // • If the database exists but does not have any tables, then the Entity Framework
            // model is used to create the database schema.
            // • If the database does not exist, then the database is created and the Entity
            // Framework model is used to create the database schema.
            db.Database.EnsureCreated();
            #endregion
            /*------------------------------------------------------------------*/
            #region Employee
            //Employee e1 = new Employee
            //{
            //    Name = "Ahmed",
            //    Age = 25,
            //    Salary = 50000
            //};

            ////// Add Employee To Loacl Container
            //db.Employees.Add(e1);
            //// db.Add(e1);

            ////// Affect To DataBase
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
            #region Department
            //Department d1 = new Department
            //{
            //    Name = "UI",
            //};

            ////// Add Department To Loacl Container
            //db.Departments.Add(d1);
            //// db.Add(e1);

            ////// Affect To DataBase
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
            #region Relation Between Employee And Department
            //// V01
            //Employee e1 = new Employee
            //{
            //    Name = "Ahmed",
            //    Age = 25,
            //    Salary = 50000,
            //    DepartmentId = 2
            //};

            ////// Add Employee To Loacl Container
            //db.Employees.Add(e1);
            //// db.Add(e1);

            ////// Affect To DataBase
            //db.SaveChanges();

            //// V02
            //var department = db.Departments.FirstOrDefault();
            //// Check If department == null
            //Employee e2 = new Employee
            //{
            //    Name = "Ahmed",
            //    Age = 25,
            //    Salary = 50000,
            //    Department = department
            //};

            ////// Add Employee To Loacl Container
            //db.Employees.Add(e2);
            //// db.Add(e1);

            ////// Affect To DataBase
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
            #region Relation Between Employee And Department Shadow FK
            //var department = db.Departments.FirstOrDefault();
            //Employee e1 = new Employee
            //{
            //    Name = "Ahmed",
            //    Age = 25,
            //    Salary = 50000,
            //    Department = department
            //};

            //db.Employees.Add(e1);
            //db.SaveChanges();
            #endregion
            /*------------------------------------------------------------------*/
            #region Crud
            //db.Database.EnsureDeleted();
            //db.Database.EnsureCreated();

            #region Add Departments
            //Department d1 = new Department { Name = "SD" };
            //Department d2 = new Department { Name = "UI" };
            //Department d3 = new Department { Name = "PD" };
            //Department d4 = new Department { Name = "Mob" };
            //Department d5 = new Department { Name = "WC" };

            ////db.Departments.AddRange(new Department[] { d1, d2, d3, d4, d5 });
            //db.AddRange(d1, d2, d3, d4, d5);
            //db.SaveChanges();
            #endregion

            #region Add Employees
            //Employee e1 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 1 };
            //Employee e2 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 2 };
            //Employee e3 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 3 };
            //Employee e4 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 4 };
            //Employee e5 = new Employee { Name = "Ahmed", Age = 25, Salary = 50000, DepartmentId = 5 };

            //db.AddRange(e1, e2, e3, e4, e5);
            //db.SaveChanges(); 
            #endregion

            #region Get Employees
            //// SELECT [e].[Id], [e].[Age], [e].[DepartmentId], [e].[Name], [e].[Salary]
            //// FROM[Employees] AS[e]
            //var allEmps = db.Employees;
            //foreach (var item in allEmps)
            //{
            //    Console.WriteLine(item);
            //}

            //// SELECT TOP(1) [e].[Id], [e].[Age], [e].[DepartmentId], [e].[Name], [e].[Salary]
            //// FROM[Employees] AS[e]
            //var emp = db.Employees.FirstOrDefault();
            //Console.WriteLine(emp.Department);

            //// Eager Loading
            //// SELECT [e].[Id], [e].[Age], [e].[DepartmentId], [e].[Name], [e].[Salary], [d].[Id], [d].[Name]
            //// FROM[Employees] AS[e]
            //// INNER JOIN[Departments] AS[d] ON[e].[DepartmentId] = [d].[Id]
            //var employees = db.Employees.Include(e => e.Department);
            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item);
            //}

            //// N + 1 Problem
            //// There is already an open DataReader associated with this Connection which must be closed first
            //var employees = db.Employees.ToList();
            //foreach (var item in employees)
            //{
            //    Console.WriteLine(item.Department);
            //}
            #endregion

            #region Update
            //// V01 => Recommended
            //// 1- Catch To Update
            //var employeeToUpdate = db.Employees.FirstOrDefault();
            //if (employeeToUpdate is not null)
            //{
            //    // 2- Update
            //    employeeToUpdate.Name = "Updated";
            //    db.SaveChanges();
            //}

            //// V02
            //var employeeToUpdateV02 = new Employee { Id = 2, Name = "New", DepartmentId = 3 };
            //db.Update(employeeToUpdateV02);
            //db.SaveChanges();
            #endregion

            #region Delete
            //// 1- Catch To Delete
            //var employeeToDelete = db.Employees.FirstOrDefault();
            //if (employeeToDelete is not null)
            //{
            //    // 2- Delete
            //    db.Remove(employeeToDelete);
            //    db.SaveChanges();
            //}
            #endregion
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
