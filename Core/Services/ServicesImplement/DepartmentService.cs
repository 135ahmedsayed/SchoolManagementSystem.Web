


using Shared.DTOs.Department;

namespace Services.ServicesImplement;

internal class DepartmentService(IUnitOfWork unitOfWork , IMapper mapper) : IDepartmentService
{
    #region CRUD Operations
    public async Task<DepartmentResponseDto> CreateDepartmentAsync(DepartmentRequestDto departmentRequestDto, CancellationToken cancellationToken = default)
    {
        var department = mapper.Map<Department>(departmentRequestDto);
        await unitOfWork.GetRepository<Department, int>().AddAsync(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<DepartmentResponseDto>(department);
    }

    public async Task<bool> DeleteDepartmentAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id , cancellationToken);
        if (department == null)
            return false;
        unitOfWork.GetRepository<Department, int>().Delete(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IEnumerable<DepartmentResponseDto>> GetAllDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        var departments = await unitOfWork.GetRepository<Department, int>().GetAllAsync(cancellationToken);
        return mapper.Map<IEnumerable<DepartmentResponseDto>>(departments);
    }

    public async Task<DepartmentResponseDto> GetDepartmentByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id, cancellationToken);
        return department is null ? throw new DepartmentNotFoundException(id) : mapper.Map<DepartmentResponseDto>(department);
    }

    public async Task<DepartmentResponseDto> UpdateDepartmentAsync(int id, DepartmentRequestDto departmentRequestDto, CancellationToken cancellationToken = default)
    {
        var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id, cancellationToken);
        if (department == null)
            return null!;
        mapper.Map(departmentRequestDto, department);
        unitOfWork.GetRepository<Department, int>().Update(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<DepartmentResponseDto>(department);
    }
    #endregion
}
