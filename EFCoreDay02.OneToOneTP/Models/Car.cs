using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.OneToOneTP.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }
        public string CarModel { get; set; }
        public string CarName { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
        /*------------------------------------------------------------------*/
    }
}
