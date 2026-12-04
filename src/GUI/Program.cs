using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args != null && args.Length >= 2 && string.Equals(args[0], "--capture-docs", StringComparison.OrdinalIgnoreCase))
            {
                ChupAnhTaiLieuTuDong(args[1]);
                return;
            }

            Application.Run(new frmMain());
        }

        private static void ChupAnhTaiLieuTuDong(string docsDir)
        {
            Directory.CreateDirectory(docsDir);

            // 1 & 2: frmMain (Sơ đồ bàn & Gọi dịch vụ)
            using (var mainForm = new frmMain())
            {
                mainForm.StartPosition = FormStartPosition.Manual;
                mainForm.Location = new Point(30, 20);
                mainForm.Show();
                PumpEvents(400);

                // 01_so_do_ban.png: Chọn một bàn Trống để thấy rõ nút [Mở bàn] & sơ đồ trạng thái
                mainForm.ChonBanTheoTrangThaiUuTien("Trống");
                PumpEvents(300);
                LuuAnhForm(mainForm, Path.Combine(docsDir, "01_so_do_ban.png"));

                // 02_goi_dich_vu.png: Chọn một bàn Đang chơi có danh sách món trên DataGridView
                mainForm.ChonBanTheoTrangThaiUuTien("Đang chơi");
                PumpEvents(350);
                LuuAnhForm(mainForm, Path.Combine(docsDir, "02_goi_dich_vu.png"));

                // 03_thanh_toan.png: Mở hộp thoại xác nhận Thanh toán của bàn đang chơi
                using (var thanhToanForm = mainForm.TaoFormThanhToanChoBanDangChon())
                {
                    if (thanhToanForm != null)
                    {
                        thanhToanForm.StartPosition = FormStartPosition.Manual;
                        thanhToanForm.Location = new Point(220, 60);
                        thanhToanForm.ThietLapGiamGiaMau(15000m);
                        thanhToanForm.Show();
                        PumpEvents(350);
                        LuuAnhForm(thanhToanForm, Path.Combine(docsDir, "03_thanh_toan.png"));
                        thanhToanForm.Close();
                    }
                }

                mainForm.Close();
            }

            // 4 & 5: frmStatistics (Tab 1: Cơ cấu doanh thu & Hiệu suất bàn; Tab 2: Top DV & Cảnh báo tồn kho)
            using (var statForm = new frmStatistics())
            {
                statForm.StartPosition = FormStartPosition.Manual;
                statForm.Location = new Point(30, 20);
                statForm.Show();
                statForm.ChonTabThongKe(0);
                PumpEvents(500);
                LuuAnhForm(statForm, Path.Combine(docsDir, "04_bao_cao_doanh_thu.png"));

                statForm.ChonTabThongKe(1);
                PumpEvents(500);
                LuuAnhForm(statForm, Path.Combine(docsDir, "05_canh_bao_ton_kho.png"));

                statForm.Close();
            }
        }

        private static void PumpEvents(int milliseconds)
        {
            int elapsed = 0;
            while (elapsed < milliseconds)
            {
                Application.DoEvents();
                Thread.Sleep(50);
                elapsed += 50;
            }
            Application.DoEvents();
        }

        private static void LuuAnhForm(Form form, string outputPath)
        {
            form.BringToFront();
            form.Activate();
            form.Refresh();
            Application.DoEvents();
            Thread.Sleep(120);
            Application.DoEvents();

            try
            {
                Rectangle bounds = form.Bounds;
                using (Bitmap bmp = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
                    }
                    bmp.Save(outputPath, ImageFormat.Png);
                    return;
                }
            }
            catch
            {
                using (Bitmap bmp = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                    bmp.Save(outputPath, ImageFormat.Png);
                }
            }
        }
    }
}
