# Student Management

Ứng dụng quản lý sinh viên đơn giản bằng C# WinForms và PostgreSQL. Mã nguồn được chia thành DTO, DAO, BUS và GUI để người mới dễ theo dõi.

## Chức năng

- Thêm, xem danh sách, sửa và xóa sinh viên.
- Tìm sinh viên theo mã chính xác.
- Kiểm tra mã sinh viên trước khi thêm hoặc sửa; PostgreSQL cũng đặt mã làm khóa chính để bảo vệ tính duy nhất.
- Quản lý các thông tin: mã sinh viên, họ, tên và giới tính.

## Công nghệ

- C# WinForms, .NET 10.
- PostgreSQL.
- Npgsql 11 để kết nối PostgreSQL.

## Hướng dẫn chạy sau khi tải mã nguồn

Xem hướng dẫn từng bước trong [HUONG_DAN_CHAY.md](HUONG_DAN_CHAY.md), từ cài đặt công cụ, clone/pull mã nguồn, tạo database đến chạy ứng dụng.

## Chuẩn bị database

1. Cài PostgreSQL và mở pgAdmin.
2. Tạo database tên `student_management`.
3. Chọn database vừa tạo, mở **Query Tool**, rồi chạy nội dung trong `Database/schema.sql`.
4. Mở `DAO/DatabaseConfig.cs` và thay `your_password` bằng mật khẩu PostgreSQL của bạn.

Ví dụ chuỗi kết nối:

```text
Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=mat_khau_cua_ban
```

Nếu muốn tránh ghi mật khẩu trong mã nguồn, hãy đặt biến môi trường `STUDENT_MANAGEMENT_DB` bằng chuỗi kết nối ở trên. Khi biến này được đặt, ứng dụng sẽ dùng nó thay cho chuỗi mặc định.

## Chạy ứng dụng

1. Mở `StudentManagement.csproj` bằng Visual Studio 2026 phiên bản 18.0 trở lên có cài workload **.NET desktop development**, hoặc mở terminal tại thư mục dự án và cài .NET 10 SDK.
2. Lần đầu chạy, máy cần Internet để tải thư viện Npgsql từ NuGet.
3. Chạy lệnh:

```powershell
dotnet run
```

## Cấu trúc mã nguồn

```text
StudentManagement.csproj
Program.cs
DTO/StudentDto.cs       Dữ liệu sinh viên dùng chung giữa các lớp
DAO/StudentDao.cs       Các câu lệnh đọc và ghi PostgreSQL
DAO/DatabaseConfig.cs   Chuỗi kết nối database
BUS/StudentBus.cs       Kiểm tra dữ liệu và quy tắc nghiệp vụ
GUI/MainForm.cs         Giao diện WinForms và xử lý thao tác người dùng
Database/schema.sql     Câu lệnh tạo bảng students
```

## Luồng xử lý

Khi người dùng thao tác trên giao diện, GUI gọi BUS. BUS kiểm tra dữ liệu rồi gọi DAO. DAO gửi câu lệnh SQL có tham số đến PostgreSQL và trả kết quả về GUI thông qua `StudentDto`.
