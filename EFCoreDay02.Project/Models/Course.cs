namespace EFCoreDay02.Project.Models
{
    public class Course
    {
        /*------------------------------------------------------------------*/
        // Fluent API Configuration
        /*------------------------------------------------------------------*/
        public int Crs_Id { get; set; }
        public required string Crs_Name { get; set; }
        public string? Crs_Description { get; set; }
        public int NoOfHours { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Instructor
        public virtual ICollection<Instructor> Instructors { get; set; }
        = new HashSet<Instructor>();
        /*------------------------------------------------------------------*/
        // Relation With Student_Course
        public virtual ICollection<Student_Course> StudentCourses { get; set; }
        = new HashSet<Student_Course>();
        /*------------------------------------------------------------------*/
    }
}
