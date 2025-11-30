namespace Domain.Models.SchoolEntity;
public class Grade : BaseEntity<int>
{
#nullable disable

    public string Name { get; set; }
    public ICollection<ClassRoom> ClassRooms { get; set; } = []; //M(ClassRoom)-1(Grade)
}
