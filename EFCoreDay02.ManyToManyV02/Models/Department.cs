namespace EFCoreDay02.ManyToManyV02.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Department_Instructor> Department_Instructors { get; set; }
        = new HashSet<Department_Instructor>();
    }
}
