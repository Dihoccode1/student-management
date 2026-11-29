-- Chạy nội dung này trong database student_management bằng pgAdmin hoặc psql.
CREATE TABLE IF NOT EXISTS students
(
    student_code VARCHAR(20) PRIMARY KEY,
    last_name VARCHAR(100) NOT NULL,
    first_name VARCHAR(100) NOT NULL,
    gender VARCHAR(10) NOT NULL CHECK (gender IN ('Male', 'Female', 'Other'))
);
