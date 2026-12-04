using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> LayDanhSachDichVu()
        {
            var list = new List<MenuDichVuDTO>();
            const string sql = @"SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY LoaiDV, TenDV";

            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuDichVuDTO
                        {
                            MaDV = Convert.ToInt32(reader["MaDV"]),
                            TenDV = reader["TenDV"].ToString(),
                            LoaiDV = reader["LoaiDV"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            TonKho = Convert.ToInt32(reader["TonKho"])
                        });
                    }
                }
            }
            return list;
        }

        public MenuDichVuDTO LayDichVuTheoMa(int maDV)
        {
            const string sql = @"SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new MenuDichVuDTO
                        {
                            MaDV = Convert.ToInt32(reader["MaDV"]),
                            TenDV = reader["TenDV"].ToString(),
                            LoaiDV = reader["LoaiDV"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            TonKho = Convert.ToInt32(reader["TonKho"])
                        };
                    }
                }
            }
            return null;
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            const string sql = @"INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
                                 VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            const string sql = @"UPDATE MenuDichVu
                                 SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
                                 WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", dv.MaDV);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool NhapThemTonKho(int maDV, int soLuongThem)
        {
            const string sql = @"UPDATE MenuDichVu SET TonKho = TonKho + @SoLuongThem WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                cmd.Parameters.AddWithValue("@SoLuongThem", soLuongThem);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVu(int maDV)
        {
            const string sql = @"DELETE FROM MenuDichVu WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
