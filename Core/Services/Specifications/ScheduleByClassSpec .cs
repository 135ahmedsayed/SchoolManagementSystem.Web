using Domain.Models.SchoolEntity;

namespace Services.Specifications;
public class ScheduleByClassSpec : BaseSpecifications<Schedule,int>
{
    public ScheduleByClassSpec(int classId)
        : base(s => s.ClassRoomId == classId)
    {
        AddIncludes(s => s.ClassRoom);
        AddIncludes(s => s.Subject);
        AddIncludes(s => s.Teacher);

        AddOrderBy(s => s.Day);
        AddOrderBy(s => s.StartTime);
    }
}
