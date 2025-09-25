-- Tạo cơ sở dữ liệu
CREATE DATABASE QuanLySinhVien;
USE QLSV;
-- Bảng Khoa
CREATE TABLE Khoa (
    MaKhoa NVARCHAR(10) PRIMARY KEY,
    TenKhoa NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200),
    DienThoai NVARCHAR(15)
);

-- Bảng Lớp
CREATE TABLE Lop (
    MaLop NVARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(50) NOT NULL,
    MaKhoa NVARCHAR(10),
    FOREIGN KEY (MaKhoa) REFERENCES Khoa(MaKhoa)
);

-- Bảng Sinh viên
CREATE TABLE SinhVien1 (
    MaSV VARCHAR(10) PRIMARY KEY,
    HoTen NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(200),
    TenLop NVARCHAR(50),
    SDT VARCHAR(15)
);
-- Bảng Môn học
CREATE TABLE MonHoc (
    MaMon NVARCHAR(10) PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    SoTinChi INT NOT NULL
);

-- Bảng Điểm
CREATE TABLE Diem (
    MaSV NVARCHAR(10),
    MaMon NVARCHAR(10),
    DiemThi FLOAT CHECK (DiemThi >= 0 AND DiemThi <= 10),
    HocKy INT,
    NamHoc SMALLINT,
    PRIMARY KEY (MaSV, MaMon, HocKy, NamHoc),
    FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV),
    FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon)
);

-- Dữ liệu mẫu vào bảng Khoa
INSERT INTO Khoa (MaKhoa, TenKhoa, DiaChi, DienThoai) VALUES
(N'K01', N'Công nghệ Thông tin', N'Tòa A, ĐH XYZ', N'0123456789'),
(N'K02', N'Kinh tế', N'Tòa B, ĐH XYZ', N'0987654321'),
(N'K03', N'Kỹ thuật Cơ khí', N'Tòa C, ĐH XYZ', N'0912345678'),
(N'K04', N'Ngoại ngữ', N'Tòa D, ĐH XYZ', N'0932145678');

-- Dữ liệu mẫu vào bảng Lớp
INSERT INTO Lop (MaLop, TenLop, MaKhoa) VALUES
(N'L01', N'CNTT K45A', N'K01'),
(N'L02', N'Kinh tế K46B', N'K02'),
(N'L03', N'Cơ khí K44C', N'K03'),
(N'L04', N'Anh văn K47A', N'K04'),
(N'L05', N'CNTT K45B', N'K01'),
(N'L06', N'Kinh tế K46A', N'K02');

