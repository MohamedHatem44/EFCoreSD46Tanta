namespace EFCoreDay02.OneToOnePP.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual EmployeeCar? EmployeeCar { get; set; }
        /*------------------------------------------------------------------*/
    }
}
