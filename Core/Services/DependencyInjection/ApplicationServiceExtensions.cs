namespace Services.DependencyInjection;
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection Services)
    {
        Services.AddScoped<IClassRoomService, ClassRoomService>();
        Services.AddScoped<IAttendanceService, AttendanceService>();
        Services.AddScoped<IDepartmentService, DepartmentService>();
        Services.AddScoped<IEmployeeService, EmployeeService>();
        Services.AddScoped<IExamResultService, ExamResultService>();
        Services.AddScoped<IExamService, ExamService>();
        Services.AddScoped<IPaymentService, PaymentService>();
        Services.AddScoped<IScheduleService, ScheduleService>();
        Services.AddScoped<IStudentService, StudentService>();
        Services.AddScoped<ISubjectService, SubjectService>();
        Services.AddScoped<ITeacherService, TeacherService>();
        Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        Services.AddScoped<IUserService, UserService>();
        Services.AddScoped<IAuthService, AuthService>();
        return Services;
    }
}
