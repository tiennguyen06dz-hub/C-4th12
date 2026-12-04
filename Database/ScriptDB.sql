-- =================================================================================
-- BÀI 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT)
-- File: Database/ScriptDB.sql
-- Hệ quản trị CSDL: Microsoft SQL Server
-- =================================================================================

USE master;
GO

IF DB_ID(N'BilliardsDB') IS NOT NULL
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO

CREATE DATABASE BilliardsDB;
GO

USE BilliardsDB;
GO

-- =================================================================================
-- 1.1. BẢNG BanBida (Danh sách bàn chơi)
-- =================================================================================
CREATE TABLE BanBida
(
    MaBan       INT IDENTITY(1,1) PRIMARY KEY,
    TenBan      NVARCHAR(50) NOT NULL,
    LoaiBan     NVARCHAR(30) NOT NULL,
    GiaTheoGio  DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio > 0),
    TrangThai   NVARCHAR(20) NOT NULL DEFAULT N'Trống'
                CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- =================================================================================
-- 1.2. BẢNG MenuDichVu (Đồ ăn, nước uống, phụ kiện)
-- =================================================================================
CREATE TABLE MenuDichVu
(
    MaDV        INT IDENTITY(1,1) PRIMARY KEY,
    TenDV       NVARCHAR(100) NOT NULL,
    LoaiDV      NVARCHAR(30) NOT NULL
                CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho      INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- =================================================================================
-- 1.3. BẢNG HoaDon (Hóa đơn tính tiền)
-- =================================================================================
CREATE TABLE HoaDon
(
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaBan       INT NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau   DATETIME NOT NULL DEFAULT GETDATE(),
    GioKetThuc  DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienGioChoi >= 0),
    TienDichVu  DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
    GiamGia     DECIMAL(18,2) NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
    TrangThai   BIT NOT NULL DEFAULT 0 -- 0: Chưa thanh toán (Đang mở), 1: Đã thanh toán
);
GO

-- =================================================================================
-- 1.4. BẢNG ChiTietHoaDon (Chi tiết dịch vụ gọi thêm)
-- =================================================================================
CREATE TABLE ChiTietHoaDon
(
    MaHD        INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    MaDV        INT NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong     INT NOT NULL CHECK (SoLuong > 0),
    DonGia      DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHD, MaDV)
);
GO

-- =================================================================================
-- 2. DỮ LIỆU MẪU (SEED DATA)
-- =================================================================================

