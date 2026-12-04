using System;
using System.Data;
using System.IO;
using System.Text;
using DAL;
using DTO;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _thongKeDAL = new ThongKeDAL();

        private static void ValidateDateRange(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu ('Từ ngày') không được lớn hơn ngày kết thúc ('Đến ngày').");
        }

        public ThongKeTongQuanDTO LayThongKeTongQuan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayThongKeTongQuan(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayTyTrongTheoLoaiBan(tuNgay, denNgay);
        }

        public DataTable LayHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayHieuSuatTungBan(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayPhanBoKhungGio(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayPhanBoKhungGio(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            ValidateDateRange(tuNgay, denNgay);
            return _thongKeDAL.LayTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
        }

        public DataTable LayDanhSachCanhBaoTonKho(bool chiLaySapHet = true)
        {
            return _thongKeDAL.LayDanhSachCanhBaoTonKho(chiLaySapHet);
        }

        /// <summary>
        /// Xuất dữ liệu DataTable ra file CSV có BOM UTF-8 để mở trực tiếp trên Microsoft Excel không lỗi tiếng Việt.
        /// </summary>
        public void XuatBaoCaoRaCSV(DataTable dt, string filePath, string tieuDe = null)
        {
            if (dt == null)
                throw new ArgumentNullException(nameof(dt));

            var sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(tieuDe))
            {
                sb.AppendLine(EscapeCsv(tieuDe));
                sb.AppendLine($"Ngày xuất báo cáo:,{EscapeCsv(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))}");
                sb.AppendLine();
            }

            // Header
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(",");
                sb.Append(EscapeCsv(dt.Columns[i].ColumnName));
            }
            sb.AppendLine();

            // Rows
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(",");
                    object val = row[i];
                    string text = val == null || val == DBNull.Value ? "" : val.ToString();
                    sb.Append(EscapeCsv(text));
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }
    }
}
