using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDay02.Project.Models
{
    public class Student_Course
    {
        /*------------------------------------------------------------------*/
        // Relation With Student
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Course
        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        /*------------------------------------------------------------------*/
    }
}
