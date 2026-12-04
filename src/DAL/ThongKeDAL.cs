using System;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ThongKeDAL
    {
        private static void AddDateAndTypeParams(SqlCommand cmd, DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            DateTime start = tuNgay.Date;
            DateTime endExclusive = denNgay.Date.AddDays(1);
            cmd.Parameters.AddWithValue("@TuNgay", start);
            cmd.Parameters.AddWithValue("@DenNgay", endExclusive);
            cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) || loaiBan == "Tất cả bàn" ? (object)DBNull.Value : loaiBan);
        }

        /// <summary>
        /// Mục 3.1: Các chỉ số KPI tổng quan (Tổng doanh thu, Tiền giờ, Tiền dịch vụ, Số lượt khách)
        /// </summary>
        public ThongKeTongQuanDTO LayThongKeTongQuan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            const string sql = @"
                SELECT
                    COUNT(h.MaHD) AS SoLuotKhach,
                    ISNULL(SUM(h.TienGioChoi), 0) AS TongTienGio,
                    ISNULL(SUM(h.TienDichVu), 0) AS TongTienDichVu,
                    ISNULL(SUM(h.GiamGia), 0) AS TongGiamGia,
                    ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongDoanhThu
                FROM HoaDon h
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                WHERE h.TrangThai = 1
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) >= @TuNgay
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) < @DenNgay
                  AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)";

            var result = new ThongKeTongQuanDTO();
            using (SqlConnection conn = DBConnection.CreateConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.SoLuotKhach = Convert.ToInt32(reader["SoLuotKhach"]);
                            result.TongTienGio = Convert.ToDecimal(reader["TongTienGio"]);
                            result.TongTienDichVu = Convert.ToDecimal(reader["TongTienDichVu"]);
                            result.TongGiamGia = Convert.ToDecimal(reader["TongGiamGia"]);
                            result.TongDoanhThu = Convert.ToDecimal(reader["TongDoanhThu"]);
                        }
                    }
                }

                // Tính doanh thu kỳ liền trước có cùng độ dài ngày để hiển thị % tăng trưởng
                int days = Math.Max(1, (denNgay.Date - tuNgay.Date).Days + 1);
                DateTime prevStart = tuNgay.Date.AddDays(-days);
                DateTime prevEnd = tuNgay.Date.AddDays(-1);

                using (SqlCommand prevCmd = new SqlCommand(sql, conn))
                {
                    AddDateAndTypeParams(prevCmd, prevStart, prevEnd, loaiBan);
                    using (SqlDataReader reader = prevCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.DoanhThuKyTruoc = Convert.ToDecimal(reader["TongDoanhThu"]);
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Mục 3.1: Bảng thống kê doanh thu chi tiết theo từng ngày & dữ liệu Biểu đồ cột chồng (Tiền giờ vs Dịch vụ)
        /// </summary>
        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            const string sql = @"
                SELECT
                    CAST(ISNULL(h.GioKetThuc, h.GioBatDau) AS DATE) AS Ngay,
                    COUNT(h.MaHD) AS SoHoaDon,
                    ISNULL(SUM(h.TienGioChoi), 0) AS TienGioChoi,
                    ISNULL(SUM(h.TienDichVu), 0) AS TienDichVu,
                    ISNULL(SUM(h.GiamGia), 0) AS GiamGia,
                    ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongDoanhThu
                FROM HoaDon h
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                WHERE h.TrangThai = 1
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) >= @TuNgay
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) < @DenNgay
                  AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
                GROUP BY CAST(ISNULL(h.GioKetThuc, h.GioBatDau) AS DATE)
                ORDER BY Ngay ASC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Mục 3.1 & 3.2: Tỷ trọng doanh thu theo loại bàn (Pool, Carom, Snooker) cho Biểu đồ Tròn
        /// </summary>
        public DataTable LayTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT
                    b.LoaiBan,
                    COUNT(DISTINCT b.MaBan) AS SoBan,
                    COUNT(h.MaHD) AS SoLuotMo,
                    ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongDoanhThu
                FROM BanBida b
                LEFT JOIN HoaDon h
                    ON b.MaBan = h.MaBan
                   AND h.TrangThai = 1
                   AND ISNULL(h.GioKetThuc, h.GioBatDau) >= @TuNgay
                   AND ISNULL(h.GioKetThuc, h.GioBatDau) < @DenNgay
                GROUP BY b.LoaiBan
                ORDER BY TongDoanhThu DESC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date.AddDays(1));
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Mục 3.2: Thống kê tổng số giờ chơi và doanh thu theo từng bàn (MaBan, TenBan, LoaiBan)
        /// </summary>
        public DataTable LayHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            const string sql = @"
                SELECT
                    b.MaBan,
                    b.TenBan,
                    b.LoaiBan,
                    COUNT(h.MaHD) AS SoLuotMo,
                    CAST(ROUND(ISNULL(SUM(DATEDIFF(MINUTE, h.GioBatDau, ISNULL(h.GioKetThuc, h.GioBatDau))) / 60.0, 0), 2) AS DECIMAL(10,2)) AS TongGioChoi,
                    ISNULL(SUM(h.TienGioChoi), 0) AS DoanhThuGio,
                    ISNULL(SUM(h.TienDichVu), 0) AS DoanhThuDichVu,
                    ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongCong
                FROM BanBida b
                LEFT JOIN HoaDon h
                    ON b.MaBan = h.MaBan
                   AND h.TrangThai = 1
                   AND ISNULL(h.GioKetThuc, h.GioBatDau) >= @TuNgay
                   AND ISNULL(h.GioKetThuc, h.GioBatDau) < @DenNgay
                WHERE (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
                GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                ORDER BY TongCong DESC, b.MaBan ASC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Mục 3.2: Thống kê số lượng hóa đơn mở theo khung giờ (Sáng: 08h-12h, Chiều: 12h-18h, Tối: 18h-24h, Đêm: 00h-08h)
        /// </summary>
        public DataTable LayPhanBoKhungGio(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            const string sql = @"
                WITH KhungGioChuan AS (
                    SELECT 1 AS ThuTu, N'08h - 12h (Sáng)' AS KhungGio
                    UNION ALL SELECT 2, N'12h - 18h (Chiều)'
                    UNION ALL SELECT 3, N'18h - 24h (Tối - Giờ vàng)'
                    UNION ALL SELECT 4, N'00h - 08h (Đêm)'
                ),
                DuLieuMoBan AS (
                    SELECT
                        CASE
                            WHEN DATEPART(HOUR, h.GioBatDau) >= 8  AND DATEPART(HOUR, h.GioBatDau) < 12 THEN 1
                            WHEN DATEPART(HOUR, h.GioBatDau) >= 12 AND DATEPART(HOUR, h.GioBatDau) < 18 THEN 2
                            WHEN DATEPART(HOUR, h.GioBatDau) >= 18 AND DATEPART(HOUR, h.GioBatDau) <= 23 THEN 3
                            ELSE 4
                        END AS ThuTu,
                        h.MaHD,
                        (h.TienGioChoi + h.TienDichVu - h.GiamGia) AS DoanhThu
                    FROM HoaDon h
                    INNER JOIN BanBida b ON h.MaBan = b.MaBan
                    WHERE h.GioBatDau >= @TuNgay
                      AND h.GioBatDau < @DenNgay
                      AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
                )
                SELECT
                    k.ThuTu,
                    k.KhungGio,
                    COUNT(d.MaHD) AS SoLuotMo,
                    ISNULL(SUM(d.DoanhThu), 0) AS TongDoanhThu
                FROM KhungGioChuan k
                LEFT JOIN DuLieuMoBan d ON k.ThuTu = d.ThuTu
                GROUP BY k.ThuTu, k.KhungGio
                ORDER BY k.ThuTu ASC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Mục 3.3: Top 5 dịch vụ bán chạy nhất (xếp theo số lượng bán và tổng doanh thu mang lại)
        /// </summary>
        public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            const string sql = @"
                SELECT TOP 5
                    m.MaDV,
                    m.TenDV,
                    m.LoaiDV,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon h ON ct.MaHD = h.MaHD
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE h.TrangThai = 1
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) >= @TuNgay
                  AND ISNULL(h.GioKetThuc, h.GioBatDau) < @DenNgay
                  AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
                GROUP BY m.MaDV, m.TenDV, m.LoaiDV
                ORDER BY TongSoLuong DESC, TongDoanhThu DESC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                AddDateAndTypeParams(cmd, tuNgay, denNgay, loaiBan);
                adapter.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Mục 3.3: Danh sách cảnh báo sắp hết hàng:
        /// Mặc định lọc nhóm 'Đồ ăn', 'Đồ uống' có TonKho <= 10 (hoặc hiển thị toàn bộ khi chiLaySapHet = false).
        /// </summary>
        public DataTable LayDanhSachCanhBaoTonKho(bool chiLaySapHet = true)
        {
            const string sqlSapHet = @"
                SELECT
                    MaDV,
                    N'DV' + RIGHT('00' + CAST(MaDV AS VARCHAR(10)), 2) AS MaDVHienThi,
                    TenDV,
                    LoaiDV,
                    DonGia,
                    TonKho,
                    10 AS DinhMucToiThieu,
                    CASE
                        WHEN TonKho <= 0 THEN N'HẾT HÀNG - NGỪNG BÁN'
                        WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                        ELSE N'SẮP HẾT HÀNG (<= 10)'
                    END AS TrangThaiCanhBao,
                    (30 - TonKho) AS SoLuongDeXuatNhap
                FROM MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống')
                  AND TonKho <= 10
                ORDER BY TonKho ASC, TenDV ASC";

            const string sqlTatCa = @"
                SELECT
                    MaDV,
                    N'DV' + RIGHT('00' + CAST(MaDV AS VARCHAR(10)), 2) AS MaDVHienThi,
                    TenDV,
                    LoaiDV,
                    DonGia,
                    TonKho,
                    10 AS DinhMucToiThieu,
                    CASE
                        WHEN LoaiDV = N'Phụ kiện' THEN N'An toàn (Phụ kiện không trừ kho)'
                        WHEN TonKho <= 0 THEN N'HẾT HÀNG - NGỪNG BÁN'
                        WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                        WHEN TonKho <= 10 THEN N'SẮP HẾT HÀNG (<= 10)'
                        ELSE N'Đủ tồn kho'
                    END AS TrangThaiCanhBao,
                    CASE
                        WHEN LoaiDV = N'Phụ kiện' OR TonKho > 10 THEN 0
                        ELSE (30 - TonKho)
                    END AS SoLuongDeXuatNhap
                FROM MenuDichVu
                ORDER BY
                    CASE WHEN LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= 10 THEN 0 ELSE 1 END,
                    TonKho ASC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(chiLaySapHet ? sqlSapHet : sqlTatCa, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
            return dt;
        }
    }
}
