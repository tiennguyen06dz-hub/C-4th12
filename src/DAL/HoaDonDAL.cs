using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        /// <summary>
        /// Mở bàn mới: Tạo bản ghi HoaDon (GioBatDau = GETDATE(), TrangThai = 0)
        /// đồng thời cập nhật BanBida.TrangThai = N'Đang chơi' trong một SqlTransaction.
        /// </summary>
        public int MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        const string checkSql = @"SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @MaBan";
                        using (SqlCommand checkCmd = new SqlCommand(checkSql, conn, trans))
                        {
                            checkCmd.Parameters.AddWithValue("@MaBan", maBan);
                            object statusObj = checkCmd.ExecuteScalar();
                            if (statusObj == null)
                                throw new InvalidOperationException("Không tìm thấy bàn bida được chọn.");
                            if (statusObj.ToString() != "Trống")
                                throw new InvalidOperationException($"Bàn hiện đang ở trạng thái '{statusObj}', không thể mở bàn.");
                        }

                        const string insertHdSql = @"
                            INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai)
                            VALUES (@MaBan, GETDATE(), NULL, 0, 0, 0, 0);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int maHD;
                        using (SqlCommand insertCmd = new SqlCommand(insertHdSql, conn, trans))
                        {
                            insertCmd.Parameters.AddWithValue("@MaBan", maBan);
                            maHD = Convert.ToInt32(insertCmd.ExecuteScalar());
                        }

                        const string updateBanSql = @"UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
                        using (SqlCommand updateCmd = new SqlCommand(updateBanSql, conn, trans))
                        {
                            updateCmd.Parameters.AddWithValue("@MaBan", maBan);
                            updateCmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return maHD;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Nghiệp vụ nâng cao: Chuyển bàn đang chơi sang một bàn trống khác bằng SqlTransaction.
        /// </summary>
        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        const string checkNewSql = @"SELECT TrangThai FROM BanBida WITH (UPDLOCK) WHERE MaBan = @MaBanMoi";
                        using (SqlCommand checkCmd = new SqlCommand(checkNewSql, conn, trans))
                        {
                            checkCmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            object st = checkCmd.ExecuteScalar();
                            if (st == null || st.ToString() != "Trống")
                                throw new InvalidOperationException("Bàn đích phải ở trạng thái 'Trống'.");
                        }

                        const string updateHdSql = @"UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND TrangThai = 0";
                        using (SqlCommand cmdHd = new SqlCommand(updateHdSql, conn, trans))
                        {
                            cmdHd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            cmdHd.Parameters.AddWithValue("@MaHD", maHD);
                            int rows = cmdHd.ExecuteNonQuery();
                            if (rows == 0)
                                throw new InvalidOperationException("Không tìm thấy hóa đơn đang mở để chuyển bàn.");
                        }

                        const string updateOldSql = @"UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu";
                        using (SqlCommand cmdOld = new SqlCommand(updateOldSql, conn, trans))
                        {
                            cmdOld.Parameters.AddWithValue("@MaBanCu", maBanCu);
                            cmdOld.ExecuteNonQuery();
                        }

                        const string updateNewSql = @"UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi";
                        using (SqlCommand cmdNew = new SqlCommand(updateNewSql, conn, trans))
                        {
                            cmdNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                            cmdNew.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return true;
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Lấy hóa đơn chưa thanh toán (TrangThai = 0) của bàn đang chơi.
        /// </summary>
        public HoaDonDTO LayHoaDonDangMoTheoBan(int maBan)
        {
            const string sql = @"
                SELECT TOP 1 h.MaHD, h.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio,
                       h.GioBatDau, h.GioKetThuc, h.TienGioChoi,
                       (SELECT ISNULL(SUM(ct.SoLuong * ct.DonGia), 0) FROM ChiTietHoaDon ct WHERE ct.MaHD = h.MaHD) AS TienDichVu,
                       h.GiamGia, h.TrangThai
                FROM HoaDon h
                INNER JOIN BanBida b ON h.MaBan = b.MaBan
                WHERE h.MaBan = @MaBan AND h.TrangThai = 0
                ORDER BY h.GioBatDau DESC";

            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = Convert.ToInt32(reader["MaHD"]),
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            GioBatDau = Convert.ToDateTime(reader["GioBatDau"]),
                            GioKetThuc = reader["GioKetThuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioKetThuc"]),
                            TienGioChoi = Convert.ToDecimal(reader["TienGioChoi"]),
                            TienDichVu = Convert.ToDecimal(reader["TienDichVu"]),
                            GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                            TrangThai = Convert.ToBoolean(reader["TrangThai"])
                        };
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Mô hình dữ liệu ngắt kết nối (Disconnected Model - Mục 2.2):
        /// Dùng SqlDataAdapter nạp danh sách ChiTietHoaDon của hóa đơn chưa thanh toán vào DataTable.
        /// </summary>
        public DataTable LayChiTietHoaDonDataTable(int maHD)
        {
            const string sql = @"
                SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia
                FROM ChiTietHoaDon ct
                INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                WHERE ct.MaHD = @MaHD
                ORDER BY m.TenDV";

            DataTable dt = new DataTable("ChiTietHoaDon");
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand selectCmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(selectCmd))
            {
                selectCmd.Parameters.AddWithValue("@MaHD", maHD);
                adapter.Fill(dt);
            }

            dt.PrimaryKey = new DataColumn[] { dt.Columns["MaHD"], dt.Columns["MaDV"] };

            if (!dt.Columns.Contains("ThanhTien"))
            {
                DataColumn colThanhTien = new DataColumn("ThanhTien", typeof(decimal), "SoLuong * DonGia");
                dt.Columns.Add(colThanhTien);
            }

            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Đồng bộ DataTable (Added / Modified / Deleted) xuống bảng ChiTietHoaDon thông qua SqlDataAdapter,
        /// đồng thời cập nhật cột TienDichVu trong HoaDon.
        /// </summary>
        public void DongBoChiTietHoaDon(int maHD, DataTable dtChiTiet)
        {
            using (SqlConnection conn = DBConnection.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter())
                        {
                            adapter.InsertCommand = new SqlCommand(
                                @"INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
                                  VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)", conn, trans);
                            adapter.InsertCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD");
                            adapter.InsertCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV");
                            adapter.InsertCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                            adapter.InsertCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");

                            adapter.UpdateCommand = new SqlCommand(
                                @"UPDATE ChiTietHoaDon
                                  SET SoLuong = @SoLuong, DonGia = @DonGia
                                  WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, trans);
                            adapter.UpdateCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                            adapter.UpdateCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
                            adapter.UpdateCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                            adapter.UpdateCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                            adapter.DeleteCommand = new SqlCommand(
                                @"DELETE FROM ChiTietHoaDon
                                  WHERE MaHD = @MaHD AND MaDV = @MaDV", conn, trans);
                            adapter.DeleteCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                            adapter.DeleteCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                            adapter.Update(dtChiTiet);
                        }

                        const string updateTienDvSql = @"
                            UPDATE HoaDon
                            SET TienDichVu = ISNULL((SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD = @MaHD), 0)
                            WHERE MaHD = @MaHD";
                        using (SqlCommand cmdUpdate = new SqlCommand(updateTienDvSql, conn, trans))
                        {
                            cmdUpdate.Parameters.AddWithValue("@MaHD", maHD);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        trans.Commit();
                        dtChiTiet.AcceptChanges();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Thực thi giao dịch Thanh Toán bằng SqlTransaction tại tầng DAL (Mục 2.3):
        /// Bước 1: Cập nhật GioKetThuc = GETDATE() (hoặc thời điểm chốt), TienGioChoi, TienDichVu, GiamGia, TrangThai = 1 cho HoaDon.
        /// Bước 2: Duyệt danh sách ChiTietHoaDon, trừ TonKho trong MenuDichVu (BỎ QUA nếu LoaiDV = N'Phụ kiện').
        /// Bước 3: Cập nhật trạng thái bàn trong BanBida về N'Trống'.
        /// Bước 4: Commit nếu thành công; Rollback nếu phát sinh bất kỳ lỗi nào.
        /// </summary>
        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.CreateConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Bước 1: Cập nhật thông tin thanh toán vào bảng HoaDon
                        const string updateHoaDonSql = @"
                            UPDATE HoaDon
                            SET GioKetThuc = @GioKetThuc,
                                TienGioChoi = @TienGioChoi,
                                TienDichVu  = @TienDichVu,
                                GiamGia     = @GiamGia,
                                TrangThai   = 1
                            WHERE MaHD = @MaHD AND TrangThai = 0";

                        using (SqlCommand cmdHoaDon = new SqlCommand(updateHoaDonSql, conn, transaction))
                        {
                            cmdHoaDon.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                            cmdHoaDon.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                            cmdHoaDon.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                            cmdHoaDon.Parameters.AddWithValue("@GiamGia", giamGia);
                            cmdHoaDon.Parameters.AddWithValue("@MaHD", maHD);

                            int affected = cmdHoaDon.ExecuteNonQuery();
                            if (affected == 0)
                                throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
                        }

                        // Bước 2: Đọc danh sách ChiTietHoaDon và trừ TonKho (bỏ qua nếu LoaiDV = N'Phụ kiện')
                        var danhSachChiTiet = new List<ChiTietHoaDonDTO>();
                        const string selectChiTietSql = @"
                            SELECT ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, m.TonKho
                            FROM ChiTietHoaDon ct
                            INNER JOIN MenuDichVu m WITH (UPDLOCK) ON ct.MaDV = m.MaDV
                            WHERE ct.MaHD = @MaHD";

                        using (SqlCommand cmdChiTiet = new SqlCommand(selectChiTietSql, conn, transaction))
                        {
                            cmdChiTiet.Parameters.AddWithValue("@MaHD", maHD);
                            using (SqlDataReader reader = cmdChiTiet.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int maDV = Convert.ToInt32(reader["MaDV"]);
                                    string tenDV = reader["TenDV"].ToString();
                                    string loaiDV = reader["LoaiDV"].ToString();
                                    int soLuong = Convert.ToInt32(reader["SoLuong"]);
                                    int tonKhoHienTai = Convert.ToInt32(reader["TonKho"]);

                                    if (!string.Equals(loaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (tonKhoHienTai < soLuong)
                                        {
                                            throw new InvalidOperationException(
                                                $"Mặt hàng '{tenDV}' không đủ tồn kho để xuất (Tồn: {tonKhoHienTai}, Cần: {soLuong}).");
                                        }
                                    }

                                    danhSachChiTiet.Add(new ChiTietHoaDonDTO
                                    {
                                        MaHD = maHD,
                                        MaDV = maDV,
                                        TenDV = tenDV,
                                        LoaiDV = loaiDV,
                                        SoLuong = soLuong
                                    });
                                }
                            }
                        }

                        const string truTonKhoSql = @"
                            UPDATE MenuDichVu
                            SET TonKho = TonKho - @SoLuong
                            WHERE MaDV = @MaDV";

                        foreach (ChiTietHoaDonDTO item in danhSachChiTiet)
                        {
                            // Lưu ý bắt buộc: Bỏ qua bước trừ kho nếu LoaiDV = N'Phụ kiện'
                            if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                                continue;

                            using (SqlCommand cmdTruKho = new SqlCommand(truTonKhoSql, conn, transaction))
                            {
                                cmdTruKho.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                                cmdTruKho.Parameters.AddWithValue("@MaDV", item.MaDV);
                                cmdTruKho.ExecuteNonQuery();
                            }
                        }

                        // Bước 3: Cập nhật trạng thái bàn trong BanBida về N'Trống'
                        const string updateBanSql = @"UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                        using (SqlCommand cmdBan = new SqlCommand(updateBanSql, conn, transaction))
                        {
                            cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                            cmdBan.ExecuteNonQuery();
                        }

                        // Bước 4: Hoàn tất giao dịch
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        try { transaction.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }
    }
}
