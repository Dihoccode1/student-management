# Hướng dẫn tải và chạy dự án

Tài liệu này hướng dẫn cách lấy mã nguồn từ GitHub, chuẩn bị PostgreSQL và chạy ứng dụng trên Windows.

## 1. Cài các công cụ cần thiết

Trên máy Windows, hãy cài:

1. **Git** để tải mã nguồn.
2. **.NET 10 SDK** để biên dịch và chạy ứng dụng. Có thể tải tại [trang tải .NET 10 của Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0).
3. **PostgreSQL** và pgAdmin để lưu dữ liệu sinh viên.

Nếu muốn mở dự án bằng Visual Studio, cần dùng **Visual Studio 2026 phiên bản 18.0 trở lên** và cài workload **.NET desktop development**. Phiên bản Visual Studio tối thiểu này hỗ trợ target .NET 10 theo tài liệu của Microsoft: [các phiên bản .NET và Visual Studio](https://learn.microsoft.com/en-us/dotnet/core/install/windows#net-versions-and-visual-studio).

## 2. Tải mã nguồn từ GitHub

Lần đầu tiên, mở PowerShell hoặc Windows Terminal tại thư mục muốn lưu dự án và chạy:

```powershell
git clone https://github.com/Dihoccode1/student-management.git
cd student-management
```

Nếu đã clone dự án trước đó, đi vào thư mục dự án và lấy phiên bản mới nhất:

```powershell
cd student-management
git pull origin main
```

## 3. Tạo database và bảng

Ứng dụng cần PostgreSQL đang chạy và một database tên `student_management`.

### Cách dùng pgAdmin

1. Mở pgAdmin và kết nối tới PostgreSQL trên máy.
2. Tạo database mới tên `student_management`.
3. Chọn database đó, mở **Tools > Query Tool**.
4. Mở file `Database/schema.sql`, sao chép toàn bộ nội dung vào Query Tool rồi bấm **Execute** (biểu tượng tia sét).

### Cách dùng dòng lệnh

Tạo database trước:

```powershell
createdb -U postgres student_management
```

Sau đó, chạy lệnh trong thư mục gốc của dự án để tạo bảng:

```powershell
psql -U postgres -d student_management -f Database/schema.sql
```

Nếu Windows không nhận lệnh `createdb` hoặc `psql`, hãy dùng Query Tool trong pgAdmin hoặc thêm thư mục `bin` của PostgreSQL vào `PATH`.

## 4. Cấu hình mật khẩu PostgreSQL

Ứng dụng mặc định kết nối tới PostgreSQL trên máy hiện tại bằng database `student_management` và user `postgres`.

Cách đơn giản nhất cho người mới là mở `DAO/DatabaseConfig.cs` và thay `your_password` bằng mật khẩu PostgreSQL của bạn:

```csharp
"Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=mat_khau_cua_ban";
```

Hoặc, để không ghi mật khẩu vào file mã nguồn, đặt biến môi trường trong PowerShell trước khi chạy ứng dụng:

```powershell
$env:STUDENT_MANAGEMENT_DB = "Host=localhost;Port=5432;Database=student_management;Username=postgres;Password=mat_khau_cua_ban"
```

Biến môi trường ở ví dụ trên chỉ có hiệu lực trong cửa sổ PowerShell hiện tại.

## 5. Chạy ứng dụng

Mở PowerShell tại thư mục chứa `StudentManagement.csproj`, sau đó chạy:

```powershell
dotnet --version
dotnet restore
dotnet run
```

Lệnh `dotnet --version` cần hiển thị phiên bản `10.x`. `dotnet restore` tải thư viện Npgsql từ NuGet; lần đầu chạy cần có kết nối Internet. Nếu dùng biến môi trường ở bước trước, hãy chạy các lệnh này trong đúng cửa sổ PowerShell đó.

Bạn cũng có thể mở `StudentManagement.csproj` bằng Visual Studio 2026, chờ Visual Studio khôi phục NuGet packages, rồi bấm **Start**.

## 6. Một số lỗi thường gặp

| Thông báo | Cách xử lý |
| --- | --- |
| `NETSDK1045` hoặc không tìm thấy target .NET 10 | Cài .NET 10 SDK, đóng rồi mở lại terminal và chạy `dotnet --version`. |
| `NU1301` khi chạy `dotnet restore` | Kiểm tra Internet hoặc quyền truy cập NuGet, sau đó chạy lại `dotnet restore`. |
| `Connection refused` | Kiểm tra dịch vụ PostgreSQL đang chạy và cổng kết nối thường là `5432`. |
| `28P01: password authentication failed` | Kiểm tra mật khẩu trong `DAO/DatabaseConfig.cs` hoặc biến `STUDENT_MANAGEMENT_DB`. |
| `3D000: database ... does not exist` | Tạo database đúng tên `student_management`. |
| `42P01: relation "students" does not exist` | Chạy lại nội dung trong `Database/schema.sql` trên database `student_management`. |