-- 2.1. Danh sách 12 Bàn Bida (6 Pool, 4 Carom, 2 Snooker VIP)
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',       60000,  N'Trống'),
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',       60000,  N'Đang chơi'),
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',       60000,  N'Trống'),
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',       65000,  N'Trống'),
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',       65000,  N'Trống'),
(N'Bàn Lỗ 06',          N'Pool (Lỗ)',       60000,  N'Bảo trì'),
(N'Bàn Carom 01',       N'Carom (Phăng)',   80000,  N'Đang chơi'),
(N'Bàn Carom 02',       N'Carom (Phăng)',   80000,  N'Trống'),
(N'Bàn Carom 03',       N'Carom (Phăng)',   85000,  N'Trống'),
(N'Bàn Carom 04',       N'Carom (Phăng)',   85000,  N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker',         120000, N'Đang chơi'),
(N'Bàn Snooker VIP 02', N'Snooker',         120000, N'Trống');
GO

-- 2.2. Danh sách Menu Dịch Vụ (Đồ uống, Đồ ăn, Phụ kiện - có các mặt hàng sắp hết TonKho <= 10)
INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu',     N'Đồ uống',  15000, 5),   -- MaDV = 1 (Cảnh báo nguy hiểm <= 5)
(N'Bò húc (RedBull Thái)',       N'Đồ uống',  20000, 7),   -- MaDV = 2 (Cảnh báo sắp hết <= 10)
(N'Trà đào cam sả',              N'Đồ uống',  25000, 38),  -- MaDV = 3
(N'Cà phê sữa đá Sài Gòn',       N'Đồ uống',  22000, 42),  -- MaDV = 4
(N'Nước suối Aquafina',          N'Đồ uống',  10000, 65),  -- MaDV = 5
(N'Bia Tiger Crystal (Lon)',     N'Đồ uống',  25000, 9),   -- MaDV = 6 (Cảnh báo sắp hết <= 10)
(N'Mì xào bò trứng',             N'Đồ ăn',    45000, 4),   -- MaDV = 7 (Cảnh báo nguy hiểm <= 5)
(N'Cơm chiên hải sản',           N'Đồ ăn',    50000, 25),  -- MaDV = 8
(N'Khoai tây chiên phô mai',     N'Đồ ăn',    35000, 8),   -- MaDV = 9 (Cảnh báo sắp hết <= 10)
(N'Khô bò vắt chanh',            N'Đồ ăn',    40000, 20),  -- MaDV = 10
(N'Khăn lạnh cao cấp',           N'Đồ uống',   5000, 6),   -- MaDV = 11 (Cảnh báo sắp hết <= 10)
(N'Thuê gậy Carbon Pro',         N'Phụ kiện', 50000, 12),  -- MaDV = 12 (Phụ kiện: không trừ kho)
(N'Thuê găng tay Bida',          N'Phụ kiện', 15000, 20),  -- MaDV = 13 (Phụ kiện: không trừ kho)
(N'Phấn bida Master (Viên)',     N'Phụ kiện', 10000, 30);  -- MaDV = 14 (Phụ kiện: không trừ kho)
GO

-- 2.3. Dữ liệu Hóa Đơn Lịch Sử (Đã thanh toán - TrangThai = 1) trong 7 ngày gần nhất
--      Phục vụ trực quan cho phân hệ Báo cáo & Thống kê vận hành (frmStatistics)
DECLARE @BaseDate DATETIME = CAST(CAST(GETDATE() AS DATE) AS DATETIME);

-- Ngày -6
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 9,  DATEADD(DAY, -6, @BaseDate)), DATEADD(MINUTE, 630, DATEADD(DAY, -6, @BaseDate)),  90000,  65000,     0, 1),
(3,  DATEADD(HOUR, 14, DATEADD(DAY, -6, @BaseDate)), DATEADD(MINUTE, 960, DATEADD(DAY, -6, @BaseDate)), 120000, 110000,     0, 1),
(7,  DATEADD(HOUR, 19, DATEADD(DAY, -6, @BaseDate)), DATEADD(MINUTE, 1290,DATEADD(DAY, -6, @BaseDate)), 200000, 155000, 15000, 1),
(11, DATEADD(HOUR, 20, DATEADD(DAY, -6, @BaseDate)), DATEADD(MINUTE, 1380,DATEADD(DAY, -6, @BaseDate)), 360000, 215000, 25000, 1);

-- Ngày -5
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(2,  DATEADD(HOUR, 10, DATEADD(DAY, -5, @BaseDate)), DATEADD(MINUTE, 720, DATEADD(DAY, -5, @BaseDate)), 120000,  75000,     0, 1),
(8,  DATEADD(HOUR, 15, DATEADD(DAY, -5, @BaseDate)), DATEADD(MINUTE, 1050,DATEADD(DAY, -5, @BaseDate)), 200000, 135000,     0, 1),
(4,  DATEADD(HOUR, 18, DATEADD(DAY, -5, @BaseDate)), DATEADD(MINUTE, 1200,DATEADD(DAY, -5, @BaseDate)), 130000,  95000,     0, 1),
(12, DATEADD(HOUR, 20, DATEADD(DAY, -5, @BaseDate)), DATEADD(MINUTE, 1350,DATEADD(DAY, -5, @BaseDate)), 300000, 185000, 20000, 1);

-- Ngày -4
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 9,  DATEADD(DAY, -4, @BaseDate)), DATEADD(MINUTE, 660, DATEADD(DAY, -4, @BaseDate)), 120000,  80000,     0, 1),
(5,  DATEADD(HOUR, 13, DATEADD(DAY, -4, @BaseDate)), DATEADD(MINUTE, 900, DATEADD(DAY, -4, @BaseDate)), 130000, 105000,     0, 1),
(9,  DATEADD(HOUR, 19, DATEADD(DAY, -4, @BaseDate)), DATEADD(MINUTE, 1260,DATEADD(DAY, -4, @BaseDate)), 170000, 140000,     0, 1),
(7,  DATEADD(HOUR, 20, DATEADD(DAY, -4, @BaseDate)), DATEADD(MINUTE, 1365,DATEADD(DAY, -4, @BaseDate)), 220000, 165000, 15000, 1),
(11, DATEADD(HOUR, 21, DATEADD(DAY, -4, @BaseDate)), DATEADD(MINUTE, 1425,DATEADD(DAY, -4, @BaseDate)), 330000, 210000, 20000, 1);

