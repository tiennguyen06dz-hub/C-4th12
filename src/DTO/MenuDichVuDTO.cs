namespace DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        public string HienThiMenu
        {
            get
            {
                if (LoaiDV == "Phụ kiện")
                    return $"{TenDV} - {DonGia:N0}đ [Phụ kiện]";
                return $"{TenDV} - {DonGia:N0}đ [Tồn: {TonKho}]";
            }
        }
    }
}
