Imports System.Data.SqlClient
Imports System.Data

Public Class FrmQLSV
    ' Chuỗi kết nối đến cơ sở dữ liệu
    Dim connectionString As String = "Data Source=DESKTOP-CJBQK92\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;TrustServerCertificate=True"

    Private Sub HeThongFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tải dữ liệu khi Form được load
        LoadData()
        LoadLopData()
        LoadMaLopToCbb()
        LoadKhoaData()
        LoadMonHocData()
        LoadDiemData()
    End Sub

    ' Hàm để tải dữ liệu sinh viên vào SinhVienDgv
    Private Sub LoadData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT * FROM dbo.SinhVien1"
                Using adapter As New SqlDataAdapter(sqlQuery, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    SinhVienDgv.DataSource = dataTable
                    SinhVienDgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm để tải dữ liệu lớp vào Lopdgv
    Private Sub LoadLopData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT * FROM dbo.Lop"
                Using adapter As New SqlDataAdapter(sqlQuery, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    Lopdgv.DataSource = dataTable
                    Lopdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu lớp: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm để tải dữ liệu khoa vào Khoadgv
    Private Sub LoadKhoaData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT * FROM dbo.Khoa"
                Using adapter As New SqlDataAdapter(sqlQuery, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    Khoadgv.DataSource = dataTable
                    Khoadgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu khoa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm để tải dữ liệu môn học vào MonHocdgv
    Private Sub LoadMonHocData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT * FROM dbo.MonHoc"
                Using adapter As New SqlDataAdapter(sqlQuery, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    MonHocdgv.DataSource = dataTable
                    MonHocdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu môn học: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm để tải dữ liệu điểm vào Diemdgv
    Private Sub LoadDiemData()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT * FROM dbo.Diem"
                Using adapter As New SqlDataAdapter(sqlQuery, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    Diemdgv.DataSource = dataTable
                    Diemdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu điểm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm để tải dữ liệu cột MaLop vào ComboBox cbb1
    Private Sub LoadMaLopToCbb()
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlQuery As String = "SELECT MaLop FROM dbo.Lop"
                Using cmd As New SqlCommand(sqlQuery, connection)
                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        cbb1.Items.Clear()
                        While reader.Read()
                            cbb1.Items.Add(reader("MaLop").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra khi tải dữ liệu vào ComboBox: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Hàm làm mới các TextBox của bảng SinhVien
    Private Sub ClearSinhVienTextBoxes()
        txtMaSV.Clear()
        txtHoTen.Clear()
        txtNgaySinh.Clear()
        txtGioiTinh.Clear()
        txtDiaChi.Clear()
        txtTenLop.Clear()
        txtSDT.Clear()
        txtMaSV.Focus()
    End Sub

    ' Hàm làm mới các TextBox của bảng Lop
    Private Sub ClearLopTextBoxes()
        txtMalop.Clear()
        txtTenlopp.Clear()
        txtMakhoa.Clear()
        txtMalop.Focus()
    End Sub

    ' Hàm làm mới các TextBox của bảng Khoa
    Private Sub ClearKhoaTextBoxes()
        txtmk.Clear()
        txttk.Clear()
        txtdc.Clear()
        txtsdtt.Clear()
        txttimkiemkhoa.Clear()
        txtmk.Focus()
    End Sub

    ' Hàm làm mới các TextBox của bảng MonHoc
    Private Sub ClearMonHocTextBoxes()
        txtmm.Clear()
        txttm.Clear()
        txtstc.Clear()
        txttkk.Clear()
        txtmm.Focus()
    End Sub

    ' Hàm làm mới các TextBox của bảng Diem
    Private Sub ClearDiemTextBoxes()
        txtmmsv.Clear()
        txtmmm.Clear()
        txtdthi.Clear()
        txthocki.Clear()
        txtnamhoc.Clear()
        txttimmkiem.Clear()
        txtmmsv.Focus()
    End Sub

    ' ====================================================================
    ' ═══════════════════════ XỬ LÝ BẢNG LỚP ════════════════════════════
    ' ====================================================================

    ' Sự kiện khi chọn hàng trong DataGridView Lopdgv
    Private Sub Lopdgv_SelectionChanged(sender As Object, e As EventArgs) Handles Lopdgv.SelectionChanged
        If Lopdgv.CurrentRow IsNot Nothing AndAlso Not Lopdgv.CurrentRow.IsNewRow Then
            Try
                Dim selectedRow As DataGridViewRow = Lopdgv.CurrentRow
                txtMalop.Text = selectedRow.Cells("MaLop").Value.ToString()
                txtTenlopp.Text = selectedRow.Cells("TenLop").Value.ToString()
                txtMakhoa.Text = selectedRow.Cells("MaKhoa").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi hiển thị dữ liệu lớp: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Thêm cho bảng Lop
    Private Sub btnthemm_Click(sender As Object, e As EventArgs) Handles btnthemm.Click
        If String.IsNullOrEmpty(txtMalop.Text) Then
            MessageBox.Show("Mã lớp không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlInsert As String = "INSERT INTO dbo.Lop (MaLop, TenLop, MaKhoa) VALUES (@MaLop, @TenLop, @MaKhoa)"
                Using cmd As New SqlCommand(sqlInsert, connection)
                    cmd.Parameters.AddWithValue("@MaLop", txtMalop.Text)
                    cmd.Parameters.AddWithValue("@TenLop", txtTenlopp.Text)
                    cmd.Parameters.AddWithValue("@MaKhoa", txtMakhoa.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Thêm lớp thành công!")
                    LoadLopData()
                    LoadMaLopToCbb()
                    ClearLopTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Sửa cho bảng Lop
    Private Sub btnsuaa_Click(sender As Object, e As EventArgs) Handles btnsuaa.Click
        If String.IsNullOrEmpty(txtMalop.Text) Then
            MessageBox.Show("Vui lòng chọn một lớp để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlUpdate As String = "UPDATE dbo.Lop SET TenLop = @TenLop, MaKhoa = @MaKhoa WHERE MaLop = @MaLop"
                Using cmd As New SqlCommand(sqlUpdate, connection)
                    cmd.Parameters.AddWithValue("@MaLop", txtMalop.Text)
                    cmd.Parameters.AddWithValue("@TenLop", txtTenlopp.Text)
                    cmd.Parameters.AddWithValue("@MaKhoa", txtMakhoa.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Cập nhật lớp thành công!")
                    LoadLopData()
                    LoadMaLopToCbb()
                    ClearLopTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Xóa cho bảng Lop
    Private Sub btnxoaa_Click(sender As Object, e As EventArgs) Handles btnxoaa.Click
        If String.IsNullOrEmpty(txtMalop.Text) Then
            MessageBox.Show("Vui lòng chọn một lớp để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn xóa lớp này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim sqlDelete As String = "DELETE FROM dbo.Lop WHERE MaLop = @MaLop"
                    Using cmd As New SqlCommand(sqlDelete, connection)
                        cmd.Parameters.AddWithValue("@MaLop", txtMalop.Text)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Xóa lớp thành công!")
                        LoadLopData()
                        LoadMaLopToCbb()
                        ClearLopTextBoxes()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Làm mới toàn bộ txt và Lopdgv
    Private Sub btnlammoii_Click(sender As Object, e As EventArgs) Handles btnlammoii.Click
        ClearLopTextBoxes()
        LoadLopData()
    End Sub

    ' Xử lý nút Tìm kiếm cho bảng Lop
    Private Sub btntimkiemm_Click(sender As Object, e As EventArgs) Handles btntimkiemm.Click
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim searchTerm As String = cbb1.Text.Trim()
                Dim sqlSearch As String = "SELECT * FROM dbo.Lop WHERE MaLop LIKE @SearchTerm"
                Using adapter As New SqlDataAdapter(sqlSearch, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    If dataTable.Rows.Count > 0 Then
                        Lopdgv.DataSource = dataTable
                    Else
                        MessageBox.Show("Không tìm thấy dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Lopdgv.DataSource = Nothing
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================================================================
    ' ═══════════════════════ XỬ LÝ BẢNG SINH VIÊN ═══════════════════════
    ' ====================================================================

    ' Sự kiện khi chọn hàng trong DataGridView SinhVienDgv
    Private Sub SinhVienDgv_SelectionChanged(sender As Object, e As EventArgs) Handles SinhVienDgv.SelectionChanged
        If SinhVienDgv.CurrentRow IsNot Nothing AndAlso Not SinhVienDgv.CurrentRow.IsNewRow Then
            Try
                Dim selectedRow As DataGridViewRow = SinhVienDgv.CurrentRow
                txtMaSV.Text = selectedRow.Cells("MaSV").Value.ToString()
                txtHoTen.Text = selectedRow.Cells("HoTen").Value.ToString()
                txtNgaySinh.Text = selectedRow.Cells("NgaySinh").Value.ToString()
                txtGioiTinh.Text = selectedRow.Cells("GioiTinh").Value.ToString()
                txtDiaChi.Text = selectedRow.Cells("DiaChi").Value.ToString()
                txtTenLop.Text = selectedRow.Cells("TenLop").Value.ToString()
                txtSDT.Text = selectedRow.Cells("SDT").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi hiển thị dữ liệu sinh viên: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If String.IsNullOrEmpty(txtMaSV.Text) Then
            MessageBox.Show("Mã sinh viên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlInsert As String = "INSERT INTO dbo.SinhVien1 (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, TenLop, SDT) VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @TenLop, @SDT)"
                Using cmd As New SqlCommand(sqlInsert, connection)
                    cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
                    cmd.Parameters.AddWithValue("@NgaySinh", txtNgaySinh.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", txtGioiTinh.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
                    cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text)
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Thêm sinh viên thành công!")
                    LoadData()
                    ClearSinhVienTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If String.IsNullOrEmpty(txtMaSV.Text) Then
            MessageBox.Show("Vui lòng chọn một sinh viên để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlUpdate As String = "UPDATE dbo.SinhVien1 SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, TenLop = @TenLop, SDT = @SDT WHERE MaSV = @MaSV"
                Using cmd As New SqlCommand(sqlUpdate, connection)
                    cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
                    cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
                    cmd.Parameters.AddWithValue("@NgaySinh", txtNgaySinh.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", txtGioiTinh.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
                    cmd.Parameters.AddWithValue("@TenLop", txtTenLop.Text)
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Cập nhật sinh viên thành công!")
                    LoadData()
                    ClearSinhVienTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If String.IsNullOrEmpty(txtMaSV.Text) Then
            MessageBox.Show("Vui lòng chọn một sinh viên để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim sqlDelete As String = "DELETE FROM dbo.SinhVien1 WHERE MaSV = @MaSV"
                    Using cmd As New SqlCommand(sqlDelete, connection)
                        cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Xóa sinh viên thành công!")
                        LoadData()
                        ClearSinhVienTextBoxes()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Làm mới cho bảng SinhVien
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        ClearSinhVienTextBoxes()
        LoadData()
    End Sub

    ' ====================================================================
    ' ═══════════════════════ XỬ LÝ BẢNG KHOA ════════════════════════════
    ' ====================================================================

    ' Sự kiện khi chọn hàng trong DataGridView Khoadgv
    Private Sub Khoadgv_SelectionChanged(sender As Object, e As EventArgs) Handles Khoadgv.SelectionChanged
        If Khoadgv.CurrentRow IsNot Nothing AndAlso Not Khoadgv.CurrentRow.IsNewRow Then
            Try
                Dim selectedRow As DataGridViewRow = Khoadgv.CurrentRow
                txtmk.Text = selectedRow.Cells("MaKhoa").Value.ToString()
                txttk.Text = selectedRow.Cells("TenKhoa").Value.ToString()
                txtdc.Text = selectedRow.Cells("DiaChi").Value.ToString()
                txtsdtt.Text = selectedRow.Cells("DienThoai").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi hiển thị dữ liệu khoa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Thêm (btnt) cho bảng Khoa
    Private Sub btnt_Click(sender As Object, e As EventArgs) Handles btnt.Click
        If String.IsNullOrEmpty(txtmk.Text) Then
            MessageBox.Show("Mã khoa không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlInsert As String = "INSERT INTO dbo.Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai) VALUES (@MaKhoa, @TenKhoa, @DiaChi, @DienThoai)"
                Using cmd As New SqlCommand(sqlInsert, connection)
                    cmd.Parameters.AddWithValue("@MaKhoa", txtmk.Text)
                    cmd.Parameters.AddWithValue("@TenKhoa", txttk.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", txtdc.Text)
                    cmd.Parameters.AddWithValue("@DienThoai", txtsdtt.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Thêm khoa thành công!")
                    LoadKhoaData()
                    ClearKhoaTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Sửa (btns) cho bảng Khoa
    Private Sub btns_Click(sender As Object, e As EventArgs) Handles btns.Click
        If String.IsNullOrEmpty(txtmk.Text) Then
            MessageBox.Show("Vui lòng chọn một khoa để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlUpdate As String = "UPDATE dbo.Khoa SET TenKhoa = @TenKhoa, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaKhoa = @MaKhoa"
                Using cmd As New SqlCommand(sqlUpdate, connection)
                    cmd.Parameters.AddWithValue("@MaKhoa", txtmk.Text)
                    cmd.Parameters.AddWithValue("@TenKhoa", txttk.Text)
                    cmd.Parameters.AddWithValue("@DiaChi", txtdc.Text)
                    cmd.Parameters.AddWithValue("@DienThoai", txtsdtt.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Cập nhật khoa thành công!")
                    LoadKhoaData()
                    ClearKhoaTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Xóa (btnx) cho bảng Khoa
    Private Sub btnx_Click(sender As Object, e As EventArgs) Handles btnx.Click
        If String.IsNullOrEmpty(txtmk.Text) Then
            MessageBox.Show("Vui lòng chọn một khoa để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn xóa khoa này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim sqlDelete As String = "DELETE FROM dbo.Khoa WHERE MaKhoa = @MaKhoa"
                    Using cmd As New SqlCommand(sqlDelete, connection)
                        cmd.Parameters.AddWithValue("@MaKhoa", txtmk.Text)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Xóa khoa thành công!")
                        LoadKhoaData()
                        ClearKhoaTextBoxes()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Làm mới (btnlm) cho bảng Khoa
    Private Sub btnlm_Click(sender As Object, e As EventArgs) Handles btnlm.Click
        ClearKhoaTextBoxes()
        LoadKhoaData()
    End Sub

    ' Xử lý nút Tìm kiếm (btntimkiemkhoa) cho bảng Khoa
    Private Sub btntimkiemkhoa_Click(sender As Object, e As EventArgs) Handles btntimkiemkhoa.Click
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim searchTerm As String = txttimkiemkhoa.Text.Trim()
                Dim sqlSearch As String = "SELECT * FROM dbo.Khoa WHERE MaKhoa LIKE @SearchTerm OR TenKhoa LIKE @SearchTerm"
                Using adapter As New SqlDataAdapter(sqlSearch, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    If dataTable.Rows.Count > 0 Then
                        Khoadgv.DataSource = dataTable
                    Else
                        MessageBox.Show("Không tìm thấy dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Khoadgv.DataSource = Nothing
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================================================================
    ' ═══════════════════════ XỬ LÝ BẢNG MÔN HỌC ═════════════════════════
    ' ====================================================================

    ' Sự kiện khi chọn hàng trong DataGridView MonHocdgv
    Private Sub MonHocdgv_SelectionChanged(sender As Object, e As EventArgs) Handles MonHocdgv.SelectionChanged
        If MonHocdgv.CurrentRow IsNot Nothing AndAlso Not MonHocdgv.CurrentRow.IsNewRow Then
            Try
                Dim selectedRow As DataGridViewRow = MonHocdgv.CurrentRow
                txtmm.Text = selectedRow.Cells("MaMon").Value.ToString()
                txttm.Text = selectedRow.Cells("TenMon").Value.ToString()
                txtstc.Text = selectedRow.Cells("SoTinChi").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi hiển thị dữ liệu môn học: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Thêm cho bảng MonHoc
    Private Sub btnth_Click(sender As Object, e As EventArgs) Handles btnth.Click
        If String.IsNullOrEmpty(txtmm.Text) Then
            MessageBox.Show("Mã môn học không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()

                Dim sqlInsert As String = "INSERT INTO dbo.MonHoc (MaMon, TenMon, SoTinChi) VALUES (@MaMon, @TenMon, @SoTinChi)"
                Using cmd As New SqlCommand(sqlInsert, connection)
                    cmd.Parameters.AddWithValue("@MaMon", txtmm.Text)
                    cmd.Parameters.AddWithValue("@TenMon", txttm.Text)
                    cmd.Parameters.AddWithValue("@SoTinChi", txtstc.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Thêm môn học thành công!")
                    LoadMonHocData()
                    ClearMonHocTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Sửa cho bảng MonHoc
    Private Sub btnss_Click(sender As Object, e As EventArgs) Handles btnss.Click
        If String.IsNullOrEmpty(txtmm.Text) Then
            MessageBox.Show("Vui lòng chọn một môn học để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlUpdate As String = "UPDATE dbo.MonHoc SET TenMon = @TenMon, SoTinChi = @SoTinChi WHERE MaMon = @MaMon"
                Using cmd As New SqlCommand(sqlUpdate, connection)
                    cmd.Parameters.AddWithValue("@MaMon", txtmm.Text)
                    cmd.Parameters.AddWithValue("@TenMon", txttm.Text)
                    cmd.Parameters.AddWithValue("@SoTinChi", txtstc.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Cập nhật môn học thành công!")
                    LoadMonHocData()
                    ClearMonHocTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Xóa cho bảng MonHoc
    Private Sub btnxx_Click(sender As Object, e As EventArgs)
        If String.IsNullOrEmpty(txtmm.Text) Then
            MessageBox.Show("Vui lòng chọn một môn học để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn xóa môn học này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim sqlDelete As String = "DELETE FROM dbo.MonHoc WHERE MaMon = @MaMon"
                    Using cmd As New SqlCommand(sqlDelete, connection)
                        cmd.Parameters.AddWithValue("@MaMon", txtmm.Text)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Xóa môn học thành công!")
                        LoadMonHocData()
                        ClearMonHocTextBoxes()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Làm mới cho bảng MonHoc
    Private Sub btnlmm_Click(sender As Object, e As EventArgs) Handles btnlmm.Click
        ClearMonHocTextBoxes()
        LoadMonHocData()
    End Sub

    ' Xử lý nút Tìm kiếm cho bảng MonHoc
    Private Sub btntktk_Click(sender As Object, e As EventArgs) Handles btntktk.Click
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim searchTerm As String = txttkk.Text.Trim()
                Dim sqlSearch As String = "SELECT * FROM dbo.MonHoc WHERE MaMon LIKE @SearchTerm OR TenMon LIKE @SearchTerm"
                Using adapter As New SqlDataAdapter(sqlSearch, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    If dataTable.Rows.Count > 0 Then
                        MonHocdgv.DataSource = dataTable
                    Else
                        MessageBox.Show("Không tìm thấy dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        MonHocdgv.DataSource = Nothing
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================================================================
    ' ═══════════════════════ XỬ LÝ BẢNG ĐIỂM ═══════════════════════════
    ' ====================================================================

    ' Sự kiện khi chọn hàng trong DataGridView Diemdgv
    Private Sub Diemdgv_SelectionChanged(sender As Object, e As EventArgs) Handles Diemdgv.SelectionChanged
        If Diemdgv.CurrentRow IsNot Nothing AndAlso Not Diemdgv.CurrentRow.IsNewRow Then
            Try
                Dim selectedRow As DataGridViewRow = Diemdgv.CurrentRow
                txtmmsv.Text = selectedRow.Cells("MaSV").Value.ToString()
                txtmmm.Text = selectedRow.Cells("MaMon").Value.ToString()
                txtdthi.Text = selectedRow.Cells("DiemThi").Value.ToString()
                txthocki.Text = selectedRow.Cells("HocKy").Value.ToString()
                txtnamhoc.Text = selectedRow.Cells("NamHoc").Value.ToString()
            Catch ex As Exception
                MessageBox.Show("Lỗi khi hiển thị dữ liệu điểm: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Thêm cho bảng Diem
    Private Sub btnthm_Click(sender As Object, e As EventArgs) Handles btnthm.Click
        If String.IsNullOrEmpty(txtmmsv.Text) OrElse String.IsNullOrEmpty(txtmmm.Text) Then
            MessageBox.Show("Mã sinh viên và Mã môn học không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlInsert As String = "INSERT INTO dbo.Diem (MaSV, MaMon, DiemThi, HocKy, NamHoc) VALUES (@MaSV, @MaMon, @DiemThi, @HocKy, @NamHoc)"
                Using cmd As New SqlCommand(sqlInsert, connection)
                    cmd.Parameters.AddWithValue("@MaSV", txtmmsv.Text)
                    cmd.Parameters.AddWithValue("@MaMon", txtmmm.Text)
                    ' Sửa lỗi chuyển đổi kiểu dữ liệu từ "7,5" thành "7.5"
                    cmd.Parameters.AddWithValue("@DiemThi", txtdthi.Text.Replace(",", "."))
                    cmd.Parameters.AddWithValue("@HocKy", txthocki.Text)
                    cmd.Parameters.AddWithValue("@NamHoc", txtnamhoc.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Thêm điểm thành công!")
                    LoadDiemData()
                    ClearDiemTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi thêm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Sửa cho bảng Diem
    Private Sub btnsuaaa_Click(sender As Object, e As EventArgs) Handles btnsuaaa.Click
        If String.IsNullOrEmpty(txtmmsv.Text) OrElse String.IsNullOrEmpty(txtmmm.Text) Then
            MessageBox.Show("Vui lòng chọn một điểm để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim sqlUpdate As String = "UPDATE dbo.Diem SET DiemThi = @DiemThi, HocKy = @HocKy, NamHoc = @NamHoc WHERE MaSV = @MaSV AND MaMon = @MaMon"
                Using cmd As New SqlCommand(sqlUpdate, connection)
                    cmd.Parameters.AddWithValue("@MaSV", txtmmsv.Text)
                    cmd.Parameters.AddWithValue("@MaMon", txtmmm.Text)
                    ' Sửa lỗi chuyển đổi kiểu dữ liệu từ "7,5" thành "7.5"
                    cmd.Parameters.AddWithValue("@DiemThi", txtdthi.Text.Replace(",", "."))
                    cmd.Parameters.AddWithValue("@HocKy", txthocki.Text)
                    cmd.Parameters.AddWithValue("@NamHoc", txtnamhoc.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Cập nhật điểm thành công!")
                    LoadDiemData()
                    ClearDiemTextBoxes()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi sửa", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Xử lý nút Xóa cho bảng Diem
    Private Sub btnxxoa_Click(sender As Object, e As EventArgs) Handles btnxxoa.Click
        If String.IsNullOrEmpty(txtmmsv.Text) OrElse String.IsNullOrEmpty(txtmmm.Text) Then
            MessageBox.Show("Vui lòng chọn một điểm để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If MessageBox.Show("Bạn có chắc chắn muốn xóa điểm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using connection As New SqlConnection(connectionString)
                    connection.Open()
                    Dim sqlDelete As String = "DELETE FROM dbo.Diem WHERE MaSV = @MaSV AND MaMon = @MaMon"
                    Using cmd As New SqlCommand(sqlDelete, connection)
                        cmd.Parameters.AddWithValue("@MaSV", txtmmsv.Text)
                        cmd.Parameters.AddWithValue("@MaMon", txtmmm.Text)
                        cmd.ExecuteNonQuery()
                        MessageBox.Show("Xóa điểm thành công!")
                        LoadDiemData()
                        ClearDiemTextBoxes()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' Xử lý nút Làm mới cho bảng Diem
    Private Sub btnlmmoii_Click(sender As Object, e As EventArgs) Handles btnlmmoii.Click
        ClearDiemTextBoxes()
        LoadDiemData()
    End Sub

    ' Xử lý nút Tìm kiếm cho bảng Diem
    Private Sub btntiimkiem_Click(sender As Object, e As EventArgs) Handles btntiimkiem.Click
        Try
            Using connection As New SqlConnection(connectionString)
                connection.Open()
                Dim searchTerm As String = txttimmkiem.Text.Trim()
                Dim sqlSearch As String = "SELECT * FROM dbo.Diem WHERE MaSV LIKE @SearchTerm OR MaMon LIKE @SearchTerm"
                Using adapter As New SqlDataAdapter(sqlSearch, connection)
                    adapter.SelectCommand.Parameters.AddWithValue("@SearchTerm", "%" & searchTerm & "%")
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    If dataTable.Rows.Count > 0 Then
                        Diemdgv.DataSource = dataTable
                    Else
                        MessageBox.Show("Không tìm thấy dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Diemdgv.DataSource = Nothing
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message, "Lỗi khi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class