-- Ngày -3
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(3,  DATEADD(HOUR, 10, DATEADD(DAY, -3, @BaseDate)), DATEADD(MINUTE, 705, DATEADD(DAY, -3, @BaseDate)), 105000,  70000,     0, 1),
(4,  DATEADD(HOUR, 14, DATEADD(DAY, -3, @BaseDate)), DATEADD(MINUTE, 990, DATEADD(DAY, -3, @BaseDate)), 162500, 125000,     0, 1),
(8,  DATEADD(HOUR, 17, DATEADD(DAY, -3, @BaseDate)), DATEADD(MINUTE, 1140,DATEADD(DAY, -3, @BaseDate)), 160000, 110000,     0, 1),
(10, DATEADD(HOUR, 19, DATEADD(DAY, -3, @BaseDate)), DATEADD(MINUTE, 1290,DATEADD(DAY, -3, @BaseDate)), 212500, 175000, 10000, 1),
(12, DATEADD(HOUR, 20, DATEADD(DAY, -3, @BaseDate)), DATEADD(MINUTE, 1380,DATEADD(DAY, -3, @BaseDate)), 360000, 240000, 30000, 1);

-- Ngày -2
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 8,  DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 600, DATEADD(DAY, -2, @BaseDate)), 120000,  85000,     0, 1),
(2,  DATEADD(HOUR, 13, DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 930, DATEADD(DAY, -2, @BaseDate)), 150000, 115000,     0, 1),
(5,  DATEADD(HOUR, 16, DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 1080,DATEADD(DAY, -2, @BaseDate)), 130000,  90000,     0, 1),
(7,  DATEADD(HOUR, 18, DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 1230,DATEADD(DAY, -2, @BaseDate)), 200000, 160000,     0, 1),
(9,  DATEADD(HOUR, 19, DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 1320,DATEADD(DAY, -2, @BaseDate)), 255000, 195000, 15000, 1),
(11, DATEADD(HOUR, 20, DATEADD(DAY, -2, @BaseDate)), DATEADD(MINUTE, 1410,DATEADD(DAY, -2, @BaseDate)), 420000, 265000, 35000, 1);

-- Ngày -1 (Hôm qua - cao điểm cuối tuần)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(HOUR, 9,  DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 690, DATEADD(DAY, -1, @BaseDate)), 150000,  95000,     0, 1),
(3,  DATEADD(HOUR, 11, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 810, DATEADD(DAY, -1, @BaseDate)), 150000, 120000,     0, 1),
(4,  DATEADD(HOUR, 14, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 990, DATEADD(DAY, -1, @BaseDate)), 162500, 135000,     0, 1),
(8,  DATEADD(HOUR, 16, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 1110,DATEADD(DAY, -1, @BaseDate)), 200000, 145000,     0, 1),
(2,  DATEADD(HOUR, 18, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 1230,DATEADD(DAY, -1, @BaseDate)), 150000, 130000,     0, 1),
(10, DATEADD(HOUR, 19, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 1320,DATEADD(DAY, -1, @BaseDate)), 255000, 210000, 20000, 1),
(12, DATEADD(HOUR, 20, DATEADD(DAY, -1, @BaseDate)), DATEADD(MINUTE, 1410,DATEADD(DAY, -1, @BaseDate)), 420000, 290000, 30000, 1);

-- Ngày hôm nay (một số hóa đơn đã đóng đầu ngày)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1,  DATEADD(MINUTE, -300, GETDATE()), DATEADD(MINUTE, -180, GETDATE()), 120000,  95000,     0, 1),
(8,  DATEADD(MINUTE, -260, GETDATE()), DATEADD(MINUTE, -110, GETDATE()), 200000, 140000, 10000, 1),
(12, DATEADD(MINUTE, -240, GETDATE()), DATEADD(MINUTE,  -90, GETDATE()), 300000, 195000, 15000, 1);

-- 2.4. Hóa Đơn ĐANG CHƠI (TrangThai = 0, GioKetThuc = NULL) khớp với 3 bàn 'Đang chơi' (MaBan: 2, 7, 11)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(2,  DATEADD(MINUTE, -48,  GETDATE()), NULL, 0, 105000, 0, 0), -- MaHD = 35 (Bàn Lỗ 02)
(7,  DATEADD(MINUTE, -86,  GETDATE()), NULL, 0, 155000, 0, 0), -- MaHD = 36 (Bàn Carom 01)
(11, DATEADD(MINUTE, -124, GETDATE()), NULL, 0, 245000, 0, 0); -- MaHD = 37 (Bàn Snooker VIP 01)
GO

