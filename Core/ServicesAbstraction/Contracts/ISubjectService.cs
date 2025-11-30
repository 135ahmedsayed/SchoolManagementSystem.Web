using Shared.DTOs.Subject;

namespace ServicesAbstraction.Contracts;
//role Admin, Teacher , Receptionist

public interface ISubjectService
{
    Task<IEnumerable<SubjectResponseDto>> GetAllSubjectAsync(CancellationToken cancellationToken = default);
    Task<SubjectResponseDto> GetBySubjectIdAsync(int id , CancellationToken cancellationToken = default);
    Task<SubjectResponseDto> CreateSubjectAsync(CreateAndUpdateSubjectDto Subjectdto , CancellationToken cancellationToken = default);
    Task<SubjectResponseDto> UpdateSubjectAsync(int id, CreateAndUpdateSubjectDto Subjectdto , CancellationToken cancellationToken = default);
    Task<bool> DeleteSubjectAsync(int id , CancellationToken cancellationToken = default);

    Task<bool> AssignTeacherAsync(int subjectId, int teacherId , CancellationToken cancellationToken = default);
}
