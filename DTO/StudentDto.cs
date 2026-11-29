namespace StudentManagement.DTO;

/// <summary>
/// DTO là đối tượng đơn giản dùng để chuyển thông tin sinh viên giữa các lớp.
/// </summary>
public sealed class StudentDto
{
    public string StudentCode { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
}
