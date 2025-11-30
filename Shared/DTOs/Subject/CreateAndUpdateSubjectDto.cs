namespace Shared.DTOs.Subject;
public class CreateAndUpdateSubjectDto
{
#nullable disable
    public string SubjectName { get; set; }
    public string Description { get; set; }
    public int GradeId { get; set; }
    public int TeacherId { get; set; }
}
