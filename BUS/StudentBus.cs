using StudentManagement.DAO;
using StudentManagement.DTO;

namespace StudentManagement.BUS;

/// <summary>
/// BUS (Business Logic) kiểm tra dữ liệu và điều phối thao tác giữa GUI với DAO.
/// </summary>
public sealed class StudentBus
{
    private static readonly HashSet<string> AllowedGenders = new(StringComparer.Ordinal)
    {
        "Male",
        "Female",
        "Other"
    };

    private readonly StudentDao studentDao;

    public StudentBus(StudentDao studentDao)
    {
        this.studentDao = studentDao;
    }

    public List<StudentDto> GetAllStudents()
    {
        return studentDao.GetAll();
    }

    public StudentDto? SearchStudentByCode(string studentCode)
    {
        var cleanCode = studentCode.Trim();
        if (cleanCode.Length == 0)
        {
            throw new ArgumentException("Vui lòng nhập mã sinh viên cần tìm.");
        }

        return studentDao.GetByCode(cleanCode);
    }

    public bool IsStudentCodeUnique(string studentCode, string? excludedStudentCode = null)
    {
        var cleanCode = studentCode.Trim();
        if (cleanCode.Length == 0)
        {
            return false;
        }

        return !studentDao.Exists(cleanCode, excludedStudentCode);
    }

    public void AddStudent(StudentDto student)
    {
        ValidateStudent(student);

        if (!IsStudentCodeUnique(student.StudentCode))
        {
            throw new InvalidOperationException("Mã sinh viên đã tồn tại. Vui lòng chọn mã khác.");
        }

        studentDao.Insert(CleanStudent(student));
    }

    public void UpdateStudent(string originalStudentCode, StudentDto student)
    {
        ValidateStudent(student);

        if (!IsStudentCodeUnique(student.StudentCode, originalStudentCode))
        {
            throw new InvalidOperationException("Mã sinh viên đã được một sinh viên khác sử dụng.");
        }

        studentDao.Update(originalStudentCode, CleanStudent(student));
    }

    public void DeleteStudent(string studentCode)
    {
        if (string.IsNullOrWhiteSpace(studentCode))
        {
            throw new ArgumentException("Vui lòng chọn sinh viên cần xóa.");
        }

        studentDao.Delete(studentCode.Trim());
    }

    private static void ValidateStudent(StudentDto student)
    {
        if (string.IsNullOrWhiteSpace(student.StudentCode))
        {
            throw new ArgumentException("Mã sinh viên không được để trống.");
        }

        if (student.StudentCode.Trim().Length > 20)
        {
            throw new ArgumentException("Mã sinh viên không được dài quá 20 ký tự.");
        }

        if (string.IsNullOrWhiteSpace(student.LastName))
        {
            throw new ArgumentException("Họ không được để trống.");
        }

        if (string.IsNullOrWhiteSpace(student.FirstName))
        {
            throw new ArgumentException("Tên không được để trống.");
        }

        if (!AllowedGenders.Contains(student.Gender))
        {
            throw new ArgumentException("Vui lòng chọn giới tính hợp lệ.");
        }
    }

    private static StudentDto CleanStudent(StudentDto student)
    {
        return new StudentDto
        {
            StudentCode = student.StudentCode.Trim(),
            LastName = student.LastName.Trim(),
            FirstName = student.FirstName.Trim(),
            Gender = student.Gender
        };
    }
}
