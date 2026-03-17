using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.ManyToManyV02.Models
{
    //[PrimaryKey("DepartmentId", "Instructor")]
    public class Department_Instructor
    {
        /*------------------------------------------------------------------*/
        // Relation With Department
        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Instructor
        [ForeignKey("Instructor")]
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        /*------------------------------------------------------------------*/
    }
}
