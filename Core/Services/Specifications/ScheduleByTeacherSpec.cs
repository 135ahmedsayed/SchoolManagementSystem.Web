
namespace Services.Specifications;
public class ScheduleByTeacherSpec : BaseSpecifications<Schedule, int>
{
    public ScheduleByTeacherSpec(int teacherId)
        : base(s => s.TeacherId == teacherId)
    {
        AddIncludes(s => s.ClassRoom);
        AddIncludes(s => s.Subject);
        AddIncludes(s => s.Teacher);
        AddOrderBy(s => s.Day);
        AddOrderBy(s => s.StartTime);
    }
}
