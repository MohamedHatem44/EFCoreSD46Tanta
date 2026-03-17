using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.DBMigration.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string? Name { get; set; }
        //public string? Address { get; set; }
        //public string? Address1 { get; set; }
        //public string? Address2 { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        /*------------------------------------------------------------------*/
        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; } = null!;
        /*------------------------------------------------------------------*/
        override public string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Age: {Age}, Salary: {Salary}, Depratment Id: {DepartmentId}";
        }
        /*------------------------------------------------------------------*/
    }
}
