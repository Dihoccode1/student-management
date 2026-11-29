namespace StudentManagement.DAO;

/// <summary>
/// Chứa chuỗi kết nối PostgreSQL của ứng dụng.
/// Có thể đặt biến môi trường STUDENT_MANAGEMENT_DB để ghi đè chuỗi mặc định.
/// </summary>
public static class DatabaseConfig
{
    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("STUDENT_MANAGEMENT_DB")
        ?? "Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=your_password";
}
