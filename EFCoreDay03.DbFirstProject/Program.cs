using EFCoreDay03.DbFirstProject.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace EFCoreDay03.DbFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*------------------------------------------------------------------*/
            PubsDbContext db = new PubsDbContext();
            /*------------------------------------------------------------------*/
            //var employees = db.Employees.ToList();
            //foreach (var employee in employees)
            //{
            //    Console.WriteLine(employee.Fname);
            //}
            /*------------------------------------------------------------------*/
            #region Tracking
            //// EF By Default Track record that retrive from database
            //// and save it into memory (cache) and this cache is called Local
            //// Use Local Memory to avoid query to database and improve perforamance
            //// Save DB overhead
            //// Track And Change Happen in entities

            //var employee = db.Employees.FirstOrDefault();
            ////db.ChangeTracker.Clear();
            //employee.Fname = "Updated 1";
            //db.SaveChanges(); // Sync with DB

            //Console.WriteLine("-------------------------------------");
            //Console.WriteLine(db.Employees.Count()); // 43
            //Console.WriteLine("-------------------------------------");
            //Console.WriteLine(db.Employees.Local.Count()); // 0
            //var employees = db.Employees;
            //Console.WriteLine(db.Employees.Local.Count()); // 0
            //Console.WriteLine("-------------------------------------");

            //Console.WriteLine("-------------------------------------");
            //Console.WriteLine(db.Employees.Count()); // 43
            //Console.WriteLine("-------------------------------------");
            //Console.WriteLine(db.Employees.Local.Count()); // 0
            //var employees = db.Employees.ToList();
            //Console.WriteLine(db.Employees.Local.Count()); // 0
            //Console.WriteLine("-------------------------------------");

            //var emps0 = db.Employees.Where(e => e.JobLvl < 100);
            //Console.WriteLine(db.Employees.Local.Count()); // 0

            //var emps1 = db.Employees.Where(e=>e.JobLvl < 100).ToList();
            //Console.WriteLine(emps1.Count());  // 12
            //Console.WriteLine(db.Employees.Local.Count()); // 12

            //var emps2 = db.Employees.Where(e => e.JobLvl >= 100).ToList();
            //Console.WriteLine(emps2.Count());  // 31
            //Console.WriteLine(db.Employees.Local.Count()); // 43

            ////db.ChangeTracker.Clear();

            //var emps3 = db.Employees.Local.ToList();
            //Console.WriteLine(db.Employees.Local.Count());
            //foreach (var item in emps3)
            //{
            //    Console.WriteLine(item.Fname);
            //}


            // Get All => No Tracking
            // Get One => Tracking

            //var emps4 = db.Employees.ToList();
            //Console.WriteLine(db.Employees.Local.Count());
            //Console.WriteLine("----------------------------------");
            //var emps5 = db.Employees.AsNoTracking().ToList();
            //Console.WriteLine(db.Employees.Local.Count());
            #endregion
            /*------------------------------------------------------------------*/
            #region Explicit Loading
            //// Load Data in the First Request
            //Console.WriteLine(db.Employees.Local.Count()); // 0

            ////db.Employees.Local.Clear();
            //db.Employees.Load();

            //Console.WriteLine(db.Employees.Local.Count()); // 43
            #endregion
            /*------------------------------------------------------------------*/
            #region Find
            //// Find Return Single Record By Primary Key
            //// Find(PK[])
            //// By Default
            //// - Search in Local Memory if Found Return Element
            //// - If Not Found Connect DB search into Db and return it and save into loacl memory
            //// - If Not Found Return null and No Errors

            //var employees = db.Employees.ToList(); // AsNoTracking

            //// exec sp_executesql N'SELECT TOP(1) [e].[emp_id], [e].[fname], [e].[hire_date], [e].[job_id],
            //// [e].[job_lvl], [e].[lname], [e].[minit], [e].[pub_id]
            //// FROM[employee] AS[e]
            //// WHERE[e].[emp_id] = @__p_0',N'@__p_0 varchar(8000)',@__p_0='PSA89086Mqq'
            //var employee = db.Employees.Find("PSA89086M");
            //if (employee is not null)
            //{
            //    Console.WriteLine(employee.Fname);
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}
            #endregion
            /*------------------------------------------------------------------*/
            #region
            //// AsQueryable => Execute Query in DB
            //// System.Linq.IQueryable
            //// Filter in DB level

            //// AsEnumerable => Execute Query in Memory
            //// System.Collection
            //// Filter in Memory level

            //Console.WriteLine("--------------------------------------------");
            ////SELECT[e].[emp_id], [e].[fname],
            ////[e].[hire_date], [e].[job_id], [e].[job_lvl],
            ////[e].[lname], [e].[minit], [e].[pub_id]
            ////FROM[employee] AS[e]
            ////WHERE[e].[job_lvl] < CAST(100 AS tinyint)
            //var q1 = db.Employees.AsQueryable();
            //var q1F = q1.Where(e => e.JobLvl < 100).ToList();
            //foreach (var item in q1F)
            //{
            //    Console.WriteLine(item.Fname);
            //}
            //Console.WriteLine("--------------------------------------------");
            ////SELECT[e].[emp_id], [e].[fname], [e].[hire_date], [e].[job_id],\
            ////[e].[job_lvl], [e].[lname], [e].[minit], [e].[pub_id]
            ////FROM[employee] AS[e]
            //var q2 = db.Employees.AsEnumerable();
            //var q2F = q2.Where(e => e.JobLvl < 100).ToList();
            //foreach (var item in q2F)
            //{
            //    Console.WriteLine(item.Fname);
            //}
            //Console.WriteLine("--------------------------------------------");
            #endregion
            /*------------------------------------------------------------------*/
            #region SQL Query
            //// Select * from authors

            //var q1 = db.Authors.FromSqlRaw("select * from authors").ToList();
            //var q2 = db.Authors.FromSqlRaw("select * from authors").OrderBy(a=>a.AuFname).ToList();
            //foreach (var item in q2)
            //{
            //    Console.WriteLine(item.AuFname);
            //}

            //var id = "172-32-1176";
            //// Select * from authors where au_Id = '172-32-1176'
            ////select * from authors where au_id='172-32-1176'
            //var q3 = db.Authors.FromSqlRaw($"select * from authors where au_id='{id}'").ToList();

            ////exec sp_executesql N'select * from authors where au_id= @id
            ////',N'@id nvarchar(11)',@id=N'172 - 32 - 1176'
            //var q4 = db.Authors.FromSqlRaw($"select * from authors where au_id= @id", new SqlParameter("@id", id)).ToList();

            //exec sp_executesql N'select * from authors where au_id=''@p0''
            //',N'@p0 nvarchar(4000)',@p0=N'172 - 32 - 1176'
            //var q5 = db.Authors.FromSqlInterpolated($"select * from authors where au_id='{id}'").ToList();

            //// exec getallauthors
            //var q6 = db.Authors.FromSqlRaw("exec getallauthors").ToList();

            //// SP Can't Encabsulated into anthor query and can't bu with where or order by
            //var q7 = db.Authors.FromSqlRaw("exec getallauthors").OrderBy(a=>a.AuFname).ToList();
            //foreach (var item in q7)
            //{
            //    Console.WriteLine(item.AuFname);
            //}
            #endregion
            /*------------------------------------------------------------------*/
        }
    }
}