-- 2.5. Chi tiết hóa đơn cho các hóa đơn lịch sử (MaHD 1..34) & hóa đơn đang mở (MaHD 35..37)
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- Lịch sử tiêu biểu
(1,  1, 3, 15000), (1,  5, 2, 10000),
(2,  2, 3, 20000), (2, 12, 1, 50000),
(3,  1, 4, 15000), (3,  7, 1, 45000), (3, 12, 1, 50000),
(4,  6, 4, 25000), (4,  7, 1, 45000), (4,  9, 2, 35000),
(5,  1, 3, 15000), (5, 13, 2, 15000),
(6,  2, 2, 20000), (6,  7, 1, 45000), (6, 12, 1, 50000),
(7,  1, 4, 15000), (7,  9, 1, 35000),
(8,  6, 3, 25000), (8,  8, 1, 50000), (8, 12, 1, 50000), (8, 11, 2, 5000),
(9,  1, 4, 15000), (9, 11, 4,  5000),
(10, 3, 2, 25000), (10, 7, 1, 45000), (10, 14, 1, 10000),
(11, 1, 4, 15000), (11, 10, 2, 40000),
(12, 2, 3, 20000), (12, 7, 1, 45000), (12, 12, 1, 50000), (12, 11, 2, 5000),
(13, 6, 4, 25000), (13, 8, 1, 50000), (13, 12, 1, 50000), (13, 11, 2, 5000),
(14, 1, 4, 15000), (14, 5, 1, 10000),
(15, 2, 2, 20000), (15, 7, 1, 45000), (15, 10, 1, 40000),
(16, 1, 4, 15000), (16, 12, 1, 50000),
(17, 6, 3, 25000), (17, 8, 1, 50000), (17, 12, 1, 50000),
(18, 2, 4, 20000), (18, 7, 2, 45000), (18, 9, 2, 35000),
(19, 1, 3, 15000), (19, 10, 1, 40000),
(20, 3, 2, 25000), (20, 7, 1, 45000), (20, 11, 4, 5000),
(21, 1, 4, 15000), (21, 13, 2, 15000),
(22, 2, 3, 20000), (22, 8, 1, 50000), (22, 12, 1, 50000),
(23, 6, 4, 25000), (23, 7, 1, 45000), (23, 12, 1, 50000),
(24, 1, 5, 15000), (24, 7, 2, 45000), (24, 12, 2, 50000),
(25, 1, 4, 15000), (25, 9, 1, 35000),
(26, 2, 3, 20000), (26, 12, 1, 50000), (26, 11, 2, 5000),
(27, 3, 2, 25000), (27, 7, 1, 45000), (27, 10, 1, 40000),
(28, 1, 5, 15000), (28, 9, 2, 35000),
(29, 2, 3, 20000), (29, 9, 2, 35000),
(30, 6, 4, 25000), (30, 7, 1, 45000), (30, 12, 1, 50000), (30, 13, 1, 15000),
(31, 1, 6, 15000), (31, 8, 2, 50000), (31, 12, 2, 50000),
(32, 1, 4, 15000), (32, 9, 1, 35000),
(33, 2, 2, 20000), (33, 8, 1, 50000), (33, 12, 1, 50000),
(34, 6, 4, 25000), (34, 7, 1, 45000), (34, 12, 1, 50000),

-- Chi tiết gọi món của 3 bàn ĐANG CHƠI (MaHD: 35, 36, 37)
(35, 1,  4, 15000), -- Bàn Lỗ 02: 4 Sting Dâu (60k)
(35, 7,  1, 45000), -- Bàn Lỗ 02: 1 Mì xào bò trứng (45k) -> Cộng 105k
(36, 2,  3, 20000), -- Bàn Carom 01: 3 RedBull Thái (60k)
(36, 7,  1, 45000), -- Bàn Carom 01: 1 Mì xào bò trứng (45k)
(36, 12, 1, 50000), -- Bàn Carom 01: 1 Thuê gậy Carbon Pro (50k) -> Cộng 155k
(37, 6,  4, 25000), -- Bàn Snooker VIP 01: 4 Bia Tiger (100k)
(37, 7,  1, 45000), -- Bàn Snooker VIP 01: 1 Mì xào bò trứng (45k)
(37, 12, 2, 50000); -- Bàn Snooker VIP 01: 2 Thuê gậy Carbon Pro (100k) -> Cộng 245k
GO
