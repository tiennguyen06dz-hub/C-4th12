namespace DTO
{
    public class ChiTietHoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    public class ThongKeTongQuanDTO
    {
        public decimal TongDoanhThu { get; set; }
        public decimal TongTienGio { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongGiamGia { get; set; }
        public int SoLuotKhach { get; set; }
        public decimal DoanhThuKyTruoc { get; set; }

        public decimal TyTrongTienGio
        {
            get
            {
                decimal gross = TongTienGio + TongTienDichVu;
                return gross > 0 ? (TongTienGio * 100m / gross) : 0m;
            }
        }

        public decimal TyTrongDichVu
        {
            get
            {
                decimal gross = TongTienGio + TongTienDichVu;
                return gross > 0 ? (TongTienDichVu * 100m / gross) : 0m;
            }
        }

        public decimal TrungBinhMoiHoaDon => SoLuotKhach > 0 ? (TongDoanhThu / SoLuotKhach) : 0m;

        public decimal PhanTramTangTruong
        {
            get
            {
                if (DoanhThuKyTruoc <= 0) return TongDoanhThu > 0 ? 100m : 0m;
                return ((TongDoanhThu - DoanhThuKyTruoc) * 100m) / DoanhThuKyTruoc;
            }
        }
    }
}
