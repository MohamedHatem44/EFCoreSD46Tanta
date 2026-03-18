using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.Project.Models
{
    public class Instructor
    {
        /*------------------------------------------------------------------*/
        // Using Data Annotations
        /*------------------------------------------------------------------*/
        [Key]
        public int Ins_Id { get; set; }

        [Required]
        [MaxLength(50)]
        [MinLength(3)] // For Validation (DataAnnotations, Fluent Validation)
        public string Ins_Name { get; set; }

        [Required]
        [MaxLength(250)]
        public string Ins_Description { get; set; }

        [Column(TypeName = "decimal(8,2)")] // Total 8 => 123456.78
        [Range(1000,2000)]
        public decimal Salary { get; set; }

        [StringLength(250, MinimumLength = 12)]
        public string Address { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        //public bool IsDeleted { get; set; }
        /*------------------------------------------------------------------*/
        // Not in DB
        // Fluent API => Ignore
        [NotMapped]
        public int NoOfCourses { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Department
        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public virtual Department? Department { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Course
        public virtual ICollection<Course> Courses { get; set; }
        = new HashSet<Course>();
        /*------------------------------------------------------------------*/
        // Relation With Car
        public virtual Car? Car { get; set; }
        /*------------------------------------------------------------------*/
    }
}
