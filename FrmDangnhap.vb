Imports System.Data.SqlClient

Public Class FrmDangnhap



    ' Chuỗi kết nối đến cơ sở dữ liệu
    Dim connectionString As String = "Data Source=DESKTOP-CJBQK92\SQLEXPRESS;Initial Catalog=QLSV;Integrated Security=True;TrustServerCertificate=True"

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        ' Lấy tên tài khoản và mật khẩu từ các textbox
        Dim taiKhoan As String = txtTaiKhoan.Text
        Dim matKhau As String = txtMatKhau.Text

        ' Kiểm tra xem tài khoản và mật khẩu có rỗng không
        If String.IsNullOrWhiteSpace(taiKhoan) OrElse String.IsNullOrWhiteSpace(matKhau) Then
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.")
            Return
        End If

        ' Tạo kết nối và truy vấn SQL
        Using connection As New SqlConnection(connectionString)
            ' Sửa tên bảng từ Users thành TaiKhoan
            Dim query As String = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @username AND MatKhau = @password"
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", taiKhoan)
                command.Parameters.AddWithValue("@password", matKhau)

                Try
                    connection.Open()
                    Dim result As Integer = CInt(command.ExecuteScalar())

                    If result > 0 Then
                        ' Đăng nhập thành công, ẩn form hiện tại và mở form mới
                        MessageBox.Show("Đăng nhập thành công!")
                        Me.Hide()
                        Dim HeThongFrm As New FrmQLSV()
                        HeThongFrm.Show()
                    Else
                        ' Đăng nhập thất bại
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng.")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

End Class

