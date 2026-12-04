using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly HoaDonDTO _hoaDon;
        private readonly DataTable _dtChiTiet;
        private readonly DateTime _gioKetThucChot;

        private Label lblMaHDVal;
        private Label lblBanVal;
        private Label lblGiaGioVal;
        private Label lblGioBatDauVal;
        private Label lblGioKetThucVal;
        private Label lblThoiLuongThucVal;
        private Label lblSoGioQuyDoiVal;

        private RadioButton rdoBlock15Phut;
        private RadioButton rdoTheoPhut;

        private DataGridView dgvChiTiet;

        private Label lblTienGioVal;
        private Label lblTienDichVuVal;
        private NumericUpDown nudGiamGia;
        private ComboBox cboKhuyenMaiNhanh;
        private Label lblTongCanTraVal;

        private decimal _tienGioTinhToan;
        private decimal _tienDichVuTinhToan;
        private bool _dangCapNhatKhuyenMai;

        public bool DaThanhToanThanhCong { get; private set; }

        public frmThanhToan(HoaDonDTO hoaDon, DataTable dtChiTiet)
        {
            _hoaDon = hoaDon ?? throw new ArgumentNullException(nameof(hoaDon));
            _dtChiTiet = dtChiTiet;
            _gioKetThucChot = DateTime.Now;

            InitializeComponent();
            NapDuLieuBanDau();
        }

        public void ThietLapGiamGiaMau(decimal soTienGiam)
        {
            if (soTienGiam >= nudGiamGia.Minimum && soTienGiam <= nudGiamGia.Maximum)
            {
                nudGiamGia.Value = soTienGiam;
            }
        }

        private void InitializeComponent()
        {
            Text = "Billiards Club - Xác Nhận Tính Tiền & Thanh Toán Hóa Đơn (frmThanhToan)";
            Size = new Size(820, 700);
            MinimumSize = new Size(780, 660);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(244, 246, 249);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(18, 0, 18, 0)
            };
            Label lblTitle = new Label
            {
                Text = "🧾 XÁC NHẬN CHI TIẾT HÓA ĐƠN && THANH TOÁN (SqlTransaction)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblTitle);

            // Footer buttons
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White,
                Padding = new Padding(18, 10, 18, 10)
            };

            Button btnXacNhan = new Button
            {
                Text = "✓ XÁC NHẬN THANH TOÁN && TRẢ BÀN",
                Width = 310,
                Height = 42,
                Dock = DockStyle.Right,
                BackColor = ColorTranslator.FromHtml("#28A745"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += BtnXacNhan_Click;

            Button btnDong = new Button
            {
                Text = "✕ Hủy / Quay lại",
                Width = 150,
                Height = 42,
                Dock = DockStyle.Left,
                BackColor = ColorTranslator.FromHtml("#6C757D"),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) => Close();

            pnlFooter.Controls.Add(btnXacNhan);
            pnlFooter.Controls.Add(btnDong);

            // Body container
            Panel pnlBody = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 12, 16, 12)
            };

            // 1. Thông tin giờ chơi & Quy tắc làm tròn
            GroupBox grpThongTinGio = new GroupBox
            {
                Text = "1. Thông tin Bàn && Quy tắc tính giờ chơi",
                Dock = DockStyle.Top,
                Height = 165,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            TableLayoutPanel tlpInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4,
                Padding = new Padding(10, 6, 10, 4),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            tlpInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 4; i++)
                tlpInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            lblMaHDVal = CreateValLabel(true, Color.FromArgb(27, 54, 93));
            lblBanVal = CreateValLabel(true, ColorTranslator.FromHtml("#DC3545"));
            lblGiaGioVal = CreateValLabel(true, Color.FromArgb(33, 37, 41));
            lblThoiLuongThucVal = CreateValLabel(true, Color.FromArgb(13, 110, 253));
            lblGioBatDauVal = CreateValLabel(false, Color.Black);
            lblGioKetThucVal = CreateValLabel(false, Color.Black);
            lblSoGioQuyDoiVal = CreateValLabel(true, ColorTranslator.FromHtml("#28A745"));

            tlpInfo.Controls.Add(CreateKeyLabel("Mã hóa đơn:"), 0, 0);
            tlpInfo.Controls.Add(lblMaHDVal, 1, 0);
            tlpInfo.Controls.Add(CreateKeyLabel("Bàn thanh toán:"), 2, 0);
            tlpInfo.Controls.Add(lblBanVal, 3, 0);

            tlpInfo.Controls.Add(CreateKeyLabel("Giờ bắt đầu:"), 0, 1);
            tlpInfo.Controls.Add(lblGioBatDauVal, 1, 1);
            tlpInfo.Controls.Add(CreateKeyLabel("Giờ kết thúc:"), 2, 1);
            tlpInfo.Controls.Add(lblGioKetThucVal, 3, 1);

            tlpInfo.Controls.Add(CreateKeyLabel("Đơn giá bàn:"), 0, 2);
            tlpInfo.Controls.Add(lblGiaGioVal, 1, 2);
            tlpInfo.Controls.Add(CreateKeyLabel("Thời lượng thực:"), 2, 2);
            tlpInfo.Controls.Add(lblThoiLuongThucVal, 3, 2);

            Panel pnlMode = new Panel { Dock = DockStyle.Fill };
            rdoBlock15Phut = new RadioButton
            {
                Text = "Block 15 phút (tối thiểu 15p)",
                AutoSize = true,
                Location = new Point(0, 3),
                Checked = true
            };
            rdoTheoPhut = new RadioButton
            {
                Text = "Chính xác từng phút",
                AutoSize = true,
                Location = new Point(205, 3)
            };
            rdoBlock15Phut.CheckedChanged += (s, e) => TinhToanLaiTongTien();
            rdoTheoPhut.CheckedChanged += (s, e) => TinhToanLaiTongTien();
            pnlMode.Controls.Add(rdoBlock15Phut);
            pnlMode.Controls.Add(rdoTheoPhut);

            tlpInfo.Controls.Add(CreateKeyLabel("Quy tắc tính giờ:"), 0, 3);
            tlpInfo.Controls.Add(pnlMode, 1, 3);
            tlpInfo.SetColumnSpan(pnlMode, 2);
            tlpInfo.Controls.Add(lblSoGioQuyDoiVal, 3, 3);

            grpThongTinGio.Controls.Add(tlpInfo);

            // 3. Tổng hợp tài chính (Bottom of body)
            GroupBox grpTongTien = new GroupBox
            {
                Text = "3. Tổng hợp Thanh toán && Khuyến mãi (Giờ vàng / Khách VIP)",
                Dock = DockStyle.Bottom,
                Height = 165,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            TableLayoutPanel tlpMoney = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(16, 6, 16, 6),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular)
            };
            tlpMoney.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpMoney.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpMoney.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpMoney.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpMoney.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpMoney.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTienGioVal = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 54, 93)
            };
            lblTienDichVuVal = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 104, 15)
            };

            Panel pnlDiscountLabel = new Panel { Dock = DockStyle.Fill };
            Label lblDiscountCaption = new Label
            {
                Text = "Giảm giá / Khuyến mãi:",
                AutoSize = true,
                Location = new Point(0, 6)
            };
            cboKhuyenMaiNhanh = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 215,
                Location = new Point(175, 3),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            cboKhuyenMaiNhanh.Items.AddRange(new object[]
            {
                "Tùy chỉnh số tiền (VNĐ)",
                "Không giảm giá (0%)",
                "Giờ vàng giảm 10% tiền giờ",
                "Khách VIP giảm 10% tổng bill",
                "Khách VIP Vàng giảm 15% tổng bill"
            });
            cboKhuyenMaiNhanh.SelectedIndex = 0;
            cboKhuyenMaiNhanh.SelectedIndexChanged += CboKhuyenMaiNhanh_SelectedIndexChanged;
            pnlDiscountLabel.Controls.Add(lblDiscountCaption);
            pnlDiscountLabel.Controls.Add(cboKhuyenMaiNhanh);

            Panel pnlDiscountInput = new Panel { Dock = DockStyle.Fill };
            nudGiamGia = new NumericUpDown
            {
                Width = 170,
                Dock = DockStyle.Right,
                Maximum = 100000000,
                Increment = 5000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            nudGiamGia.ValueChanged += NudGiamGia_ValueChanged;
            pnlDiscountInput.Controls.Add(nudGiamGia);

            Label lblTongTitle = new Label
            {
                Text = "TỔNG TIỀN KHÁCH CẦN TRẢ:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#DC3545")
            };
            lblTongCanTraVal = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 15.5F, FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#DC3545")
            };

            tlpMoney.Controls.Add(CreateKeyLabel("• Tiền giờ chơi bàn Bida:"), 0, 0);
            tlpMoney.Controls.Add(lblTienGioVal, 1, 0);
            tlpMoney.Controls.Add(CreateKeyLabel("• Tiền dịch vụ (đồ uống / đồ ăn / phụ kiện):"), 0, 1);
            tlpMoney.Controls.Add(lblTienDichVuVal, 1, 1);
            tlpMoney.Controls.Add(pnlDiscountLabel, 0, 2);
            tlpMoney.Controls.Add(pnlDiscountInput, 1, 2);
            tlpMoney.Controls.Add(lblTongTitle, 0, 3);
            tlpMoney.Controls.Add(lblTongCanTraVal, 1, 3);

            grpTongTien.Controls.Add(tlpMoney);

            // 2. Chi tiết dịch vụ đã gọi
            GroupBox grpChiTiet = new GroupBox
            {
                Text = "2. Danh sách Dịch vụ gọi thêm (Lưu ý: Nhóm 'Phụ kiện' không trừ tồn kho khi thanh toán)",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            dgvChiTiet = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular)
            };
            dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 54, 93);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            dgvChiTiet.ColumnHeadersHeight = 32;
            dgvChiTiet.RowTemplate.Height = 28;

            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaDV",
                HeaderText = "Mã DV",
                Width = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenDV",
                HeaderText = "Tên dịch vụ / Mặt hàng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoaiDV",
                HeaderText = "Nhóm DV",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "Số lượng",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9.25F, FontStyle.Bold)
                }
            });

            grpChiTiet.Controls.Add(dgvChiTiet);

            Panel spacerTop = new Panel { Dock = DockStyle.Top, Height = 8 };
            Panel spacerBottom = new Panel { Dock = DockStyle.Bottom, Height = 8 };

            pnlBody.Controls.Add(grpChiTiet);
            pnlBody.Controls.Add(spacerBottom);
            pnlBody.Controls.Add(grpTongTien);
            pnlBody.Controls.Add(spacerTop);
            pnlBody.Controls.Add(grpThongTinGio);

            Controls.Add(pnlBody);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
        }

        private static Label CreateKeyLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(73, 80, 87)
            };
        }

        private static Label CreateValLabel(bool bold, Color color)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = color,
                Font = new Font("Segoe UI", 9.5F, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        private void NapDuLieuBanDau()
        {
            string modeConfig = ConfigurationManager.AppSettings["BillingMode"];
            if (string.Equals(modeConfig, "TheoPhut", StringComparison.OrdinalIgnoreCase))
            {
                rdoTheoPhut.Checked = true;
            }
            else
            {
                rdoBlock15Phut.Checked = true;
            }

            lblMaHDVal.Text = $"#HD{_hoaDon.MaHD:D4}";
            lblBanVal.Text = $"{_hoaDon.TenBan} ({_hoaDon.LoaiBan})";
            lblGiaGioVal.Text = $"{_hoaDon.GiaTheoGio:N0} đ / giờ";
            lblGioBatDauVal.Text = _hoaDon.GioBatDau.ToString("dd/MM/yyyy HH:mm:ss");
            lblGioKetThucVal.Text = _gioKetThucChot.ToString("dd/MM/yyyy HH:mm:ss");

            TimeSpan span = _gioKetThucChot - _hoaDon.GioBatDau;
            if (span.TotalSeconds < 0) span = TimeSpan.Zero;
            lblThoiLuongThucVal.Text = $"{(int)span.TotalHours:D2}:{span.Minutes:D2}:{span.Seconds:D2} ({span.TotalMinutes:F1} phút)";

            dgvChiTiet.DataSource = _dtChiTiet;
            _tienDichVuTinhToan = _hoaDonBUS.TinhTongTienDichVuTuDataTable(_dtChiTiet);

            nudGiamGia.Value = _hoaDon.GiamGia;
            TinhToanLaiTongTien();
        }

        private void CboKhuyenMaiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangCapNhatKhuyenMai) return;
            _dangCapNhatKhuyenMai = true;
            try
            {
                decimal tongTam = _tienGioTinhToan + _tienDichVuTinhToan;
                decimal giam = nudGiamGia.Value;
                switch (cboKhuyenMaiNhanh.SelectedIndex)
                {
                    case 1:
                        giam = 0m;
                        break;
                    case 2:
                        giam = Math.Round(_tienGioTinhToan * 0.10m, 0);
                        break;
                    case 3:
                        giam = Math.Round(tongTam * 0.10m, 0);
                        break;
                    case 4:
                        giam = Math.Round(tongTam * 0.15m, 0);
                        break;
                }

                if (giam > nudGiamGia.Maximum) giam = nudGiamGia.Maximum;
                nudGiamGia.Value = giam;
            }
            finally
            {
                _dangCapNhatKhuyenMai = false;
            }
            CapNhatHienThiTongTien();
        }

        private void NudGiamGia_ValueChanged(object sender, EventArgs e)
        {
            if (!_dangCapNhatKhuyenMai && cboKhuyenMaiNhanh.SelectedIndex != 0)
            {
                _dangCapNhatKhuyenMai = true;
                cboKhuyenMaiNhanh.SelectedIndex = 0;
                _dangCapNhatKhuyenMai = false;
            }
            CapNhatHienThiTongTien();
        }

        private void TinhToanLaiTongTien()
        {
            bool block15 = rdoBlock15Phut.Checked;
            decimal soGio = _hoaDonBUS.TinhSoGioQuyDoi(_hoaDon.GioBatDau, _gioKetThucChot, block15);
            _tienGioTinhToan = _hoaDonBUS.TinhTienGioChoi(_hoaDon.GioBatDau, _gioKetThucChot, _hoaDon.GiaTheoGio, block15);

            if (block15)
            {
                int soBlock = (int)Math.Round(soGio / 0.25m);
                lblSoGioQuyDoiVal.Text = $"Quy đổi: {soGio:0.00} giờ ({soBlock} block)";
            }
            else
            {
                lblSoGioQuyDoiVal.Text = $"Quy đổi: {soGio:0.00} giờ";
            }

            decimal maxDiscount = _tienGioTinhToan + _tienDichVuTinhToan;
            nudGiamGia.Maximum = Math.Max(0m, maxDiscount);
            if (nudGiamGia.Value > nudGiamGia.Maximum)
            {
                nudGiamGia.Value = nudGiamGia.Maximum;
            }

            CapNhatHienThiTongTien();
        }

        private void CapNhatHienThiTongTien()
        {
            lblTienGioVal.Text = $"{_tienGioTinhToan:N0} đ";
            lblTienDichVuVal.Text = $"{_tienDichVuTinhToan:N0} đ";
            decimal canTra = Math.Max(0m, _tienGioTinhToan + _tienDichVuTinhToan - nudGiamGia.Value);
            lblTongCanTraVal.Text = $"{canTra:N0} đ";
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            decimal giamGia = nudGiamGia.Value;
            decimal tongCanTra = Math.Max(0m, _tienGioTinhToan + _tienDichVuTinhToan - giamGia);

            DialogResult confirm = MessageBox.Show(
                $"Xác nhận chốt thanh toán cho {_hoaDon.TenBan}?\n\n" +
                $"• Tiền giờ chơi: {_tienGioTinhToan:N0} đ\n" +
                $"• Tiền dịch vụ: {_tienDichVuTinhToan:N0} đ\n" +
                $"• Giảm giá: {giamGia:N0} đ\n" +
                $"• TỔNG KHÁCH CẦN TRẢ: {tongCanTra:N0} đ\n\n" +
                $"Hệ thống sẽ thực thi SqlTransaction cập nhật hóa đơn, trừ tồn kho (ngoại trừ Phụ kiện) và trả bàn về 'Trống'.",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bool ok = _hoaDonBUS.ThanhToanHoaDon(
                    _hoaDon.MaHD,
                    _hoaDon.MaBan,
                    _gioKetThucChot,
                    _tienGioTinhToan,
                    _tienDichVuTinhToan,
                    giamGia);

                if (ok)
                {
                    DaThanhToanThanhCong = true;
                    MessageBox.Show(
                        $"Thanh toán thành công hóa đơn #HD{_hoaDon.MaHD:D4}!\nTổng thực thu: {tongCanTra:N0} đ.\nBàn '{_hoaDon.TenBan}' đã chuyển về trạng thái Trống.",
                        "Hoàn tất giao dịch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giao dịch thanh toán thất bại (đã Rollback an toàn):\n" + ex.Message,
                    "Lỗi giao dịch SqlTransaction",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
