using Shared.DTOs.Teacher;

namespace ServicesAbstraction.Contracts;

//role Admin, Receptionist
public interface ITeacherService
{
    //GetAll Teachers
    Task<IEnumerable<TeacherResponseDto>> GetAllTeacherAsync(CancellationToken cancellationToken = default);
    //Get Teacher By Id
    Task<TeacherResponseDto> GetTeacherByIdAsync(int id ,  CancellationToken cancellationToken = default);
    //Create Teacher
    Task<TeacherResponseDto> CreateTeacherAsync(CreateTeacherDto teacherDto ,  CancellationToken cancellationToken = default);
    //Update Teacher
    Task<TeacherResponseDto> UpdateTeacherAsync(int id, UpdateTeacherDto teacherDto ,  CancellationToken cancellationToken = default);
    //Delete Teacher
    Task<bool> DeleteTeacherAsync(int id ,  CancellationToken cancellationToken = default);
    Task<bool> AssignToDepartmentAsync(int teacherId, int departmentId ,  CancellationToken cancellationToken = default);
}
