
using Domain.Models.IdentityModule;
using Domain.Models.SchoolEntity;
using Microsoft.AspNetCore.Identity;
using Shared.DTOs.Teacher;
using Shared.DTOs.User;


namespace Services.ServicesImplement;
public class TeacherService(IUnitOfWork unitOfWork , UserManager<User> userService , IMapper mapper) : ITeacherService
{
    #region CRUD Operations
    public async Task<TeacherResponseDto> CreateTeacherAsync(CreateTeacherDto teacherDto , CancellationToken cancellationToken = default)
    {
        var teacher = mapper.Map<Teacher>(teacherDto);
        var user = new User { UserName = teacher.Email, Email = teacher.Email, FirstName = teacher.FirstName, LastName = teacher.LastName , Role = teacherDto.Role};
        var us = mapper.Map<UserRequestDto>(user);
        await userService.CreateAsync(user, teacherDto.password);

        teacher.UserId = user.Id;

        await unitOfWork.GetRepository<Teacher, int>().AddAsync(teacher);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<TeacherResponseDto>(teacher);
    }

    public async Task<bool> DeleteTeacherAsync(int id , CancellationToken cancellationToken = default)
    {
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetByIdAsync(id ,cancellationToken);
        if (teacher == null)
            return false;
        unitOfWork.GetRepository<Teacher, int>().Delete(teacher);
        var user = await userService.FindByIdAsync(teacher.UserId.ToString());
        if (user != null)
            await userService.DeleteAsync(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<TeacherResponseDto>> GetAllTeacherAsync(CancellationToken cancellationToken = default)
    {
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<TeacherResponseDto>>(teacher);
    }

    public async Task<TeacherResponseDto> GetTeacherByIdAsync(int id , CancellationToken cancellationToken = default)
    {
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetByIdAsync(id , cancellationToken);
        return teacher is null ? throw new TeacherNotFoundException(id) :  mapper.Map<TeacherResponseDto>(teacher);
    }

    public async Task<TeacherResponseDto> UpdateTeacherAsync(int id, UpdateTeacherDto teacherDto, CancellationToken cancellationToken = default)
    {
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetByIdAsync(id , cancellationToken);
        if (teacher == null)
            return null;
        mapper.Map(teacherDto, teacher);
        unitOfWork.GetRepository<Teacher, int>().Update(teacher);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<TeacherResponseDto>(teacher);
    }
    #endregion
    ////////////////////////////////////
    ///use cases
    public async Task<bool> AssignToDepartmentAsync(int teacherId, int departmentId, CancellationToken cancellationToken = default)
    {
        var teacher = await unitOfWork.GetRepository<Teacher, int>().GetByIdAsync(teacherId, cancellationToken);
        if (teacher == null)
            return false;
        teacher.DepartmentId = departmentId;
        unitOfWork.GetRepository<Teacher, int>().Update(teacher);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
    
}
