namespace EFCoreDay02.OneToOneTP.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        /*------------------------------------------------------------------*/
        public virtual Car Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
