

using Shared.DTOs.ClassRoom;

namespace Services.ServicesImplement;
public class ClassRoomService(IUnitOfWork unitOfWork , IMapper mapper) : IClassRoomService
{
    #region CRUD Operations
    public async Task<ClassRoomResponseDto> CreateClassRoomAsync(CreateAndUpdateClassRoomDto classRoomDto, CancellationToken cancellationToken = default)
    {
        var classRoom = mapper.Map<ClassRoom>(classRoomDto);
        await unitOfWork.GetRepository<ClassRoom, int>().AddAsync(classRoom);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ClassRoomResponseDto>(classRoom);
    }

    public async Task<bool> DeleteClassRoomAsync(int id, CancellationToken cancellationToken = default)
    {
        var classRoom = await unitOfWork.GetRepository<ClassRoom, int>().GetByIdAsync(id , cancellationToken);
        if (classRoom == null)
            return false;
        unitOfWork.GetRepository<ClassRoom, int>().Delete(classRoom);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<ClassRoomResponseDto>> GetAllClassRoomAsync(CancellationToken cancellationToken = default)
    {
        var classRooms = await unitOfWork.GetRepository<ClassRoom, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<ClassRoomResponseDto>>(classRooms);
    }

    public async Task<ClassRoomResponseDto> GetClassRoomByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var classRoom = await unitOfWork.GetRepository<ClassRoom, int>().GetByIdAsync(id, cancellationToken);
        return classRoom is null ? throw new ClassRoomNotFoundException(id) :  mapper.Map<ClassRoomResponseDto>(classRoom);
    }

    public async Task<ClassRoomResponseDto> UpdateClassRoomAsync(int id, CreateAndUpdateClassRoomDto classRoomDto , CancellationToken cancellationToken = default)
    {
        var classRoom = await unitOfWork.GetRepository<ClassRoom, int>().GetByIdAsync(id, cancellationToken);
        if (classRoom == null)
            return null;
        mapper.Map(classRoomDto, classRoom);
        unitOfWork.GetRepository<ClassRoom, int>().Update(classRoom);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<ClassRoomResponseDto>(classRoom);
    }
    #endregion
    //////////////////////////////////////////////////////////////////////////////////
    ///use cases
    public async Task<bool> AssignStudentsAsync(int classId, IEnumerable<int> studentIds ,CancellationToken cancellationToken = default)
    {
        var classRoom = await unitOfWork.GetRepository<ClassRoom, int>().GetByIdAsync(classId , cancellationToken);
        if (classRoom == null)
            return false;
        var studentRepository = unitOfWork.GetRepository<Student, int>();
        var students = new List<Student>();
        foreach (var studentId in studentIds)
        {
            var student = await studentRepository.GetByIdAsync(studentId, cancellationToken);
            if (student != null)
            {
                students.Add(student);
            }
        }
        classRoom.Students = students;
        unitOfWork.GetRepository<ClassRoom, int>().Update(classRoom);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;

    }
}
