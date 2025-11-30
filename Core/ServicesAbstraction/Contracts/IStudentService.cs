using Shared.DTOs.Student;

namespace ServicesAbstraction.Contracts;
//role Admin, Receptionist
public interface IStudentService
{
    #region CRUD Operations
    //GetAll Students
    Task<IEnumerable<StudentResponseDto>> GetAllStudentAsync(CancellationToken cancellationToken = default);
    //Get Student By Id
    Task<StudentResponseDto> GetStudentByIdAsync(int id ,  CancellationToken cancellationToken = default);
    //Create Student
    Task<StudentResponseDto> RegisterStudentAsync(CreateStudentDto student ,  CancellationToken cancellationToken = default);
    //Update Student
    Task<StudentResponseDto> UpdateStudentAsync(int id, UpdateStudentDto studentDto ,  CancellationToken cancellationToken = default);
    //Delete Student
    Task<bool> DeleteStudentAsync(int id ,  CancellationToken cancellationToken = default);
    #endregion
}
