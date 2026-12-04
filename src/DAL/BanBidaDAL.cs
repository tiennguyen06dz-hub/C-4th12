using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> LayDanhSachBan()
        {
            var list = new List<BanBidaDTO>();
            const string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       hd.MaHD AS MaHDHienTai,
                       hd.GioBatDau AS GioBatDauHienTai,
                       ISNULL(hd.TienDichVu, 0) AS TienDichVuTamTinh
                FROM BanBida b
                OUTER APPLY (
                    SELECT TOP 1 h.MaHD, h.GioBatDau,
                           (SELECT ISNULL(SUM(ct.SoLuong * ct.DonGia), 0)
                            FROM ChiTietHoaDon ct WHERE ct.MaHD = h.MaHD) AS TienDichVu
                    FROM HoaDon h
                    WHERE h.MaBan = b.MaBan AND h.TrangThai = 0
                    ORDER BY h.GioBatDau DESC
                ) hd
                ORDER BY b.MaBan ASC";

            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new BanBidaDTO
                        {
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"] == DBNull.Value ? "" : reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            TrangThai = reader["TrangThai"].ToString(),
                            MaHDHienTai = reader["MaHDHienTai"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["MaHDHienTai"]),
                            GioBatDauHienTai = reader["GioBatDauHienTai"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioBatDauHienTai"]),
                            TienDichVuTamTinh = Convert.ToDecimal(reader["TienDichVuTamTinh"])
                        });
                    }
                }
            }
            return list;
        }

        public BanBidaDTO LayBanTheoMa(int maBan)
        {
            const string sql = @"SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai FROM BanBida WHERE MaBan = @MaBan";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new BanBidaDTO
                        {
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            TenBan = reader["TenBan"].ToString(),
                            LoaiBan = reader["LoaiBan"] == DBNull.Value ? "" : reader["LoaiBan"].ToString(),
                            GiaTheoGio = Convert.ToDecimal(reader["GiaTheoGio"]),
                            TrangThai = reader["TrangThai"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public bool ThemBan(BanBidaDTO ban)
        {
            const string sql = @"INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai)
                                 VALUES (@TenBan, @LoaiBan, @GiaTheoGio, @TrangThai)";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
                cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan);
                cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
                cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai ?? "Trống");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatBan(BanBidaDTO ban)
        {
            const string sql = @"UPDATE BanBida
                                 SET TenBan = @TenBan, LoaiBan = @LoaiBan, GiaTheoGio = @GiaTheoGio, TrangThai = @TrangThai
                                 WHERE MaBan = @MaBan";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
                cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
                cmd.Parameters.AddWithValue("@LoaiBan", ban.LoaiBan);
                cmd.Parameters.AddWithValue("@GiaTheoGio", ban.GiaTheoGio);
                cmd.Parameters.AddWithValue("@TrangThai", ban.TrangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThai)
        {
            const string sql = @"UPDATE BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaBan(int maBan)
        {
            const string sql = @"DELETE FROM BanBida WHERE MaBan = @MaBan";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
