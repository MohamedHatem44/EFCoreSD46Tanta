namespace EFCoreDay02.ManyToManyV01.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Instructor> Instructors { get; set; }
        = new HashSet<Instructor>();
    }
}
