namespace EFCoreDay02.DBMigration.Models
{
    public class Department
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Employee> Employees { get; set; }
        = new HashSet<Employee>();
        /*------------------------------------------------------------------*/
        public override string ToString()
        {
            return $"Department Id: {Id}, Department Name: {Name}";
        }
        /*------------------------------------------------------------------*/
    }
}
