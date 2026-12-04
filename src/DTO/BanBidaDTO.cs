using System;

namespace DTO
{
    public class BanBidaDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string LoaiBan { get; set; }
        public decimal GiaTheoGio { get; set; }
        public string TrangThai { get; set; }

        // Thông tin mở rộng khi bàn đang chơi
        public int? MaHDHienTai { get; set; }
        public DateTime? GioBatDauHienTai { get; set; }
        public decimal TienDichVuTamTinh { get; set; }

        public override string ToString()
        {
            return $"{TenBan} ({LoaiBan} - {GiaTheoGio:N0}đ/h)";
        }
    }
}
