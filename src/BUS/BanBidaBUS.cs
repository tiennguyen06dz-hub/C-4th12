using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _banDAL = new BanBidaDAL();

        public List<BanBidaDTO> LayDanhSachBan()
        {
            return _banDAL.LayDanhSachBan();
        }

        public List<BanBidaDTO> LayDanhSachBanTrong()
        {
            return _banDAL.LayDanhSachBan()
                .Where(b => string.Equals(b.TrangThai, "Trống", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public BanBidaDTO LayBanTheoMa(int maBan)
        {
            return _banDAL.LayBanTheoMa(maBan);
        }

        public bool ThemBan(BanBidaDTO ban)
        {
            ValidateBan(ban);
            if (string.IsNullOrWhiteSpace(ban.TrangThai))
                ban.TrangThai = "Trống";
            return _banDAL.ThemBan(ban);
        }

        public bool CapNhatBan(BanBidaDTO ban)
        {
            if (ban.MaBan <= 0)
                throw new ArgumentException("Mã bàn không hợp lệ.");
            ValidateBan(ban);

            BanBidaDTO hienTai = _banDAL.LayBanTheoMa(ban.MaBan);
            if (hienTai != null && hienTai.TrangThai == "Đang chơi" && ban.TrangThai != "Đang chơi")
            {
                throw new InvalidOperationException("Bàn đang có khách chơi, không thể đổi trạng thái thủ công. Vui lòng thanh toán hoặc chuyển bàn trước.");
            }

            return _banDAL.CapNhatBan(ban);
        }

        public bool ChuyenDoiBaoTri(int maBan)
        {
            BanBidaDTO ban = _banDAL.LayBanTheoMa(maBan);
            if (ban == null)
                throw new InvalidOperationException("Không tìm thấy bàn bida.");

            if (ban.TrangThai == "Đang chơi")
                throw new InvalidOperationException("Không thể đưa bàn đang có khách chơi vào trạng thái Bảo trì.");

            string trangThaiMoi = ban.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
            return _banDAL.CapNhatTrangThaiBan(maBan, trangThaiMoi);
        }

        public bool XoaBan(int maBan)
        {
            BanBidaDTO ban = _banDAL.LayBanTheoMa(maBan);
            if (ban == null)
                throw new InvalidOperationException("Không tìm thấy bàn cần xóa.");
            if (ban.TrangThai == "Đang chơi")
                throw new InvalidOperationException("Không thể xóa bàn đang có khách chơi.");

            return _banDAL.XoaBan(maBan);
        }

        private static void ValidateBan(BanBidaDTO ban)
        {
            if (ban == null)
                throw new ArgumentNullException(nameof(ban));
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                throw new ArgumentException("Tên bàn không được để trống.");
            if (string.IsNullOrWhiteSpace(ban.LoaiBan))
                throw new ArgumentException("Vui lòng chọn loại bàn (Pool / Carom / Snooker).");
            if (ban.GiaTheoGio <= 0)
                throw new ArgumentException("Đơn giá theo giờ phải lớn hơn 0.");
        }
    }
}
