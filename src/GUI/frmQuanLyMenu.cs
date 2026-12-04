using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();

        // Controls Tab Menu
        private DataGridView dgvMenu;
        private TextBox txtMaDV;
        private TextBox txtTenDV;
        private ComboBox cboLoaiDV;
        private NumericUpDown nudDonGia;
        private NumericUpDown nudTonKho;
        private NumericUpDown nudNhapThem;
        private TextBox txtTimKiemMenu;
        private ComboBox cboLocLoaiMenu;

        // Controls Tab Bàn Bida
        private DataGridView dgvBan;
        private TextBox txtMaBan;
        private TextBox txtTenBan;
        private ComboBox cboLoaiBan;
        private NumericUpDown nudGiaTheoGio;
        private ComboBox cboTrangThaiBan;

        public bool CoThayDoiDuLieu { get; private set; }

        public frmQuanLyMenu()
        {
            InitializeComponent();
            TaiDanhSachMenu();
            TaiDanhSachBan();
        }

        private void InitializeComponent()
        {
            Text = "Billiards Club - Quản Lý Menu Dịch Vụ, Kho Hàng & Danh Mục Bàn (frmQuanLyMenu)";
            Size = new Size(1120, 690);
            MinimumSize = new Size(1020, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(244, 246, 249);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(27, 54, 93),
                Padding = new Padding(18, 0, 18, 0)
            };
            Label lblHeader = new Label
            {
                Text = "📦 QUẢN LÝ MENU DỊCH VỤ, NHẬP KHO && DANH MỤC BÀN BIDA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblHeader);

            TabControl tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6),
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold)
            };

            TabPage tabMenu = new TabPage("1. Thực Đơn Dịch Vụ & Tồn Kho (MenuDichVu)")
            {
                BackColor = Color.FromArgb(244, 246, 249),
                Padding = new Padding(10)
            };
            XayDungTabMenu(tabMenu);

            TabPage tabBan = new TabPage("2. Danh Mục Bàn Bida (BanBida)")
            {
                BackColor = Color.FromArgb(244, 246, 249),
                Padding = new Padding(10)
            };
            XayDungTabBan(tabBan);

            tabMain.TabPages.Add(tabMenu);
            tabMain.TabPages.Add(tabBan);

            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
        }

        private void XayDungTabMenu(TabPage page)
        {
            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 360,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            Label lblFormTitle = new Label
            {
                Text = "THÔNG TIN DỊCH VỤ / MẶT HÀNG",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 54, 93)
            };

            Panel pnlFields = new Panel { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Regular) };

            int y = 8;
            pnlFields.Controls.Add(CreateLabel("Mã dịch vụ:", 0, y));
            txtMaDV = new TextBox { Location = new Point(115, y - 2), Width = 210, ReadOnly = true, BackColor = Color.FromArgb(233, 236, 239) };
            pnlFields.Controls.Add(txtMaDV);

            y += 38;
            pnlFields.Controls.Add(CreateLabel("Tên dịch vụ:", 0, y));
            txtTenDV = new TextBox { Location = new Point(115, y - 2), Width = 210 };
            pnlFields.Controls.Add(txtTenDV);

            y += 38;
            pnlFields.Controls.Add(CreateLabel("Nhóm hàng:", 0, y));
            cboLoaiDV = new ComboBox { Location = new Point(115, y - 2), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.SelectedIndex = 0;
            pnlFields.Controls.Add(cboLoaiDV);

            y += 38;
            pnlFields.Controls.Add(CreateLabel("Đơn giá (VNĐ):", 0, y));
            nudDonGia = new NumericUpDown
            {
                Location = new Point(115, y - 2),
                Width = 210,
                Maximum = 10000000,
                Increment = 5000,
                ThousandsSeparator = true
            };
            pnlFields.Controls.Add(nudDonGia);

            y += 38;
            pnlFields.Controls.Add(CreateLabel("Tồn kho:", 0, y));
            nudTonKho = new NumericUpDown
            {
                Location = new Point(115, y - 2),
                Width = 210,
                Maximum = 100000
            };
            pnlFields.Controls.Add(nudTonKho);

            y += 46;
            Button btnThem = CreateActionButton("+ Thêm mới", new Point(0, y), 104, "#28A745");
            btnThem.Click += BtnThemMenu_Click;
            Button btnSua = CreateActionButton("✎ Cập nhật", new Point(110, y), 104, "#0D6EFD");
            btnSua.Click += BtnSuaMenu_Click;
            Button btnXoa = CreateActionButton("✕ Xóa", new Point(220, y), 105, "#DC3545");
            btnXoa.Click += BtnXoaMenu_Click;
            pnlFields.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa });

            y += 44;
            Button btnLamMoiForm = CreateActionButton("Làm trống ô nhập", new Point(0, y), 325, "#6C757D");
            btnLamMoiForm.Click += (s, e) => XoaTrangFormMenu();
            pnlFields.Controls.Add(btnLamMoiForm);

            y += 54;
            GroupBox grpNhapKho = new GroupBox
            {
                Text = "Nhập thêm hàng vào kho nhanh",
                Location = new Point(0, y),
                Size = new Size(325, 95),
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold)
            };
            Label lblSLNhap = CreateLabel("SL nhập thêm:", 12, 32);
            lblSLNhap.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            nudNhapThem = new NumericUpDown
            {
                Location = new Point(108, 30),
                Width = 85,
                Minimum = 1,
                Maximum = 5000,
                Value = 20,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            Button btnNhapKho = CreateActionButton("+ Nhập kho", new Point(202, 27), 112, "#198754");
            btnNhapKho.Height = 32;
            btnNhapKho.Click += BtnNhapKho_Click;
            grpNhapKho.Controls.AddRange(new Control[] { lblSLNhap, nudNhapThem, btnNhapKho });
            pnlFields.Controls.Add(grpNhapKho);

            pnlRight.Controls.Add(pnlFields);
            pnlRight.Controls.Add(lblFormTitle);

            // Left panel: Search + Grid
            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
            Panel pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(10, 8, 10, 8)
            };
            Label lblTim = CreateLabel("Tìm tên món:", 10, 12);
            lblTim.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            txtTimKiemMenu = new TextBox { Location = new Point(100, 10), Width = 210, Font = new Font("Segoe UI", 9.25F) };
            txtTimKiemMenu.TextChanged += (s, e) => TaiDanhSachMenu();

            Label lblLoc = CreateLabel("Nhóm:", 325, 12);
            lblLoc.Font = new Font("Segoe UI", 9.25F, FontStyle.Regular);
            cboLocLoaiMenu = new ComboBox
            {
                Location = new Point(378, 10),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.25F)
            };
            cboLocLoaiMenu.Items.AddRange(new object[] { "Tất cả", "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLocLoaiMenu.SelectedIndex = 0;
            cboLocLoaiMenu.SelectedIndexChanged += (s, e) => TaiDanhSachMenu();

            pnlSearch.Controls.AddRange(new Control[] { lblTim, txtTimKiemMenu, lblLoc, cboLocLoaiMenu });

            dgvMenu = CreateStyledGrid();
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaDV", HeaderText = "Mã DV", Width = 70 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên Dịch Vụ / Mặt Hàng", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Nhóm DV", Width = 110 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn Giá (đ)",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TonKho",
                HeaderText = "Tồn Kho",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvMenu.SelectionChanged += DgvMenu_SelectionChanged;
            dgvMenu.CellFormatting += DgvMenu_CellFormatting;

            pnlLeft.Controls.Add(dgvMenu);
            pnlLeft.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            pnlLeft.Controls.Add(pnlSearch);

            page.Controls.Add(pnlLeft);
            page.Controls.Add(pnlRight);
        }

        private void XayDungTabBan(TabPage page)
        {
            Panel pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 360,
                BackColor = Color.White,
                Padding = new Padding(14)
            };

            Label lblFormTitle = new Label
            {
                Text = "THÔNG TIN BÀN BIDA",
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(27, 54, 93)
            };

            Panel pnlFields = new Panel { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F, FontStyle.Regular) };

            int y = 10;
            pnlFields.Controls.Add(CreateLabel("Mã bàn:", 0, y));
            txtMaBan = new TextBox { Location = new Point(115, y - 2), Width = 210, ReadOnly = true, BackColor = Color.FromArgb(233, 236, 239) };
            pnlFields.Controls.Add(txtMaBan);

            y += 40;
            pnlFields.Controls.Add(CreateLabel("Tên bàn:", 0, y));
            txtTenBan = new TextBox { Location = new Point(115, y - 2), Width = 210 };
            pnlFields.Controls.Add(txtTenBan);

            y += 40;
            pnlFields.Controls.Add(CreateLabel("Loại bàn:", 0, y));
            cboLoaiBan = new ComboBox { Location = new Point(115, y - 2), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiBan.Items.AddRange(new object[] { "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.SelectedIndex = 0;
            pnlFields.Controls.Add(cboLoaiBan);

            y += 40;
            pnlFields.Controls.Add(CreateLabel("Giá / giờ (đ):", 0, y));
            nudGiaTheoGio = new NumericUpDown
            {
                Location = new Point(115, y - 2),
                Width = 210,
                Minimum = 10000,
                Maximum = 5000000,
                Increment = 5000,
                Value = 60000,
                ThousandsSeparator = true
            };
            pnlFields.Controls.Add(nudGiaTheoGio);

            y += 40;
            pnlFields.Controls.Add(CreateLabel("Trạng thái:", 0, y));
            cboTrangThaiBan = new ComboBox { Location = new Point(115, y - 2), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThaiBan.Items.AddRange(new object[] { "Trống", "Bảo trì", "Đang chơi" });
            cboTrangThaiBan.SelectedIndex = 0;
            pnlFields.Controls.Add(cboTrangThaiBan);

            y += 50;
            Button btnThemBan = CreateActionButton("+ Thêm bàn", new Point(0, y), 104, "#28A745");
            btnThemBan.Click += BtnThemBan_Click;
            Button btnSuaBan = CreateActionButton("✎ Cập nhật", new Point(110, y), 104, "#0D6EFD");
            btnSuaBan.Click += BtnSuaBan_Click;
            Button btnXoaBan = CreateActionButton("✕ Xóa bàn", new Point(220, y), 105, "#DC3545");
            btnXoaBan.Click += BtnXoaBan_Click;
            pnlFields.Controls.AddRange(new Control[] { btnThemBan, btnSuaBan, btnXoaBan });

            y += 46;
            Button btnMoiBan = CreateActionButton("Làm trống ô nhập", new Point(0, y), 325, "#6C757D");
            btnMoiBan.Click += (s, e) =>
            {
                txtMaBan.Clear();
                txtTenBan.Clear();
                cboLoaiBan.SelectedIndex = 0;
                nudGiaTheoGio.Value = 60000;
                cboTrangThaiBan.SelectedIndex = 0;
            };
            pnlFields.Controls.Add(btnMoiBan);

            pnlRight.Controls.Add(pnlFields);
            pnlRight.Controls.Add(lblFormTitle);

            Panel pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 10, 0) };
            dgvBan = CreateStyledGrid();
            dgvBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBan", HeaderText = "Mã Bàn", Width = 80 });
            dgvBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Tên Bàn Bida", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiBan", HeaderText = "Loại Bàn", Width = 150 });
            dgvBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GiaTheoGio",
                HeaderText = "Giá Theo Giờ (đ)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng Thái", Width = 120 });
            dgvBan.SelectionChanged += DgvBan_SelectionChanged;

            pnlLeft.Controls.Add(dgvBan);
            page.Controls.Add(pnlLeft);
            page.Controls.Add(pnlRight);
        }

        private static Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private static Button CreateActionButton(string text, Point location, int width, string hexColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, 36),
                BackColor = ColorTranslator.FromHtml(hexColor),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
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
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 54, 93);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 30;
            return dgv;
        }

        private void TaiDanhSachMenu()
        {
            List<MenuDichVuDTO> list = _menuBUS.LayDanhSachDichVu();
            string kw = txtTimKiemMenu?.Text?.Trim() ?? "";
            string loai = cboLocLoaiMenu?.SelectedItem?.ToString() ?? "Tất cả";

            if (!string.IsNullOrEmpty(kw))
            {
                list = list.Where(x => x.TenDV.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }
            if (loai != "Tất cả")
            {
                list = list.Where(x => string.Equals(x.LoaiDV, loai, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            dgvMenu.DataSource = list;
        }

        private void DgvMenu_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvMenu.Rows.Count) return;
            if (dgvMenu.Rows[e.RowIndex].DataBoundItem is MenuDichVuDTO item)
            {
                if ((item.LoaiDV == "Đồ ăn" || item.LoaiDV == "Đồ uống") && item.TonKho <= 10)
                {
                    dgvMenu.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(253, 232, 232);
                    dgvMenu.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(176, 42, 55);
                }
                else
                {
                    dgvMenu.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    dgvMenu.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void DgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow?.DataBoundItem is MenuDichVuDTO dv)
            {
                txtMaDV.Text = dv.MaDV.ToString();
                txtTenDV.Text = dv.TenDV;
                cboLoaiDV.SelectedItem = dv.LoaiDV;
                nudDonGia.Value = dv.DonGia;
                nudTonKho.Value = dv.TonKho;
            }
        }

        private void XoaTrangFormMenu()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            cboLoaiDV.SelectedIndex = 0;
            nudDonGia.Value = 15000;
            nudTonKho.Value = 20;
            txtTenDV.Focus();
        }

        private void BtnThemMenu_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem?.ToString(),
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                if (_menuBUS.ThemDichVu(dv))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachMenu();
                    XoaTrangFormMenu();
                    MessageBox.Show("Đã thêm món / dịch vụ mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSuaMenu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaDV.Text, out int maDV))
                {
                    MessageBox.Show("Vui lòng chọn dịch vụ cần cập nhật trên bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var dv = new MenuDichVuDTO
                {
                    MaDV = maDV,
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem?.ToString(),
                    DonGia = nudDonGia.Value,
                    TonKho = (int)nudTonKho.Value
                };
                if (_menuBUS.CapNhatDichVu(dv))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachMenu();
                    MessageBox.Show("Đã cập nhật dịch vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaMenu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaDV.Text, out int maDV))
                {
                    MessageBox.Show("Vui lòng chọn dịch vụ cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn có chắc muốn xóa '{txtTenDV.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (_menuBUS.XoaDichVu(maDV))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachMenu();
                    XoaTrangFormMenu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa dịch vụ đã phát sinh hóa đơn lịch sử.\nChi tiết: " + ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnNhapKho_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaDV.Text, out int maDV))
                {
                    MessageBox.Show("Vui lòng chọn mặt hàng cần nhập thêm kho trên bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int sl = (int)nudNhapThem.Value;
                if (_menuBUS.NhapThemTonKho(maDV, sl))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachMenu();
                    MessageBox.Show($"Đã nhập thêm +{sl} đơn vị cho '{txtTenDV.Text}'!", "Nhập kho thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TaiDanhSachBan()
        {
            dgvBan.DataSource = _banBUS.LayDanhSachBan();
        }

        private void DgvBan_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBan.CurrentRow?.DataBoundItem is BanBidaDTO ban)
            {
                txtMaBan.Text = ban.MaBan.ToString();
                txtTenBan.Text = ban.TenBan;
                cboLoaiBan.SelectedItem = ban.LoaiBan;
                if (ban.GiaTheoGio >= nudGiaTheoGio.Minimum && ban.GiaTheoGio <= nudGiaTheoGio.Maximum)
                    nudGiaTheoGio.Value = ban.GiaTheoGio;
                cboTrangThaiBan.SelectedItem = ban.TrangThai;
            }
        }

        private void BtnThemBan_Click(object sender, EventArgs e)
        {
            try
            {
                var ban = new BanBidaDTO
                {
                    TenBan = txtTenBan.Text.Trim(),
                    LoaiBan = cboLoaiBan.SelectedItem?.ToString(),
                    GiaTheoGio = nudGiaTheoGio.Value,
                    TrangThai = cboTrangThaiBan.SelectedItem?.ToString() ?? "Trống"
                };
                if (ban.TrangThai == "Đang chơi") ban.TrangThai = "Trống";
                if (_banBUS.ThemBan(ban))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachBan();
                    MessageBox.Show("Đã thêm bàn Bida mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSuaBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaBan.Text, out int maBan))
                {
                    MessageBox.Show("Vui lòng chọn bàn cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var ban = new BanBidaDTO
                {
                    MaBan = maBan,
                    TenBan = txtTenBan.Text.Trim(),
                    LoaiBan = cboLoaiBan.SelectedItem?.ToString(),
                    GiaTheoGio = nudGiaTheoGio.Value,
                    TrangThai = cboTrangThaiBan.SelectedItem?.ToString()
                };
                if (_banBUS.CapNhatBan(ban))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachBan();
                    MessageBox.Show("Đã cập nhật thông tin bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoaBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaBan.Text, out int maBan))
                {
                    MessageBox.Show("Vui lòng chọn bàn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Bạn có chắc muốn xóa '{txtTenBan.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (_banBUS.XoaBan(maBan))
                {
                    CoThayDoiDuLieu = true;
                    TaiDanhSachBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa bàn đã có hóa đơn lịch sử.\nChi tiết: " + ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
