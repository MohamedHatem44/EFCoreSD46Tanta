namespace EFCoreDay02.Project.Models
{
    public class Student
    {
        /*------------------------------------------------------------------*/
        // External Class Configuration
        /*------------------------------------------------------------------*/
        public int StdId { get; set; }
        public string StdName { get; set; }
        public string StdDesc { get; set; }
        public int Age { get; set; }
        public DateOnly DOF { get; set; }
        public string Email { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Department
        public int DeptId { get; set; }
        public virtual Department? Department { get; set; }
        /*------------------------------------------------------------------*/
        // Relation With Student_Course
        public virtual ICollection<Student_Course> StudentCourses { get; set; }
        = new HashSet<Student_Course>();
        /*------------------------------------------------------------------*/
    }
}
