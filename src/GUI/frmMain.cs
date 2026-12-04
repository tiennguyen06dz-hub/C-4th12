using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmMain : Form
    {
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();

        private static readonly Color ColorTrong = ColorTranslator.FromHtml("#28A745");
        private static readonly Color ColorDangChoi = ColorTranslator.FromHtml("#DC3545");
        private static readonly Color ColorBaoTri = ColorTranslator.FromHtml("#6C757D");

        private List<BanBidaDTO> _danhSachBan = new List<BanBidaDTO>();
        private List<MenuDichVuDTO> _danhSachMenu = new List<MenuDichVuDTO>();
        private readonly Dictionary<int, Button> _mapButtonBan = new Dictionary<int, Button>();

        private BanBidaDTO _banDangChon;
        private HoaDonDTO _hoaDonDangMo;
        private DataTable _dtChiTietHienTai;

        // UI Controls
        private Label lblClockHeader;
        private ComboBox cboLocLoaiBan;
        private ComboBox cboLocTrangThai;
        private Label lblThongKeTrangThai;
        private FlowLayoutPanel flpSoDoBan;

        // Right panel controls
        private Label lblTenBanChon;
        private Label lblBadgeTrangThai;
        private Label lblLoaiVaGiaBan;
        private Label lblGioBatDau;
        private Label lblThoiGianDaChoi;
        private Label lblMaHoaDonMo;

        private Button btnMoBan;
        private Button btnBaoTri;
        private ComboBox cboBanChuyenDen;
        private Button btnChuyenBan;

        private GroupBox grpGoiDichVu;
        private ComboBox cboLocNhomDV;
        private ComboBox cboMenuDichVu;
        private NumericUpDown nudSoLuongGoi;
        private Button btnThemMon;
        private Button btnGiamSL;
        private Button btnXoaMon;
        private DataGridView dgvChiTietDichVu;

        private Label lblTamTinhGio;
        private Label lblTamTinhDichVu;
        private Label lblTongTamTinh;
        private Button btnThanhToan;

        private Timer tmrDemGio;

        public frmMain()
        {
            InitializeComponent();
            KhoiTaoDuLieu();
        }

        public void ChonBanTheoTrangThaiUuTien(string trangThai)
        {
            BanBidaDTO target = _danhSachBan.FirstOrDefault(b =>
                string.Equals(b.TrangThai, trangThai, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                ChonBan(target.MaBan);
            }
        }

        public frmThanhToan TaoFormThanhToanChoBanDangChon()
        {
            if (_banDangChon == null || _hoaDonDangMo == null)
                return null;
            return new frmThanhToan(_hoaDonDangMo, _dtChiTietHienTai);
        }

        private void InitializeComponent()
        {
            Text = "Billiards Club Management System - Sơ Đồ Bàn Trực Quan & Phục Vụ (frmMain)";
            Size = new Size(1380, 830);
            MinimumSize = new Size(1220, 740);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 243, 247);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // 1. Header Bar
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(23, 45, 77),
                Padding = new Padding(18, 8, 18, 8)
            };

            Panel pnlTitleLeft = new Panel { Dock = DockStyle.Left, Width = 640 };
            Label lblAppTitle = new Label
            {
                Text = "🎱 BILLIARDS CLUB MANAGEMENT SYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(0, 2)
            };
            lblClockHeader = new Label
            {
                Text = "Hệ thống Quản lý Sơ đồ Bàn Bida & Dịch vụ Giải trí theo thời gian thực",
                ForeColor = Color.FromArgb(186, 210, 240),
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(2, 30)
            };
            pnlTitleLeft.Controls.Add(lblAppTitle);
            pnlTitleLeft.Controls.Add(lblClockHeader);

            FlowLayoutPanel flpNavRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Width = 560,
                Padding = new Padding(0, 5, 0, 0)
            };

            Button btnMoThongKe = CreateNavButton("📊 Báo Cáo && Thống Kê", "#198754", 195);
            btnMoThongKe.Click += (s, e) =>
            {
                using (var f = new frmStatistics())
                {
                    f.ShowDialog(this);
                }
            };

            Button btnMoQuanLyMenu = CreateNavButton("🍹 Quản Lý Menu && Kho", "#0D6EFD", 195);
            btnMoQuanLyMenu.Click += (s, e) =>
            {
                using (var f = new frmQuanLyMenu())
                {
                    f.ShowDialog(this);
                    if (f.CoThayDoiDuLieu)
                    {
                        TaiDanhSachMenu();
                        TaiSoDoBan(_banDangChon?.MaBan);
                    }
                }
            };

            Button btnRefresh = CreateNavButton("🔄 Làm Mới", "#495057", 125);
            btnRefresh.Click += (s, e) =>
            {
                TaiDanhSachMenu();
                TaiSoDoBan(_banDangChon?.MaBan);
            };

            flpNavRight.Controls.Add(btnMoThongKe);
            flpNavRight.Controls.Add(btnMoQuanLyMenu);
            flpNavRight.Controls.Add(btnRefresh);

            pnlHeader.Controls.Add(flpNavRight);
            pnlHeader.Controls.Add(pnlTitleLeft);

            // 2. Right Service & Checkout Panel
            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 548,
                BackColor = Color.White,
                Padding = new Padding(14, 12, 14, 12)
            };

            // 2A. Thông tin bàn đang chọn & Mở / Chuyển bàn
            GroupBox grpBanInfo = new GroupBox
            {
                Text = "1. Thông Tin Bàn Đang Chọn && Điều Khiển Mở / Chuyển Bàn",
                Dock = DockStyle.Top,
                Height = 198,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 77)
            };

            Panel pnlBanContent = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 6, 10, 6),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.Black
            };

            lblTenBanChon = new Label
            {
                Text = "Chưa chọn bàn",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 77),
                Location = new Point(10, 4),
                AutoSize = true
            };

            lblBadgeTrangThai = new Label
            {
                Text = "TRỐNG",
                BackColor = ColorTrong,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(105, 25),
                Location = new Point(395, 5)
            };

            lblLoaiVaGiaBan = new Label
            {
                Text = "Loại bàn: --- | Đơn giá: 0 đ/giờ",
                Location = new Point(10, 34),
                AutoSize = true,
                ForeColor = Color.FromArgb(73, 80, 87)
            };

            lblMaHoaDonMo = new Label
            {
                Text = "Hóa đơn: ---",
                Location = new Point(340, 34),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 110, 253)
            };

            lblGioBatDau = new Label
            {
                Text = "Giờ mở bàn: ---",
                Location = new Point(10, 58),
                AutoSize = true
            };

            lblThoiGianDaChoi = new Label
            {
                Text = "Thời gian chơi: 00:00:00",
                Location = new Point(275, 56),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = ColorDangChoi
            };

            btnMoBan = CreateActionButton("▶ MỞ BÀN CHƠI MỚI", new Point(10, 86), 245, 36, "#28A745");
            btnMoBan.Click += BtnMoBan_Click;

            btnBaoTri = CreateActionButton("🔧 Chuyển Bảo Trì / Mở Lại", new Point(263, 86), 240, 36, "#6C757D");
            btnBaoTri.Click += BtnBaoTri_Click;

            Label lblChuyenSang = new Label
            {
                Text = "Chuyển sang bàn trống:",
                Location = new Point(10, 136),
                AutoSize = true
            };
            cboBanChuyenDen = new ComboBox
            {
                Location = new Point(165, 132),
                Width = 190,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            btnChuyenBan = CreateActionButton("⇄ Chuyển Bàn", new Point(362, 129), 141, 32, "#FD7E14");
            btnChuyenBan.Click += BtnChuyenBan_Click;

            pnlBanContent.Controls.AddRange(new Control[]
            {
                lblTenBanChon, lblBadgeTrangThai, lblLoaiVaGiaBan, lblMaHoaDonMo,
                lblGioBatDau, lblThoiGianDaChoi, btnMoBan, btnBaoTri,
                lblChuyenSang, cboBanChuyenDen, btnChuyenBan
            });
            grpBanInfo.Controls.Add(pnlBanContent);

            // 2C. Tạm tính & Thanh toán (Bottom of Right Panel)
            Panel pnlCheckoutBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 138,
                BackColor = Color.FromArgb(248, 249, 252),
                Padding = new Padding(12, 8, 12, 10)
            };

            lblTamTinhGio = new Label
            {
                Text = "• Tiền giờ tạm tính (Block 15 phút): 0 đ",
                Location = new Point(12, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(33, 37, 41)
            };
            lblTamTinhDichVu = new Label
            {
                Text = "• Tiền dịch vụ && phụ kiện: 0 đ",
                Location = new Point(12, 31),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.FromArgb(33, 37, 41)
            };
            lblTongTamTinh = new Label
            {
                Text = "TỔNG TẠM TÍNH: 0 đ",
                Location = new Point(12, 55),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = ColorDangChoi
            };

            btnThanhToan = CreateActionButton("💳 TÍNH TIỀN && THANH TOÁN HÓA ĐƠN (SqlTransaction)", new Point(12, 86), 495, 42, "#DC3545");
            btnThanhToan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThanhToan.Click += BtnThanhToan_Click;

            pnlCheckoutBottom.Controls.AddRange(new Control[]
            {
                lblTamTinhGio, lblTamTinhDichVu, lblTongTamTinh, btnThanhToan
            });

            // 2B. Gọi Đồ Uống / Thuê Phụ Kiện (Disconnected Model)
            grpGoiDichVu = new GroupBox
            {
                Text = "2. Gọi Đồ Uống / Đồ Ăn / Phụ Kiện (SqlDataAdapter + DataTable)",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(23, 45, 77),
                Padding = new Padding(10, 8, 10, 8)
            };

            Panel pnlOrderControls = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular),
                ForeColor = Color.Black
            };

            cboLocNhomDV = new ComboBox
            {
                Location = new Point(0, 4),
                Width = 108,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLocNhomDV.Items.AddRange(new object[] { "Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLocNhomDV.SelectedIndex = 0;
            cboLocNhomDV.SelectedIndexChanged += (s, e) => CapNhatComboMenuTheoNhom();

            cboMenuDichVu = new ComboBox
            {
                Location = new Point(114, 4),
                Width = 285,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblSL = new Label { Text = "SL:", Location = new Point(405, 8), AutoSize = true };
            nudSoLuongGoi = new NumericUpDown
            {
                Location = new Point(433, 4),
                Width = 64,
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                TextAlign = HorizontalAlignment.Center
            };

            btnThemMon = CreateActionButton("+ Thêm Món", new Point(0, 39), 178, 34, "#0D6EFD");
            btnThemMon.Click += BtnThemMon_Click;

            btnGiamSL = CreateActionButton("- Giảm 1 SL", new Point(185, 39), 150, 34, "#E0A800");
            btnGiamSL.Click += BtnGiamSL_Click;

            btnXoaMon = CreateActionButton("✕ Xóa Món", new Point(342, 39), 155, 34, "#DC3545");
            btnXoaMon.Click += BtnXoaMon_Click;

            pnlOrderControls.Controls.AddRange(new Control[]
            {
                cboLocNhomDV, cboMenuDichVu, lblSL, nudSoLuongGoi,
                btnThemMon, btnGiamSL, btnXoaMon
            });

            // DataGridView (AutoGenerateColumns = false theo yêu cầu bắt buộc Mục 2.2)
            dgvChiTietDichVu = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular)
            };
            dgvChiTietDichVu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 45, 77);
            dgvChiTietDichVu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTietDichVu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvChiTietDichVu.ColumnHeadersHeight = 32;
            dgvChiTietDichVu.RowTemplate.Height = 28;

            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMaDV",
                DataPropertyName = "MaDV",
                HeaderText = "Mã",
                Width = 48,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colTenDV",
                DataPropertyName = "TenDV",
                HeaderText = "Tên dịch vụ / Đồ uống",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLoaiDV",
                DataPropertyName = "LoaiDV",
                HeaderText = "Nhóm",
                Width = 78,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoLuong",
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                Width = 48,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 9.25F, FontStyle.Bold) }
            });
            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDonGia",
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                Width = 82,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvChiTietDichVu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThanhTien",
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 35, 24)
                }
            });

            grpGoiDichVu.Controls.Add(dgvChiTietDichVu);
            grpGoiDichVu.Controls.Add(pnlOrderControls);

            pnlRight.Controls.Add(grpGoiDichVu);
            pnlRight.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            pnlRight.Controls.Add(pnlCheckoutBottom);
            pnlRight.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            pnlRight.Controls.Add(grpBanInfo);

            // 3. Left Center Area: Filter + Visual Table Grid (FlowLayoutPanel)
            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12, 12, 8, 12)
            };

            Panel pnlFilterBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(12, 10, 12, 10)
            };

            Label lblLocLoai = new Label { Text = "Loại bàn:", Location = new Point(12, 15), AutoSize = true };
            cboLocLoaiBan = new ComboBox
            {
                Location = new Point(78, 11),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLocLoaiBan.Items.AddRange(new object[] { "Tất cả loại bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLocLoaiBan.SelectedIndex = 0;
            cboLocLoaiBan.SelectedIndexChanged += (s, e) => RenderSoDoBan();

            Label lblLocTT = new Label { Text = "Trạng thái:", Location = new Point(232, 15), AutoSize = true };
            cboLocTrangThai = new ComboBox
            {
                Location = new Point(308, 11),
                Width = 135,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Trống", "Đang chơi", "Bảo trì" });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => RenderSoDoBan();

            lblThongKeTrangThai = new Label
            {
                Text = "● Trống: 0   |   ● Đang chơi: 0   |   ● Bảo trì: 0",
                Dock = DockStyle.Right,
                AutoSize = false,
                Width = 330,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41)
            };

            pnlFilterBar.Controls.AddRange(new Control[] { lblLocLoai, cboLocLoaiBan, lblLocTT, cboLocTrangThai, lblThongKeTrangThai });

            flpSoDoBan = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(12)
            };

            pnlLeft.Controls.Add(flpSoDoBan);
            pnlLeft.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            pnlLeft.Controls.Add(pnlFilterBar);

            Controls.Add(pnlLeft);
            Controls.Add(pnlRight);
            Controls.Add(pnlHeader);

            // Timer đếm giờ theo thời gian thực (1000ms)
            tmrDemGio = new Timer { Interval = 1000 };
            tmrDemGio.Tick += TmrDemGio_Tick;
            tmrDemGio.Start();
        }

        private static Button CreateNavButton(string text, string hexColor, int width)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                Margin = new Padding(8, 0, 0, 0),
                BackColor = ColorTranslator.FromHtml(hexColor),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button CreateActionButton(string text, Point location, int width, int height, string hexColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, height),
                BackColor = ColorTranslator.FromHtml(hexColor),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void KhoiTaoDuLieu()
        {
            try
            {
                TaiDanhSachMenu();
                TaiSoDoBan(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối CSDL BilliardsDB.\nVui lòng chạy file Database/ScriptDB.sql trên SQL Server và kiểm tra App.config.\n\nChi tiết: " + ex.Message,
                    "Lỗi kết nối Cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void TaiDanhSachMenu()
        {
            _danhSachMenu = _menuBUS.LayDanhSachDichVu();
            CapNhatComboMenuTheoNhom();
        }

        private void CapNhatComboMenuTheoNhom()
        {
            int? selectedMaDV = (cboMenuDichVu.SelectedItem as MenuDichVuDTO)?.MaDV;
            string nhom = cboLocNhomDV.SelectedItem?.ToString() ?? "Tất cả";

            List<MenuDichVuDTO> filtered = _danhSachMenu;
            if (nhom != "Tất cả")
            {
                filtered = _danhSachMenu
                    .Where(m => string.Equals(m.LoaiDV, nhom, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            cboMenuDichVu.DataSource = null;
            cboMenuDichVu.DataSource = filtered;
            cboMenuDichVu.DisplayMember = "HienThiMenu";
            cboMenuDichVu.ValueMember = "MaDV";

            if (selectedMaDV.HasValue)
            {
                MenuDichVuDTO match = filtered.FirstOrDefault(x => x.MaDV == selectedMaDV.Value);
                if (match != null) cboMenuDichVu.SelectedItem = match;
            }
        }

        private void TaiSoDoBan(int? maBanUuTienChon)
        {
            _danhSachBan = _banBUS.LayDanhSachBan();
            CapNhatThongKeSoLuongBan();
            NapComboBanTrongChuyenDen();
            RenderSoDoBan();

            if (maBanUuTienChon.HasValue && _danhSachBan.Any(b => b.MaBan == maBanUuTienChon.Value))
            {
                ChonBan(maBanUuTienChon.Value);
            }
            else if (_danhSachBan.Count > 0)
            {
                BanBidaDTO defaultBan = _danhSachBan.FirstOrDefault(b => b.TrangThai == "Đang chơi") ?? _danhSachBan[0];
                ChonBan(defaultBan.MaBan);
            }
        }

        private void CapNhatThongKeSoLuongBan()
        {
            int soTrong = _danhSachBan.Count(b => b.TrangThai == "Trống");
            int soDangChoi = _danhSachBan.Count(b => b.TrangThai == "Đang chơi");
            int soBaoTri = _danhSachBan.Count(b => b.TrangThai == "Bảo trì");
            lblThongKeTrangThai.Text = $"🟢 Trống: {soTrong}   |   🔴 Đang chơi: {soDangChoi}   |   ⚪ Bảo trì: {soBaoTri}";
        }

        private void NapComboBanTrongChuyenDen()
        {
            var dsTrong = _danhSachBan
                .Where(b => b.TrangThai == "Trống")
                .ToList();
            cboBanChuyenDen.DataSource = null;
            cboBanChuyenDen.DataSource = dsTrong;
            cboBanChuyenDen.DisplayMember = "TenBan";
            cboBanChuyenDen.ValueMember = "MaBan";
        }

        /// <summary>
        /// Sinh Control động (Mục 2.1): Đọc danh sách từ bảng BanBida và tự động sinh Button đưa vào FlowLayoutPanel.
        /// </summary>
        private void RenderSoDoBan()
        {
            string loaiFilter = cboLocLoaiBan.SelectedItem?.ToString() ?? "Tất cả loại bàn";
            string statusFilter = cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";

            IEnumerable<BanBidaDTO> query = _danhSachBan;
            if (loaiFilter != "Tất cả loại bàn")
                query = query.Where(b => b.LoaiBan == loaiFilter);
            if (statusFilter != "Tất cả")
                query = query.Where(b => b.TrangThai == statusFilter);

            flpSoDoBan.SuspendLayout();
            flpSoDoBan.Controls.Clear();
            _mapButtonBan.Clear();

            foreach (BanBidaDTO ban in query)
            {
                Button btn = new Button
                {
                    Width = 176,
                    Height = 152,
                    Margin = new Padding(7),
                    Tag = ban,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                ApDungGiaoDienNutBan(btn, ban, _banDangChon != null && _banDangChon.MaBan == ban.MaBan);
                btn.Click += (s, e) => ChonBan(ban.MaBan);

                _mapButtonBan[ban.MaBan] = btn;
                flpSoDoBan.Controls.Add(btn);
            }

            flpSoDoBan.ResumeLayout();
        }

        private void ApDungGiaoDienNutBan(Button btn, BanBidaDTO ban, bool dangChon)
        {
            if (ban.TrangThai == "Trống")
                btn.BackColor = ColorTrong;
            else if (ban.TrangThai == "Đang chơi")
                btn.BackColor = ColorDangChoi;
            else
                btn.BackColor = ColorBaoTri;

            btn.FlatAppearance.BorderSize = dangChon ? 4 : 1;
            btn.FlatAppearance.BorderColor = dangChon ? Color.FromArgb(255, 215, 0) : Color.White;
            btn.Text = TaoNoiDungHienThiNutBan(ban);
        }

        private static string TaoNoiDungHienThiNutBan(BanBidaDTO ban)
        {
            string header = $"{ban.TenBan.ToUpper()}\n[{ban.LoaiBan}]\n{ban.GiaTheoGio:N0} đ/h";
            if (ban.TrangThai == "Đang chơi" && ban.GioBatDauHienTai.HasValue)
            {
                TimeSpan elapsed = DateTime.Now - ban.GioBatDauHienTai.Value;
                if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
                string timeText = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
                return $"{header}\n⏱ {timeText}\nDV: {ban.TienDichVuTamTinh:N0}đ";
            }
            if (ban.TrangThai == "Bảo trì")
            {
                return $"{header}\n\n🔧 ĐANG BẢO TRÌ";
            }
            return $"{header}\n\n✓ BÀN TRỐNG";
        }

        private void ChonBan(int maBan)
        {
            _banDangChon = _danhSachBan.FirstOrDefault(b => b.MaBan == maBan);
            foreach (var kv in _mapButtonBan)
            {
                if (kv.Value.Tag is BanBidaDTO b)
                {
                    ApDungGiaoDienNutBan(kv.Value, b, b.MaBan == maBan);
                }
            }

            if (_banDangChon == null)
                return;

            lblTenBanChon.Text = _banDangChon.TenBan.ToUpper();
            lblLoaiVaGiaBan.Text = $"Loại bàn: {_banDangChon.LoaiBan}   |   Đơn giá: {_banDangChon.GiaTheoGio:N0} đ/giờ";
            lblBadgeTrangThai.Text = _banDangChon.TrangThai.ToUpper();

            if (_banDangChon.TrangThai == "Trống")
            {
                lblBadgeTrangThai.BackColor = ColorTrong;
                _hoaDonDangMo = null;
                _dtChiTietHienTai = null;
                dgvChiTietDichVu.DataSource = null;

                lblMaHoaDonMo.Text = "Hóa đơn: Chưa mở";
                lblGioBatDau.Text = "Giờ mở bàn: ---";
                lblThoiGianDaChoi.Text = "Thời gian chơi: 00:00:00";

                btnMoBan.Enabled = true;
                btnMoBan.BackColor = ColorTrong;
                btnBaoTri.Enabled = true;
                btnBaoTri.Text = "🔧 Đưa Vào Bảo Trì";

                cboBanChuyenDen.Enabled = false;
                btnChuyenBan.Enabled = false;
                grpGoiDichVu.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThanhToan.BackColor = Color.FromArgb(173, 181, 189);

                lblTamTinhGio.Text = "• Tiền giờ tạm tính (Block 15 phút): 0 đ";
                lblTamTinhDichVu.Text = "• Tiền dịch vụ && phụ kiện: 0 đ";
                lblTongTamTinh.Text = "TỔNG TẠM TÍNH: 0 đ";
            }
            else if (_banDangChon.TrangThai == "Bảo trì")
            {
                lblBadgeTrangThai.BackColor = ColorBaoTri;
                _hoaDonDangMo = null;
                _dtChiTietHienTai = null;
                dgvChiTietDichVu.DataSource = null;

                lblMaHoaDonMo.Text = "Hóa đơn: Đang bảo trì";
                lblGioBatDau.Text = "Giờ mở bàn: ---";
                lblThoiGianDaChoi.Text = "Bàn tạm ngưng phục vụ";

                // Vô hiệu hóa thao tác mở bàn khi Bảo trì (Mục 2.1)
                btnMoBan.Enabled = false;
                btnMoBan.BackColor = Color.FromArgb(173, 181, 189);
                btnBaoTri.Enabled = true;
                btnBaoTri.Text = "✓ Hoàn Tất Bảo Trì";

                cboBanChuyenDen.Enabled = false;
                btnChuyenBan.Enabled = false;
                grpGoiDichVu.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThanhToan.BackColor = Color.FromArgb(173, 181, 189);

                lblTamTinhGio.Text = "• Tiền giờ tạm tính (Block 15 phút): 0 đ";
                lblTamTinhDichVu.Text = "• Tiền dịch vụ && phụ kiện: 0 đ";
                lblTongTamTinh.Text = "TỔNG TẠM TÍNH: 0 đ";
            }
            else // Đang chơi
            {
                lblBadgeTrangThai.BackColor = ColorDangChoi;
                _hoaDonDangMo = _hoaDonBUS.LayHoaDonDangMoTheoBan(_banDangChon.MaBan);

                btnMoBan.Enabled = false;
                btnMoBan.BackColor = Color.FromArgb(173, 181, 189);
                btnBaoTri.Enabled = false;
                btnBaoTri.Text = "🔧 Đang Có Khách";

                bool coBanTrong = cboBanChuyenDen.Items.Count > 0;
                cboBanChuyenDen.Enabled = coBanTrong;
                btnChuyenBan.Enabled = coBanTrong;

                grpGoiDichVu.Enabled = _hoaDonDangMo != null;
                btnThanhToan.Enabled = _hoaDonDangMo != null;
                btnThanhToan.BackColor = ColorDangChoi;

                if (_hoaDonDangMo != null)
                {
                    lblMaHoaDonMo.Text = $"Hóa đơn: #HD{_hoaDonDangMo.MaHD:D4}";
                    lblGioBatDau.Text = $"Giờ mở bàn: {_hoaDonDangMo.GioBatDau:HH:mm:ss dd/MM/yyyy}";

                    // Nạp DataTable qua SqlDataAdapter (Disconnected Model - Mục 2.2)
                    _dtChiTietHienTai = _hoaDonBUS.LayChiTietHoaDonDataTable(_hoaDonDangMo.MaHD);
                    dgvChiTietDichVu.DataSource = _dtChiTietHienTai;
                    CapNhatTamTinhBanDangChon();
                }
            }
        }

        private void TmrDemGio_Tick(object sender, EventArgs e)
        {
            lblClockHeader.Text = $"Thời gian hệ thống: {DateTime.Now:dd/MM/yyyy HH:mm:ss}  |  Đếm giờ && tính tiền tự động theo thời gian thực";

            foreach (var kv in _mapButtonBan)
            {
                if (kv.Value.Tag is BanBidaDTO ban && ban.TrangThai == "Đang chơi")
                {
                    kv.Value.Text = TaoNoiDungHienThiNutBan(ban);
                }
            }

            if (_banDangChon != null && _banDangChon.TrangThai == "Đang chơi" && _hoaDonDangMo != null)
            {
                CapNhatTamTinhBanDangChon();
            }
        }

        private void CapNhatTamTinhBanDangChon()
        {
            if (_hoaDonDangMo == null || _banDangChon == null) return;

            DateTime now = DateTime.Now;
            TimeSpan elapsed = now - _hoaDonDangMo.GioBatDau;
            if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;

            lblThoiGianDaChoi.Text = $"Thời gian chơi: {(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";

            decimal soGio = _hoaDonBUS.TinhSoGioQuyDoi(_hoaDonDangMo.GioBatDau, now, true);
            decimal tienGio = _hoaDonBUS.TinhTienGioChoi(_hoaDonDangMo.GioBatDau, now, _banDangChon.GiaTheoGio, true);
            decimal tienDV = _hoaDonBUS.TinhTongTienDichVuTuDataTable(_dtChiTietHienTai);

            _banDangChon.TienDichVuTamTinh = tienDV;
            lblTamTinhGio.Text = $"• Tiền giờ tạm tính ({soGio:0.00} giờ - Block 15p): {tienGio:N0} đ";
            lblTamTinhDichVu.Text = $"• Tiền dịch vụ && phụ kiện: {tienDV:N0} đ";
            lblTongTamTinh.Text = $"TỔNG TẠM TÍNH: {(tienGio + tienDV):N0} đ";
        }

        private void BtnMoBan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _banDangChon.TrangThai != "Trống")
                return;

            try
            {
                int maHD = _hoaDonBUS.MoBan(_banDangChon.MaBan);
                TaiSoDoBan(_banDangChon.MaBan);
                MessageBox.Show(
                    $"Đã mở '{_banDangChon.TenBan}' thành công!\nMã hóa đơn: #HD{maHD:D4}\nGiờ bắt đầu: {DateTime.Now:HH:mm:ss}",
                    "Mở bàn thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBaoTri_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null) return;
            try
            {
                if (_banBUS.ChuyenDoiBaoTri(_banDangChon.MaBan))
                {
                    TaiSoDoBan(_banDangChon.MaBan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnChuyenBan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _hoaDonDangMo == null) return;
            if (!(cboBanChuyenDen.SelectedItem is BanBidaDTO banDich))
            {
                MessageBox.Show("Hiện không có bàn trống nào để chuyển đến.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ans = MessageBox.Show(
                $"Chuyển toàn bộ hóa đơn #HD{_hoaDonDangMo.MaHD:D4} từ '{_banDangChon.TenBan}' sang '{banDich.TenBan}'?",
                "Xác nhận chuyển bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ans != DialogResult.Yes) return;

            try
            {
                if (_hoaDonBUS.ChuyenBan(_hoaDonDangMo.MaHD, _banDangChon.MaBan, banDich.MaBan))
                {
                    TaiSoDoBan(banDich.MaBan);
                    MessageBox.Show(
                        $"Đã chuyển khách sang '{banDich.TenBan}' thành công!",
                        "Chuyển bàn hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThemMon_Click(object sender, EventArgs e)
        {
            if (_hoaDonDangMo == null || _dtChiTietHienTai == null) return;
            if (!(cboMenuDichVu.SelectedItem is MenuDichVuDTO dvChon))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ / đồ uống từ thực đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int soLuong = (int)nudSoLuongGoi.Value;
                _hoaDonBUS.ThemMonVaoHoaDon(_hoaDonDangMo.MaHD, _dtChiTietHienTai, dvChon.MaDV, soLuong);
                nudSoLuongGoi.Value = 1;
                CapNhatTamTinhBanDangChon();

                if (_mapButtonBan.TryGetValue(_banDangChon.MaBan, out Button btn))
                {
                    btn.Text = TaoNoiDungHienThiNutBan(_banDangChon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo tồn kho / Gọi món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnGiamSL_Click(object sender, EventArgs e)
        {
            if (_hoaDonDangMo == null || _dtChiTietHienTai == null) return;
            if (dgvChiTietDichVu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng món trên bảng chi tiết cần giảm số lượng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int maDV = Convert.ToInt32(dgvChiTietDichVu.CurrentRow.Cells["colMaDV"].Value);
                _hoaDonBUS.GiamSoLuongMon(_hoaDonDangMo.MaHD, _dtChiTietHienTai, maDV, 1);
                CapNhatTamTinhBanDangChon();

                if (_mapButtonBan.TryGetValue(_banDangChon.MaBan, out Button btn))
                {
                    btn.Text = TaoNoiDungHienThiNutBan(_banDangChon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaMon_Click(object sender, EventArgs e)
        {
            if (_hoaDonDangMo == null || _dtChiTietHienTai == null) return;
            if (dgvChiTietDichVu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món trên bảng chi tiết cần xóa khỏi hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maDV = Convert.ToInt32(dgvChiTietDichVu.CurrentRow.Cells["colMaDV"].Value);
            string tenDV = dgvChiTietDichVu.CurrentRow.Cells["colTenDV"].Value?.ToString();

            if (MessageBox.Show($"Hủy gọi món '{tenDV}' khỏi hóa đơn hiện tại?", "Xác nhận hủy món", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _hoaDonBUS.XoaMonKhoiHoaDon(_hoaDonDangMo.MaHD, _dtChiTietHienTai, maDV);
                CapNhatTamTinhBanDangChon();

                if (_mapButtonBan.TryGetValue(_banDangChon.MaBan, out Button btn))
                {
                    btn.Text = TaoNoiDungHienThiNutBan(_banDangChon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _hoaDonDangMo == null) return;

            // Làm mới thông tin hóa đơn trước khi mở hộp thoại xác nhận
            _hoaDonDangMo = _hoaDonBUS.LayHoaDonDangMoTheoBan(_banDangChon.MaBan);
            if (_hoaDonDangMo == null) return;

            using (var frm = new frmThanhToan(_hoaDonDangMo, _dtChiTietHienTai))
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.DaThanhToanThanhCong)
                {
                    TaiDanhSachMenu();
                    TaiSoDoBan(_banDangChon.MaBan);
                }
            }
        }
    }
}
