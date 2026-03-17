using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.Self.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Manager
        [ForeignKey("Manager")]
        public int ManagerId { get; set; }
        public virtual Employee Manager { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Employee> Employees { get; set; }
        = new HashSet<Employee>();
        /*------------------------------------------------------------------*/
    }
}
