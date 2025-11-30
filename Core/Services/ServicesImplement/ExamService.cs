using Shared.DTOs.Exam;

namespace Services.ServicesImplement;

public class ExamService(IUnitOfWork unitOfWork , IMapper mapper) : IExamService
{
    #region CRUD Operations
    public async Task<ExamResponseDto> CreateExamAsync(CreateExamDto dto , CancellationToken cancellationToken = default)
    {
        var exam = mapper.Map<Exam>(dto);
        await unitOfWork.GetRepository<Exam, int>().AddAsync(exam);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ExamResponseDto>(exam);
    }

    public async Task<bool> DeleteExamAsync(int id, CancellationToken cancellationToken = default)
    {
        var exam = await unitOfWork.GetRepository<Exam, int>().GetByIdAsync(id , cancellationToken);
        if (exam == null)
            return false;
        unitOfWork.GetRepository<Exam, int>().Delete(exam);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<ExamResponseDto>> GetAllExamAsync(CancellationToken cancellationToken = default)
    {
        var exams = await unitOfWork.GetRepository<Exam, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<ExamResponseDto>>(exams);
    }

    public async Task<ExamResponseDto> GetByExamIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var exam =await unitOfWork.GetRepository<Exam, int>().GetByIdAsync(id , cancellationToken);
        return exam is null ? throw new ExamNotFoundException(id) : mapper.Map<ExamResponseDto>(exam);
    }
    public async Task<ExamResponseDto> UpdateExamAsync(int id, UpdateExamDto dto , CancellationToken cancellationToken = default)
    {
        var exam = await unitOfWork.GetRepository<Exam, int>().GetByIdAsync(id , cancellationToken);
        if (exam == null)
            return null;
        mapper.Map(dto, exam);
        unitOfWork.GetRepository<Exam, int>().Update(exam);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ExamResponseDto>(exam);
    }


    #endregion
    //////////////////////////////////////////////////////////////////////////////////
    ///use cases
    public async Task<bool> AssignToClassAsync(int examId, int classId  , CancellationToken cancellationToken = default)
    {
        var exam = await unitOfWork.GetRepository<Exam, int>().GetByIdAsync(examId , cancellationToken);
        var classEntity = await unitOfWork.GetRepository<ClassRoom, int>().GetByIdAsync(classId, cancellationToken);
        if (exam == null || classEntity == null)
            return false;
        
        
        if (exam.ClassRooms == null)
        {
            exam.ClassRooms = new List<ClassRoom>();
        }
        exam.ClassRooms.Add(classEntity);
        unitOfWork.GetRepository<Exam, int>().Update(exam);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;

    }


}
