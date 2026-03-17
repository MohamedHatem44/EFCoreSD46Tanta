using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.OneToOnePP.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string CarModel { get; set; }
        public string CarName { get; set; }
        /*------------------------------------------------------------------*/
        public virtual EmployeeCar? EmployeeCar { get; set; }
        /*------------------------------------------------------------------*/
    }
}
