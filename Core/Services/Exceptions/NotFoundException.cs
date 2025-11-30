namespace Services.Exceptions;
// Not Found Exception Base Class
public abstract class NotFoundException(string Message) : Exception(Message);
public abstract class UnathrizationException(string Message) : Exception(Message);

public sealed class AttendanceNotFoundException(int Id)
    : NotFoundException($"Attendance with studentId {Id} was Not Found");

public sealed class ClassRoomNotFoundException(int Id)
    : NotFoundException($"ClassRoom with Id {Id} was Not Found");
public sealed class DepartmentNotFoundException(int Id)
    : NotFoundException($"Department with Id {Id} was Not Found");
public sealed class EmployeeNotFoundException(int Id)
    : NotFoundException($"Employee with Id {Id} was Not Found");
public sealed class ExamResultNotFoundException(int Id)
    : NotFoundException($"ExamResult with StudentId {Id} was Not Found");
public sealed class ExamNotFoundException(int Id)
    : NotFoundException($"Exam with Id {Id} was Not Found");
public sealed class PaymentNotFoundException(int Id)
    : NotFoundException($"Payment with StudentId {Id} was Not Found");
public sealed class ScheduleNotFoundException(int Id)
    : NotFoundException($"Schedule with ClassRoomId or TeacherId {Id} was Not Found");
public sealed class StudentNotFoundException(int Id)
    : NotFoundException($"Student with Id {Id} was Not Found");
public sealed class SubjectNotFoundException(int Id)
    : NotFoundException($"Subject with Id {Id} was Not Found");
public sealed class TeacherNotFoundException(int Id)
    : NotFoundException($"Teacher with Id {Id} was Not Found");
public sealed class UserNotFoundException(int Id)
    : NotFoundException($"User with Id {Id} was Not Found");
public sealed class UserByEmailNotFoundException(string Email)
    : NotFoundException($"User with Email {Email} was Not Found");

// Unauthorized Exception
public sealed class UnauthorizedException()
    : UnathrizationException($"Invalid Email and Password");