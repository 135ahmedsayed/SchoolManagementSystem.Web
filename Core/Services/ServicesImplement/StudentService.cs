using Domain.Models.IdentityModule;
using Domain.Models.SchoolEntity;
using Microsoft.AspNetCore.Identity;
using Services.Specifications;
using ServicesAbstraction.Contracts;
using Shared.DTOs.Auth;
using Shared.DTOs.Student;
using Shared.DTOs.User;

namespace Services.ServicesImplement;
public class StudentService(IUnitOfWork unitOfWork , IMapper mapper ,  UserManager<User> userManager) : IStudentService
{

    
    #region CRUD Operations
    public async Task<IEnumerable<StudentResponseDto>> GetAllStudentAsync(CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.GetRepository<Student, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<StudentResponseDto>>(student);
    }
    public async Task<StudentResponseDto> GetStudentByIdAsync(int id , CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.GetRepository<Student, int>().GetByIdAsync(id ,cancellationToken);
        return student is null ? throw new StudentNotFoundException(id) : mapper.Map<StudentResponseDto>(student);
    }

    public async Task<StudentResponseDto> RegisterStudentAsync(CreateStudentDto student , CancellationToken cancellationToken = default)
    {
        var studentEntity = mapper.Map<Student>(student);
        var user = new User { UserName = studentEntity.Email, Email = studentEntity.Email, FirstName = studentEntity.FirstName, LastName = studentEntity.LastName , Role = UserRoles.Student};
        var us = mapper.Map<UserRequestDto>(user);
        await userManager.CreateAsync(user, student.password);
        studentEntity.UserId = user.Id;
        await unitOfWork.GetRepository<Student, int>().AddAsync(studentEntity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<StudentResponseDto>(studentEntity);
    }

    public async Task<StudentResponseDto> UpdateStudentAsync(int id, UpdateStudentDto studentDto , CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.GetRepository<Student, int>().GetByIdAsync(id , cancellationToken);
        if (student == null)
            return null;
        mapper.Map(studentDto, student);
        unitOfWork.GetRepository<Student, int>().Update(student);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<StudentResponseDto>(student);
    }
    public async Task<bool> DeleteStudentAsync(int id , CancellationToken cancellationToken = default)
    {
        var student = await unitOfWork.GetRepository<Student, int>().GetByIdAsync(id , cancellationToken);
        if (student == null)
            return false;
        unitOfWork.GetRepository<Student, int>().Delete(student);
        var user = await userManager.FindByIdAsync(student.UserId.ToString());
        if (user != null)
            await userManager.DeleteAsync(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    #endregion
    

}
