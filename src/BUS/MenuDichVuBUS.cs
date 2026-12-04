using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayDanhSachDichVu()
        {
            return _menuDAL.LayDanhSachDichVu();
        }

        public MenuDichVuDTO LayDichVuTheoMa(int maDV)
        {
            return _menuDAL.LayDichVuTheoMa(maDV);
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            ValidateDichVu(dv);
            return _menuDAL.ThemDichVu(dv);
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            if (dv.MaDV <= 0)
                throw new ArgumentException("Mã dịch vụ không hợp lệ.");
            ValidateDichVu(dv);
            return _menuDAL.CapNhatDichVu(dv);
        }

        public bool NhapThemTonKho(int maDV, int soLuongThem)
        {
            if (maDV <= 0)
                throw new ArgumentException("Vui lòng chọn mặt hàng cần nhập kho.");
            if (soLuongThem <= 0)
                throw new ArgumentException("Số lượng nhập thêm phải lớn hơn 0.");
            return _menuDAL.NhapThemTonKho(maDV, soLuongThem);
        }

        public bool XoaDichVu(int maDV)
        {
            if (maDV <= 0)
                throw new ArgumentException("Mã dịch vụ không hợp lệ.");
            return _menuDAL.XoaDichVu(maDV);
        }

        private static void ValidateDichVu(MenuDichVuDTO dv)
        {
            if (dv == null)
                throw new ArgumentNullException(nameof(dv));
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new ArgumentException("Tên dịch vụ / mặt hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(dv.LoaiDV))
                throw new ArgumentException("Vui lòng chọn nhóm dịch vụ (Đồ uống / Đồ ăn / Phụ kiện).");
            if (dv.DonGia < 0)
                throw new ArgumentException("Đơn giá không được nhỏ hơn 0.");
            if (dv.TonKho < 0)
                throw new ArgumentException("Số lượng tồn kho không được nhỏ hơn 0.");
        }
    }
}
