namespace EFCoreDay02.ManyToManyV01.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public virtual ICollection<Department> Departments { get; set; }
        = new HashSet<Department>();
    }
}
