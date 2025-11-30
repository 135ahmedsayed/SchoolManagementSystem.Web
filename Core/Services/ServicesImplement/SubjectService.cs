


using Shared.DTOs.Subject;

namespace Services.ServicesImplement;

public class SubjectService(IUnitOfWork unitOfWork , IMapper mapper) : ISubjectService
{
    #region CRUD Operations
    public async Task<IEnumerable<SubjectResponseDto>> GetAllSubjectAsync(CancellationToken cancellationToken = default)
    {
        var subject = await unitOfWork.GetRepository<Subject, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<SubjectResponseDto>>(subject);
    }

    public async Task<SubjectResponseDto> GetBySubjectIdAsync(int id , CancellationToken cancellationToken = default)
    {
        var subject = await unitOfWork.GetRepository<Subject, int>().GetByIdAsync(id , cancellationToken);
        return subject is null ? throw new SubjectNotFoundException(id) : mapper.Map<SubjectResponseDto>(subject);
    }

    public async Task<SubjectResponseDto> CreateSubjectAsync(CreateAndUpdateSubjectDto Subjectdto , CancellationToken cancellationToken = default)
    {
        var subject = mapper.Map<Subject>(Subjectdto);
        await unitOfWork.GetRepository<Subject, int>().AddAsync(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<SubjectResponseDto>(subject);
    }
    public async Task<bool> DeleteSubjectAsync(int id , CancellationToken cancellationToken = default)
    {
        var subject = await unitOfWork.GetRepository<Subject, int>().GetByIdAsync(id , cancellationToken);
        if (subject == null)
            return false;
        unitOfWork.GetRepository<Subject, int>().Delete(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
    public async Task<SubjectResponseDto> UpdateSubjectAsync(int id, CreateAndUpdateSubjectDto Subjectdto , CancellationToken cancellationToken = default)
    {
        var subject =await unitOfWork.GetRepository<Subject, int>().GetByIdAsync(id, cancellationToken);
        if (subject == null)
            return null;
        mapper.Map(Subjectdto, subject);
        unitOfWork.GetRepository<Subject, int>().Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<SubjectResponseDto>(subject);
    }
    #endregion
    //////////////////////////////////////////////////////////////////////////////////
    ///use cases
    public async Task<bool> AssignTeacherAsync(int subjectId, int teacherId , CancellationToken cancellationToken = default)
    {
        var subject = await unitOfWork.GetRepository<Subject, int>().GetByIdAsync(subjectId, cancellationToken);
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetByIdAsync(teacherId, cancellationToken);
        if (subject == null || teacher == null)
            return false;
        subject.TeacherId= teacher.Id;
        unitOfWork.GetRepository<Subject, int>().Update(subject);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
