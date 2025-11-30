namespace Domain.Models.SchoolEntity;

public class Department : BaseEntity<int>
{
#nullable disable
    public string Name { get; set; }
    public string Description { get; set; }

    public IEnumerable<Student> students { get; set; } = [];
    public IEnumerable<Teacher> Teachers { get; set; } = [];

}
