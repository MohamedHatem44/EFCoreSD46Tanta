using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.Project.Models
{
    public class Car
    {
        /*------------------------------------------------------------------*/
        public int CarId { get; set; }
        [StringLength(50)]
        public required string CarModel { get; set; }
        [StringLength(50)]
        public required string CarNumber { get; set; }
        public int Year { get; set; }
        /*------------------------------------------------------------------*/
        [ForeignKey("Instructor")]
        public int InstructorId { get; set; }
        public virtual Instructor? Instructor { get; set; }
        /*------------------------------------------------------------------*/
    }
}
