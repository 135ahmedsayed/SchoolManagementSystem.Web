using AutoMapper;
using Domain.Models.IdentityModule;
using Domain.Models.SchoolEntity;
using Shared.DTOs.Attendance;
using Shared.DTOs.ClassRoom;
using Shared.DTOs.Department;
using Shared.DTOs.Employee;
using Shared.DTOs.Exam;
using Shared.DTOs.ExamResult;
using Shared.DTOs.Payment;
using Shared.DTOs.Schedule;
using Shared.DTOs.Student;
using Shared.DTOs.Subject;
using Shared.DTOs.Teacher;
using Shared.DTOs.User;

namespace Services.MappingProfile;
public class SchoolProfile : Profile
{
    public SchoolProfile()
    {
        //User Mappings
        CreateMap<User, UserResponseDto>();
        CreateMap<UserRequestDto, User>().ReverseMap();
        //Student Mappings
        CreateMap<Student, StudentResponseDto>()
            .ForMember(d => d.FullName, option => option.MapFrom(s => $"{s.FirstName} {s.LastName}"));
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>();

        //Teacher Mappings
        CreateMap<Teacher, TeacherResponseDto>()
            .ForMember(d => d.FullName , op => op.MapFrom(s => $"{s.FirstName} {s.LastName}"));
        CreateMap<CreateTeacherDto, Teacher>();
        CreateMap<UpdateTeacherDto, Teacher>();

        //Subject Mappings
        CreateMap<Subject, SubjectResponseDto>();
        CreateMap<CreateAndUpdateSubjectDto, Subject>();

        //ClassRoom Mappings
        CreateMap<ClassRoom, ClassRoomResponseDto>();
        CreateMap<CreateAndUpdateClassRoomDto, ClassRoom>()
            .ForMember(d => d.GradeId , op => op.MapFrom(s => s.GradeId));

        //Schedule Mappings
        CreateMap<Schedule, ScheduleResponseDto>()
            .ForMember(d => d.Day, opt => opt.MapFrom(s => s.Day.ToString()))
            .ForMember(d => d.StartTime, opt => opt.MapFrom(s => s.StartTime.ToString(@"hh\:mm")))
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => s.EndTime.ToString(@"hh\:mm")));
        CreateMap<CreateScheduleDto, Schedule>()
            .ForMember(d => d.Day, opt => opt.MapFrom(s => Enum.Parse<DayOfWeek>(s.Day, true)))
            .ForMember(d => d.StartTime, opt => opt.MapFrom(s => TimeSpan.Parse(s.StartTime)))
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => TimeSpan.Parse(s.EndTime)));

        CreateMap<UpdateScheduleDto, Schedule>()
            .ForMember(d => d.StartTime, opt => opt.MapFrom(s => TimeSpan.Parse(s.StartTime)))
            .ForMember(d => d.EndTime, opt => opt.MapFrom(s => TimeSpan.Parse(s.EndTime)));

        //Exam Mappings
        CreateMap<Exam, ExamResponseDto>();
        CreateMap<CreateExamDto, Exam>();
        CreateMap<UpdateExamDto, Exam>();

        //Attendance Mappings
        CreateMap<Attendance, AttendanceResponseDto>()
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.Date.ToString()))
            .ForMember(d => d.StudentName, opt => opt.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}"));
        CreateMap<AttendanceRequestDto, Attendance>();

        //Payment Mappings
        CreateMap<Payment, PaymentResponseDto>()
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.PaymentDate.ToString()));
        CreateMap<PaymentRequestDto, Payment>();

        //Department Mappings
        CreateMap<Department, DepartmentResponseDto>();
        CreateMap<DepartmentRequestDto, Department>();

        //Employee Mappings
        CreateMap<Employee, EmployeeResponseDto>()
            .ForMember(d => d.Name, option => option.MapFrom(s => $"{s.FirstName} {s.LastName}"))
            .ForMember(d => d.Role, option => option.MapFrom(s => s.Role));
        CreateMap<EmployeeRequestDto, Employee>()
            .ForMember(d => d.Role, opt => opt.MapFrom(s => s.Role))
            .ForMember(d => d.HireDate, opt => opt.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.UserId, opt => opt.Ignore())
            .ForMember(d => d.Id, opt => opt.Ignore());
        //ExamResult
        CreateMap<ExamResult, ExamResultResponseDto>()
            .ForMember(d => d.StudentName, o => o.MapFrom(s => $"{s.Student.FirstName} {s.Student.LastName}"))
            .ForMember(d => d.ExamName, o => o.MapFrom(s => s.Exam.ExamName));
        CreateMap<ExamResultRequestDto, ExamResult>();
    }
}
