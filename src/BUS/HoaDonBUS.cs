using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _hoaDonDAL = new HoaDonDAL();
        private readonly MenuDichVuDAL _menuDAL = new MenuDichVuDAL();

        public int MoBan(int maBan)
        {
            if (maBan <= 0)
                throw new ArgumentException("Vui lòng chọn bàn cần mở.");
            return _hoaDonDAL.MoBan(maBan);
        }

        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            if (maHD <= 0)
                throw new ArgumentException("Không xác định được hóa đơn đang mở.");
            if (maBanCu == maBanMoi)
                throw new ArgumentException("Bàn chuyển đến phải khác bàn hiện tại.");
            return _hoaDonDAL.ChuyenBan(maHD, maBanCu, maBanMoi);
        }

        public HoaDonDTO LayHoaDonDangMoTheoBan(int maBan)
        {
            return _hoaDonDAL.LayHoaDonDangMoTheoBan(maBan);
        }

        public DataTable LayChiTietHoaDonDataTable(int maHD)
        {
            return _hoaDonDAL.LayChiTietHoaDonDataTable(maHD);
        }

        /// <summary>
        /// Thêm món mới hoặc cộng dồn số lượng trên DataTable (Disconnected Model) rồi đồng bộ qua SqlDataAdapter.
        /// Có kiểm tra tồn kho đối với nhóm 'Đồ ăn' và 'Đồ uống' (bỏ qua đối với 'Phụ kiện').
        /// </summary>
        public void ThemMonVaoHoaDon(int maHD, DataTable dtChiTiet, int maDV, int soLuongThem)
        {
            if (maHD <= 0)
                throw new ArgumentException("Bàn chưa mở hóa đơn.");
            if (dtChiTiet == null)
                throw new ArgumentNullException(nameof(dtChiTiet));
            if (soLuongThem <= 0)
                throw new ArgumentException("Số lượng gọi thêm phải lớn hơn 0.");

            MenuDichVuDTO dvThucTe = _menuDAL.LayDichVuTheoMa(maDV);
            if (dvThucTe == null)
                throw new InvalidOperationException("Không tìm thấy dịch vụ trong thực đơn.");

            DataRow existingRow = dtChiTiet.Rows.Find(new object[] { maHD, maDV });
            int soLuongHienCo = 0;
            if (existingRow != null && existingRow.RowState != DataRowState.Deleted)
            {
                soLuongHienCo = Convert.ToInt32(existingRow["SoLuong"]);
            }

            int tongSoLuongMoi = soLuongHienCo + soLuongThem;

            // Kiểm tra tồn kho trước khi cho phép gọi đối với nhóm "Đồ ăn" và "Đồ uống"
            bool canKiemTraKho = string.Equals(dvThucTe.LoaiDV, "Đồ ăn", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(dvThucTe.LoaiDV, "Đồ uống", StringComparison.OrdinalIgnoreCase);

            if (canKiemTraKho && tongSoLuongMoi > dvThucTe.TonKho)
            {
                throw new InvalidOperationException(
                    $"Mặt hàng '{dvThucTe.TenDV}' ({dvThucTe.LoaiDV}) không đủ tồn kho!\n" +
                    $"• Tồn kho hiện tại: {dvThucTe.TonKho}\n" +
                    $"• Đã gọi trong bàn: {soLuongHienCo}\n" +
                    $"• Yêu cầu thêm: {soLuongThem} (Tổng: {tongSoLuongMoi})");
            }

            if (existingRow != null && existingRow.RowState != DataRowState.Deleted)
            {
                existingRow["SoLuong"] = tongSoLuongMoi;
            }
            else
            {
                DataRow newRow = dtChiTiet.NewRow();
                newRow["MaHD"] = maHD;
                newRow["MaDV"] = dvThucTe.MaDV;
                newRow["TenDV"] = dvThucTe.TenDV;
                newRow["LoaiDV"] = dvThucTe.LoaiDV;
                newRow["SoLuong"] = soLuongThem;
                newRow["DonGia"] = dvThucTe.DonGia;
                dtChiTiet.Rows.Add(newRow);
            }

            _hoaDonDAL.DongBoChiTietHoaDon(maHD, dtChiTiet);
        }

        /// <summary>
        /// Giảm số lượng món khi khách hủy bớt (nếu giảm về 0 thì xóa khỏi hóa đơn).
        /// </summary>
        public void GiamSoLuongMon(int maHD, DataTable dtChiTiet, int maDV, int soLuongGiam = 1)
        {
            if (dtChiTiet == null) return;
            if (soLuongGiam <= 0)
                throw new ArgumentException("Số lượng giảm phải lớn hơn 0.");

            DataRow row = dtChiTiet.Rows.Find(new object[] { maHD, maDV });
            if (row == null || row.RowState == DataRowState.Deleted)
                throw new InvalidOperationException("Vui lòng chọn món trong hóa đơn cần giảm số lượng.");

            int soLuongHienTai = Convert.ToInt32(row["SoLuong"]);
            if (soLuongHienTai <= soLuongGiam)
            {
                row.Delete();
            }
            else
            {
                row["SoLuong"] = soLuongHienTai - soLuongGiam;
            }

            _hoaDonDAL.DongBoChiTietHoaDon(maHD, dtChiTiet);
        }

        /// <summary>
        /// Xóa hẳn một món khỏi hóa đơn khi chưa thanh toán.
        /// </summary>
        public void XoaMonKhoiHoaDon(int maHD, DataTable dtChiTiet, int maDV)
        {
            if (dtChiTiet == null) return;
            DataRow row = dtChiTiet.Rows.Find(new object[] { maHD, maDV });
            if (row == null || row.RowState == DataRowState.Deleted)
                throw new InvalidOperationException("Vui lòng chọn món cần xóa khỏi hóa đơn.");

            row.Delete();
            _hoaDonDAL.DongBoChiTietHoaDon(maHD, dtChiTiet);
        }

        public decimal TinhTongTienDichVuTuDataTable(DataTable dtChiTiet)
        {
            if (dtChiTiet == null) return 0m;
            decimal sum = 0m;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    sum += Convert.ToInt32(row["SoLuong"]) * Convert.ToDecimal(row["DonGia"]);
                }
            }
            return sum;
        }

        /// <summary>
        /// Quy tắc tính giờ (Mục 2.3):
        /// TongPhut = (GioKetThuc - GioBatDau).TotalMinutes.
        /// - Làm tròn theo block 15 phút (dưới 15 phút tính tối thiểu 15 phút = 0.25 giờ)
        /// - Hoặc tính chính xác theo từng phút tùy cấu hình.
        /// </summary>
        public decimal TinhSoGioQuyDoi(DateTime gioBatDau, DateTime gioKetThuc, bool lamTronBlock15Phut = true)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            if (lamTronBlock15Phut)
            {
                int soBlock15Phut = Math.Max(1, (int)Math.Ceiling(tongPhut / 15.0));
                return soBlock15Phut * 0.25m;
            }
            else
            {
                double soPhutTinh = Math.Max(1.0, Math.Ceiling(tongPhut));
                return Math.Round((decimal)(soPhutTinh / 60.0), 4);
            }
        }

        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, bool lamTronBlock15Phut = true)
        {
            decimal soGio = TinhSoGioQuyDoi(gioBatDau, gioKetThuc, lamTronBlock15Phut);
            return Math.Round(soGio * giaTheoGio, 0, MidpointRounding.AwayFromZero);
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (maHD <= 0 || maBan <= 0)
                throw new ArgumentException("Thông tin hóa đơn hoặc bàn không hợp lệ.");
            if (giamGia < 0)
                throw new ArgumentException("Số tiền giảm giá không được âm.");
            if (giamGia > tienGioChoi + tienDichVu)
                throw new ArgumentException("Số tiền giảm giá không được vượt quá tổng tiền giờ và dịch vụ.");

            return _hoaDonDAL.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
        }
    }
}
