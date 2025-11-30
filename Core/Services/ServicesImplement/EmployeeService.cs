using Domain.Models.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Shared.DTOs.Employee;
using Shared.DTOs.User;


namespace Services.ServicesImplement;
public class EmployeeService(IUnitOfWork unitOfWork, UserManager<User> userManager, IMapper mapper) : IEmployeeService
{
    #region CRUD Operations
    public async Task<EmployeeResponseDto> CreateEmployeeAsync(EmployeeRequestDto employeeRequestDto, CancellationToken cancellationToken = default)
    {
        var Emp = mapper.Map<Employee>(employeeRequestDto);
        var user = new User { UserName = Emp.Email, Email = Emp.Email, FirstName = Emp.FirstName, LastName = Emp.LastName , Role = employeeRequestDto.Role };
        var us = mapper.Map<UserRequestDto>(user);
        await userManager.CreateAsync(user, employeeRequestDto.password);
        Emp.UserId = user.Id;
        await unitOfWork.GetRepository<Employee, int>().AddAsync(Emp);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<EmployeeResponseDto>(Emp);
    }

    public async Task<bool> DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.GetRepository<Employee, int>().GetByIdAsync(id, cancellationToken);
        if (employee == null)
            return false;
        unitOfWork.GetRepository<Employee, int>().Delete(employee);
        var user = await userManager.FindByIdAsync(employee.UserId.ToString());
        if (user != null)
            await userManager.DeleteAsync(user);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<EmployeeResponseDto>> GetAllEmployeesAsync(CancellationToken cancellationToken = default)
    {
        var employees = await unitOfWork.GetRepository<Employee, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<EmployeeResponseDto>>(employees);
    }

    public async Task<EmployeeResponseDto> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employees = await unitOfWork.GetRepository<Employee, int>().GetByIdAsync(id , cancellationToken);
        return employees is null ? throw new EmployeeNotFoundException(id) : mapper.Map<EmployeeResponseDto>(employees);
    }

    public async Task<EmployeeResponseDto> UpdateEmployeeAsync(int id, EmployeeRequestDto employeeRequestDto, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.GetRepository<Employee, int>().GetByIdAsync(id , cancellationToken);
        if (employee == null)
            return null!;
        mapper.Map(employeeRequestDto, employee);
        unitOfWork.GetRepository<Employee, int>().Update(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<EmployeeResponseDto>(employee);
    }
    #endregion

}