-- Dữ liệu mẫu vào bảng Sinh viên
IINSERT INTO SinhVien1 (MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, TenLop, SDT) VALUES
('SV001', N'Nguyễn Văn A', '2004-03-15', N'Nam', N'Số 123, Đường A, Quận 1, TP.HCM', N'CNTT1', '0912345678'),
('SV002', N'Lê Thị B', '2003-07-22', N'Nữ', N'Số 456, Đường B, Quận 2, Hà Nội', N'CNTT1', '0987654321'),
('SV003', N'Trần Văn C', '2004-01-10', N'Nam', N'Số 789, Đường C, Quận 3, Đà Nẵng', N'CNTT2', '0901234567'),
('SV004', N'Phạm Thị D', '2002-11-30', N'Nữ', N'Số 101, Đường D, Quận 4, TP.HCM', N'CNTT2', '0978901234'),
('SV005', N'Hoàng Văn E', '2004-05-25', N'Nam', N'Số 202, Đường E, Quận 5, Hà Nội', N'CNTT1', '0965432109'),
('SV006', N'Đỗ Thị F', '2003-09-18', N'Nữ', N'Số 303, Đường F, Quận 6, TP.HCM', N'CNTT3', '0923456789'),
('SV007', N'Võ Văn G', '2004-02-05', N'Nam', N'Số 404, Đường G, Quận 7, Đà Nẵng', N'CNTT3', '0934567890'),
('SV008', N'Lý Thị H', '2002-08-14', N'Nữ', N'Số 505, Đường H, Quận 8, Hà Nội', N'CNTT2', '0945678901'),
('SV009', N'Đặng Văn I', '2004-06-01', N'Nam', N'Số 606, Đường I, Quận 9, TP.HCM', N'CNTT1', '0956789012'),
('SV010', N'Bùi Thị K', '2003-10-20', N'Nữ', N'Số 707, Đường K, Quận 10, Hà Nội', N'CNTT4', '0967890123'),
('SV011', N'Ngô Văn L', '2004-04-12', N'Nam', N'Số 808, Đường L, Quận 11, TP.HCM', N'CNTT4', '0978901234'),
('SV012', N'Phan Thị M', '2002-12-28', N'Nữ', N'Số 909, Đường M, Quận 12, Đà Nẵng', N'CNTT3', '0989012345'),
('SV013', N'Huỳnh Văn N', '2004-09-09', N'Nam', N'Số 111, Đường N, Quận Gò Vấp, TP.HCM', N'CNTT5', '0990123456'),
('SV014', N'Trương Thị O', '2003-03-29', N'Nữ', N'Số 222, Đường O, Quận Hai Bà Trưng, Hà Nội', N'CNTT5', '0911223344'),
('SV015', N'Mai Văn P', '2004-07-07', N'Nam', N'Số 333, Đường P, Quận Sơn Trà, Đà Nẵng', N'CNTT4', '0922334455'),
('SV016', N'Vũ Thị Q', '2002-01-19', N'Nữ', N'Số 444, Đường Q, Quận Phú Nhuận, TP.HCM', N'CNTT5', '0933445566'),
('SV017', N'Đinh Văn R', '2004-08-21', N'Nam', N'Số 555, Đường R, Quận Cầu Giấy, Hà Nội', N'CNTT6', '0944556677'),
('SV018', N'Lương Thị S', '2003-05-16', N'Nữ', N'Số 666, Đường S, Quận Thanh Khê, Đà Nẵng', N'CNTT6', '0955667788'),
('SV019', N'Thái Văn T', '2004-11-03', N'Nam', N'Số 777, Đường T, Quận Bình Thạnh, TP.HCM', N'CNTT6', '0966778899'),
('SV020', N'Ngô Thị U', '2002-06-24', N'Nữ', N'Số 888, Đường U, Quận Đống Đa, Hà Nội', N'CNTT5', '0977889900');

-- Dữ liệu mẫu vào bảng Môn học
INSERT INTO MonHoc (MaMon, TenMon, SoTinChi) VALUES
(N'MH01', N'Cơ sở dữ liệu', 3),
(N'MH02', N'Lập trình Python', 4),
(N'MH03', N'Kinh tế vi mô', 3),
(N'MH04', N'Tiếng Anh chuyên ngành', 2),
(N'MH05', N'Kỹ thuật cơ khí', 4),
(N'MH06', N'Trí tuệ nhân tạo', 3);

-- Dữ liệu mẫu vào bảng Điểm
INSERT INTO Diem (MaSV, MaMon, DiemThi, HocKy, NamHoc) VALUES
(N'SV001', N'MH01', 8.5, 1, 2023),
(N'SV001', N'MH02', 7.8, 1, 2023),
(N'SV002', N'MH03', 6.5, 1, 2023),
(N'SV002', N'MH04', 9.0, 1, 2023),
(N'SV003', N'MH05', 7.2, 2, 2023),
(N'SV004', N'MH04', 8.8, 2, 2023),
(N'SV005', N'MH01', 6.8, 1, 2024),
(N'SV005', N'MH06', 9.2, 1, 2024),
(N'SV006', N'MH03', 7.5, 2, 2024),
(N'SV007', N'MH02', 8.0, 1, 2024),
(N'SV008', N'MH04', 9.5, 2, 2024);


