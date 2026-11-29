using Npgsql;
using StudentManagement.DTO;

namespace StudentManagement.DAO;

/// <summary>
/// DAO (Data Access Object) chịu trách nhiệm làm việc trực tiếp với PostgreSQL.
/// </summary>
public sealed class StudentDao
{
    public List<StudentDto> GetAll()
    {
        const string sql = """
            SELECT student_code, last_name, first_name, gender
            FROM students
            ORDER BY student_code;
            """;

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var students = new List<StudentDto>();

        while (reader.Read())
        {
            students.Add(ReadStudent(reader));
        }

        return students;
    }

    public StudentDto? GetByCode(string studentCode)
    {
        const string sql = """
            SELECT student_code, last_name, first_name, gender
            FROM students
            WHERE student_code = @studentCode;
            """;

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("studentCode", studentCode);
        using var reader = command.ExecuteReader();

        return reader.Read() ? ReadStudent(reader) : null;
    }

    public bool Exists(string studentCode, string? excludedStudentCode = null)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM students
                WHERE student_code = @studentCode
                  AND (@excludedStudentCode IS NULL OR student_code <> @excludedStudentCode)
            );
            """;

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("studentCode", studentCode);
        command.Parameters.AddWithValue("excludedStudentCode", (object?)excludedStudentCode ?? DBNull.Value);

        return (bool)command.ExecuteScalar()!;
    }

    public void Insert(StudentDto student)
    {
        const string sql = """
            INSERT INTO students (student_code, last_name, first_name, gender)
            VALUES (@studentCode, @lastName, @firstName, @gender);
            """;

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.ExecuteNonQuery();
    }

    public void Update(string originalStudentCode, StudentDto student)
    {
        const string sql = """
            UPDATE students
            SET student_code = @studentCode,
                last_name = @lastName,
                first_name = @firstName,
                gender = @gender
            WHERE student_code = @originalStudentCode;
            """;

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.Parameters.AddWithValue("originalStudentCode", originalStudentCode);
        command.ExecuteNonQuery();
    }

    public void Delete(string studentCode)
    {
        const string sql = "DELETE FROM students WHERE student_code = @studentCode;";

        using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        connection.Open();

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("studentCode", studentCode);
        command.ExecuteNonQuery();
    }

    private static StudentDto ReadStudent(NpgsqlDataReader reader)
    {
        return new StudentDto
        {
            StudentCode = reader.GetString(0),
            LastName = reader.GetString(1),
            FirstName = reader.GetString(2),
            Gender = reader.GetString(3)
        };
    }

    private static void AddStudentParameters(NpgsqlCommand command, StudentDto student)
    {
        command.Parameters.AddWithValue("studentCode", student.StudentCode);
        command.Parameters.AddWithValue("lastName", student.LastName);
        command.Parameters.AddWithValue("firstName", student.FirstName);
        command.Parameters.AddWithValue("gender", student.Gender);
    }
}
