using StudentManagement.BUS;
using StudentManagement.DAO;
using StudentManagement.DTO;

namespace StudentManagement.GUI;

/// <summary>
/// Form chính: hiển thị danh sách và nhận thao tác thêm, sửa, xóa, tìm kiếm.
/// </summary>
public sealed class MainForm : Form
{
    private readonly StudentBus studentBus = new(new StudentDao());
    private readonly TextBox studentCodeTextBox = new();
    private readonly TextBox lastNameTextBox = new();
    private readonly TextBox firstNameTextBox = new();
    private readonly ComboBox genderComboBox = new();
    private readonly TextBox searchTextBox = new();
    private readonly DataGridView studentGrid = new();
    private string? selectedOriginalStudentCode;

    public MainForm()
    {
        Text = "Quản lý sinh viên";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(850, 560);
        Size = new Size(1000, 680);
        Font = new Font("Segoe UI", 10);
        BackColor = Color.FromArgb(245, 247, 250);

        BuildLayout();
        Load += (_, _) => LoadStudents();
    }

    private void BuildLayout()
    {
        var rootPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(20),
            BackColor = BackColor
        };
        rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 155));
        rootPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        rootPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var titleLabel = new Label
        {
            Text = "QUẢN LÝ SINH VIÊN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(29, 78, 121),
            TextAlign = ContentAlignment.MiddleLeft
        };
        rootPanel.Controls.Add(titleLabel, 0, 0);
        rootPanel.Controls.Add(BuildInputPanel(), 0, 1);
        rootPanel.Controls.Add(BuildActionPanel(), 0, 2);
        rootPanel.Controls.Add(BuildStudentGrid(), 0, 3);
        Controls.Add(rootPanel);
    }

    private Control BuildInputPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2,
            Padding = new Padding(12),
            BackColor = Color.White,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
        };

        for (var column = 0; column < 4; column++)
        {
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        }

        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        ConfigureTextBox(studentCodeTextBox);
        ConfigureTextBox(lastNameTextBox);
        ConfigureTextBox(firstNameTextBox);
        genderComboBox.Dock = DockStyle.Fill;
        genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        genderComboBox.Items.AddRange(new object[]
        {
            new GenderOption("Nam", "Male"),
            new GenderOption("Nữ", "Female"),
            new GenderOption("Khác", "Other")
        });
        genderComboBox.DisplayMember = nameof(GenderOption.DisplayName);
        genderComboBox.ValueMember = nameof(GenderOption.Value);

        panel.Controls.Add(CreateInputCell("Mã sinh viên", studentCodeTextBox), 0, 0);
        panel.Controls.Add(CreateInputCell("Họ", lastNameTextBox), 1, 0);
        panel.Controls.Add(CreateInputCell("Tên", firstNameTextBox), 2, 0);
        panel.Controls.Add(CreateInputCell("Giới tính", genderComboBox), 3, 0);
        var noteLabel = CreateCodeNote(panel);
        panel.SetColumnSpan(noteLabel, 4);

        return panel;
    }

    private static void ConfigureTextBox(TextBox textBox)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.Margin = new Padding(0, 5, 0, 0);
    }

    private static Control CreateInputCell(string labelText, Control input)
    {
        var cell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(8, 2, 8, 4)
        };
        cell.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cell.Controls.Add(new Label
        {
            Text = labelText,
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(65, 75, 85),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        cell.Controls.Add(input, 0, 1);
        return cell;
    }

    private static Label CreateCodeNote(TableLayoutPanel panel)
    {
        var noteLabel = new Label
        {
            Text = "Mã sinh viên tối đa 20 ký tự. Chọn một dòng trong bảng để sửa hoặc xóa.",
            Dock = DockStyle.Fill,
            Padding = new Padding(8, 4, 0, 0),
            ForeColor = Color.FromArgb(100, 110, 120),
            Font = new Font("Segoe UI", 9)
        };
        panel.Controls.Add(noteLabel, 0, 1);
        return noteLabel;
    }

    private Control BuildActionPanel()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0)
        };

        panel.Controls.Add(CreateButton("Thêm", Color.FromArgb(35, 132, 85), AddStudent));
        panel.Controls.Add(CreateButton("Cập nhật", Color.FromArgb(44, 108, 170), UpdateStudent));
        panel.Controls.Add(CreateButton("Xóa", Color.FromArgb(190, 65, 65), DeleteStudent));
        panel.Controls.Add(CreateButton("Làm mới", Color.FromArgb(100, 110, 120), ClearForm));

        searchTextBox.Width = 190;
        searchTextBox.Margin = new Padding(18, 5, 5, 0);
        searchTextBox.PlaceholderText = "Nhập mã sinh viên";
        var searchButton = CreateButton("Tìm theo mã", Color.FromArgb(90, 94, 170), SearchStudent);
        searchButton.Margin = new Padding(5, 2, 0, 0);
        panel.Controls.Add(searchTextBox);
        panel.Controls.Add(searchButton);

        return panel;
    }

    private static Button CreateButton(string text, Color color, Action onClick)
    {
        var button = new Button
        {
            Text = text,
            Width = 105,
            Height = 36,
            Margin = new Padding(0, 2, 8, 0),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => onClick();
        return button;
    }

    private Control BuildStudentGrid()
    {
        studentGrid.Dock = DockStyle.Fill;
        studentGrid.AllowUserToAddRows = false;
        studentGrid.AllowUserToDeleteRows = false;
        studentGrid.AutoGenerateColumns = false;
        studentGrid.BackgroundColor = Color.White;
        studentGrid.BorderStyle = BorderStyle.None;
        studentGrid.MultiSelect = false;
        studentGrid.ReadOnly = true;
        studentGrid.RowHeadersVisible = false;
        studentGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        studentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        studentGrid.EnableHeadersVisualStyles = false;
        studentGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 78, 121);
        studentGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        studentGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        studentGrid.RowTemplate.Height = 34;
        studentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentDto.StudentCode),
            HeaderText = "Mã sinh viên"
        });
        studentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentDto.LastName),
            HeaderText = "Họ"
        });
        studentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentDto.FirstName),
            HeaderText = "Tên"
        });
        studentGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = nameof(StudentDto.Gender),
            HeaderText = "Giới tính",
            FillWeight = 70
        });
        studentGrid.CellFormatting += (_, eventArgs) =>
        {
            if (studentGrid.Columns[eventArgs.ColumnIndex].DataPropertyName != nameof(StudentDto.Gender))
            {
                return;
            }

            eventArgs.Value = eventArgs.Value?.ToString() switch
            {
                "Male" => "Nam",
                "Female" => "Nữ",
                "Other" => "Khác",
                _ => eventArgs.Value
            };
            eventArgs.FormattingApplied = true;
        };
        studentGrid.SelectionChanged += (_, _) => ShowSelectedStudent();
        return studentGrid;
    }

    private void LoadStudents()
    {
        try
        {
            studentGrid.DataSource = studentBus.GetAllStudents();
            selectedOriginalStudentCode = null;
        }
        catch (Exception exception)
        {
            ShowDatabaseError(exception);
        }
    }

    private void AddStudent()
    {
        try
        {
            studentBus.AddStudent(ReadStudentFromForm());
            LoadStudents();
            ClearForm();
            ShowMessage("Đã thêm sinh viên.");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private void UpdateStudent()
    {
        if (selectedOriginalStudentCode is null)
        {
            ShowMessage("Vui lòng chọn một sinh viên trong bảng trước khi cập nhật.");
            return;
        }

        try
        {
            studentBus.UpdateStudent(selectedOriginalStudentCode, ReadStudentFromForm());
            LoadStudents();
            ClearForm();
            ShowMessage("Đã cập nhật sinh viên.");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private void DeleteStudent()
    {
        if (selectedOriginalStudentCode is null)
        {
            ShowMessage("Vui lòng chọn một sinh viên trong bảng trước khi xóa.");
            return;
        }

        var answer = MessageBox.Show(
            $"Bạn có chắc muốn xóa sinh viên {selectedOriginalStudentCode}?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            studentBus.DeleteStudent(selectedOriginalStudentCode);
            LoadStudents();
            ClearForm();
            ShowMessage("Đã xóa sinh viên.");
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private void SearchStudent()
    {
        try
        {
            var student = studentBus.SearchStudentByCode(searchTextBox.Text);
            studentGrid.DataSource = student is null ? new List<StudentDto>() : new List<StudentDto> { student };
            if (student is null)
            {
                selectedOriginalStudentCode = null;
                ShowMessage("Không tìm thấy sinh viên có mã này.");
            }
        }
        catch (Exception exception)
        {
            ShowError(exception);
        }
    }

    private StudentDto ReadStudentFromForm()
    {
        return new StudentDto
        {
            StudentCode = studentCodeTextBox.Text,
            LastName = lastNameTextBox.Text,
            FirstName = firstNameTextBox.Text,
            Gender = (genderComboBox.SelectedItem as GenderOption)?.Value ?? string.Empty
        };
    }

    private void ShowSelectedStudent()
    {
        if (studentGrid.CurrentRow?.DataBoundItem is not StudentDto student)
        {
            return;
        }

        selectedOriginalStudentCode = student.StudentCode;
        studentCodeTextBox.Text = student.StudentCode;
        lastNameTextBox.Text = student.LastName;
        firstNameTextBox.Text = student.FirstName;

        for (var index = 0; index < genderComboBox.Items.Count; index++)
        {
            if (genderComboBox.Items[index] is GenderOption option && option.Value == student.Gender)
            {
                genderComboBox.SelectedIndex = index;
                break;
            }
        }
    }

    private void ClearForm()
    {
        studentCodeTextBox.Clear();
        lastNameTextBox.Clear();
        firstNameTextBox.Clear();
        genderComboBox.SelectedIndex = -1;
        selectedOriginalStudentCode = null;
        studentGrid.ClearSelection();
    }

    private void ShowError(Exception exception)
    {
        MessageBox.Show(this, exception.Message, "Có lỗi xảy ra", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ShowDatabaseError(Exception exception)
    {
        MessageBox.Show(
            this,
            "Không thể tải dữ liệu. Hãy kiểm tra PostgreSQL đang chạy, database đã được tạo và chuỗi kết nối đúng.\n\n" + exception.Message,
            "Không kết nối được database",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private void ShowMessage(string message)
    {
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private sealed record GenderOption(string DisplayName, string Value)
    {
        public override string ToString() => DisplayName;
    }
}
