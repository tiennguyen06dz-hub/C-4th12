using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;
using DTO;

namespace GUI
{
    public class frmStatistics : Form
    {
        private readonly ThongKeBUS _thongKeBUS = new ThongKeBUS();

        // Filter controls
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private ComboBox cboLoaiBan;
        private TabControl tabMain;

        // Tab 1: KPI Cards + Charts + Grids
        private Label lblKpiTongDoanhThu;
        private Label lblKpiSubTongDoanhThu;
        private Label lblKpiTienGio;
        private Label lblKpiSubTienGio;
        private Label lblKpiTienDichVu;
        private Label lblKpiSubTienDichVu;
        private Label lblKpiLuotKhach;
        private Label lblKpiSubLuotKhach;

        private Chart chartDoanhThuNgay;
        private Chart chartTyTrongLoaiBan;
        private DataGridView dgvHieuSuatBan;
        private DataGridView dgvDoanhThuNgay;

        // Tab 2: Top 5 Services + Peak Hours + Low Stock Alert
        private Chart chartTop5DichVu;
        private Chart chartKhungGio;
        private CheckBox chkChiHienSapHet;
        private DataGridView dgvCanhBaoTonKho;

        private DataTable _dtHieuSuatHienTai;
        private DataTable _dtDoanhThuNgayHienTai;
        private DataTable _dtCanhBaoKhoHienTai;

        public frmStatistics()
        {
            InitializeComponent();
            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-6);
            TaiToanBoThongKe();
        }

        public void ChonTabThongKe(int tabIndex)
        {
            if (tabIndex >= 0 && tabIndex < tabMain.TabCount)
            {
                tabMain.SelectedIndex = tabIndex;
            }
        }

        private void InitializeComponent()
        {
            Text = "Billiards Club Management System - Báo Cáo & Thống Kê Vận Hành (frmStatistics)";
            Size = new Size(1380, 850);
            MinimumSize = new Size(1220, 760);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(242, 245, 249);
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Top Header
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(31, 78, 121),
                Padding = new Padding(18, 0, 18, 0)
            };
            Label lblHeader = new Label
            {
                Text = "📊 PHÂN HỆ BÁO CÁO && THỐNG KÊ VẬN HÀNH KINH DOANH CÂU LẠC BỘ BIDA",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlHeader.Controls.Add(lblHeader);

            // Filter Bar
            Panel pnlFilter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 8)
            };

            Label lblTu = new Label { Text = "Từ ngày:", Location = new Point(16, 15), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpTuNgay = new DateTimePicker
            {
                Location = new Point(84, 11),
                Width = 135,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy"
            };

            Label lblDen = new Label { Text = "Đến ngày:", Location = new Point(236, 15), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            dtpDenNgay = new DateTimePicker
            {
                Location = new Point(312, 11),
                Width = 135,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy"
            };

            Label lblLoai = new Label { Text = "Loại bàn:", Location = new Point(465, 15), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            cboLoaiBan = new ComboBox
            {
                Location = new Point(536, 11),
                Width = 155,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLoaiBan.Items.AddRange(new object[] { "Tất cả bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.SelectedIndex = 0;

            Button btn7Ngay = CreateFlatButton("7 ngày qua", new Point(705, 10), 95, 32, "#6C757D");
            btn7Ngay.Click += (s, e) =>
            {
                dtpDenNgay.Value = DateTime.Today;
                dtpTuNgay.Value = DateTime.Today.AddDays(-6);
                TaiToanBoThongKe();
            };

            Button btnThangNay = CreateFlatButton("30 ngày qua", new Point(806, 10), 102, 32, "#6C757D");
            btnThangNay.Click += (s, e) =>
            {
                dtpDenNgay.Value = DateTime.Today;
                dtpTuNgay.Value = DateTime.Today.AddDays(-29);
                TaiToanBoThongKe();
            };

            FlowLayoutPanel flpRightBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Width = 370
            };

            Button btnXuatDoanhThuCsv = CreateFlatButton("📥 Xuất Excel / CSV", Point.Empty, 175, 34, "#198754");
            btnXuatDoanhThuCsv.Margin = new Padding(8, 0, 0, 0);
            btnXuatDoanhThuCsv.Click += BtnXuatDoanhThuCsv_Click;

            Button btnLoc = CreateFlatButton("🔍 Thống Kê", Point.Empty, 165, 34, "#0D6EFD");
            btnLoc.Click += (s, e) => TaiToanBoThongKe();

            flpRightBtns.Controls.Add(btnXuatDoanhThuCsv);
            flpRightBtns.Controls.Add(btnLoc);

            pnlFilter.Controls.AddRange(new Control[] { lblTu, dtpTuNgay, lblDen, dtpDenNgay, lblLoai, cboLoaiBan, btn7Ngay, btnThangNay, flpRightBtns });

            // Main Tabs
            tabMain = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6),
                Font = new Font("Segoe UI", 9.75F, FontStyle.Bold)
            };

            TabPage tab1 = new TabPage("1. Cơ Cấu Doanh Thu & Hiệu Suất Khai Thác Bàn")
            {
                BackColor = Color.FromArgb(242, 245, 249),
                Padding = new Padding(10, 8, 10, 8)
            };
            XayDungTabDoanhThu(tab1);

            TabPage tab2 = new TabPage("2. Top 5 Dịch Vụ Bán Chạy, Khung Giờ Vàng & Cảnh Báo Tồn Kho")
            {
                BackColor = Color.FromArgb(242, 245, 249),
                Padding = new Padding(10, 8, 10, 8)
            };
            XayDungTabDichVuVaTonKho(tab2);

            tabMain.TabPages.Add(tab1);
            tabMain.TabPages.Add(tab2);

            Controls.Add(tabMain);
            Controls.Add(pnlFilter);
            Controls.Add(pnlHeader);
        }

        private void XayDungTabDoanhThu(TabPage tab)
        {
            // 1. 4 KPI Cards
            TableLayoutPanel tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0)
            };
            for (int i = 0; i < 4; i++)
                tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            tlpKpi.Controls.Add(TaoTheKpi(
                "TỔNG DOANH THU THỰC THU",
                Color.FromArgb(232, 241, 250),
                Color.FromArgb(43, 87, 154),
                out lblKpiTongDoanhThu,
                out lblKpiSubTongDoanhThu), 0, 0);

            tlpKpi.Controls.Add(TaoTheKpi(
                "DOANH THU TIỀN GIỜ CHƠI",
                Color.FromArgb(230, 244, 234),
                Color.FromArgb(30, 126, 52),
                out lblKpiTienGio,
                out lblKpiSubTienGio), 1, 0);

            tlpKpi.Controls.Add(TaoTheKpi(
                "DOANH THU DỊCH VỤ && ĐỒ UỐNG",
                Color.FromArgb(253, 236, 234),
                Color.FromArgb(197, 34, 31),
                out lblKpiTienDichVu,
                out lblKpiSubTienDichVu), 2, 0);

            tlpKpi.Controls.Add(TaoTheKpi(
                "TỔNG LƯỢT KHÁCH (HÓA ĐƠN)",
                Color.FromArgb(254, 247, 224),
                Color.FromArgb(176, 96, 0),
                out lblKpiLuotKhach,
                out lblKpiSubLuotKhach), 3, 0);

            // 2. Charts Row (Stacked Daily Bar + Table Type Pie)
            TableLayoutPanel tlpCharts = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 295,
                ColumnCount = 2,
                RowCount = 1
            };
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            chartDoanhThuNgay = TaoKhungChart("BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)");
            chartTyTrongLoaiBan = TaoKhungChart("TỶ TRỌNG DOANH THU THEO LOẠI BÀN");

            tlpCharts.Controls.Add(WrapControlInCard(chartDoanhThuNgay), 0, 0);
            tlpCharts.Controls.Add(WrapControlInCard(chartTyTrongLoaiBan), 1, 0);

            // 3. Bottom Grids (Sub-TabControl for Table Performance & Daily Revenue Breakdown)
            TabControl tabSubGrids = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Bold)
            };

            TabPage subHieuSuat = new TabPage("CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA (dgvHieuSuatBan)")
            {
                Padding = new Padding(6),
                BackColor = Color.White
            };
            dgvHieuSuatBan = TaoGridThongKe();
            dgvHieuSuatBan.Columns.Add(CreateCol("MaBan", "Mã Bàn", 75, DataGridViewContentAlignment.MiddleCenter));
            dgvHieuSuatBan.Columns.Add(CreateCol("TenBan", "Tên Bàn Bida", 0, DataGridViewContentAlignment.MiddleLeft, true));
            dgvHieuSuatBan.Columns.Add(CreateCol("LoaiBan", "Loại Bàn", 140, DataGridViewContentAlignment.MiddleCenter));
            dgvHieuSuatBan.Columns.Add(CreateCol("SoLuotMo", "Số Lượt Mở", 110, DataGridViewContentAlignment.MiddleCenter));
            dgvHieuSuatBan.Columns.Add(CreateCol("TongGioChoi", "Tổng Giờ Chơi", 125, DataGridViewContentAlignment.MiddleCenter, false, "0.00 'giờ'"));
            dgvHieuSuatBan.Columns.Add(CreateCol("DoanhThuGio", "Doanh Thu Giờ", 150, DataGridViewContentAlignment.MiddleRight, false, "N0"));
            dgvHieuSuatBan.Columns.Add(CreateCol("DoanhThuDichVu", "Doanh Thu Dịch Vụ", 160, DataGridViewContentAlignment.MiddleRight, false, "N0"));
            dgvHieuSuatBan.Columns.Add(CreateCol("TongCong", "Tổng Cộng Thực Thu", 165, DataGridViewContentAlignment.MiddleRight, false, "N0", true));
            subHieuSuat.Controls.Add(dgvHieuSuatBan);

            TabPage subTheoNgay = new TabPage("BẢNG THỐNG KÊ DOANH THU CHI TIẾT THEO TỪNG NGÀY (dgvDoanhThuNgay)")
            {
                Padding = new Padding(6),
                BackColor = Color.White
            };
            dgvDoanhThuNgay = TaoGridThongKe();
            dgvDoanhThuNgay.Columns.Add(CreateCol("Ngay", "Ngày", 140, DataGridViewContentAlignment.MiddleCenter, false, "dd/MM/yyyy"));
            dgvDoanhThuNgay.Columns.Add(CreateCol("SoHoaDon", "Số Lượt Khách (Hóa Đơn)", 180, DataGridViewContentAlignment.MiddleCenter));
            dgvDoanhThuNgay.Columns.Add(CreateCol("TienGioChoi", "Tiền Giờ Chơi (đ)", 0, DataGridViewContentAlignment.MiddleRight, true, "N0"));
            dgvDoanhThuNgay.Columns.Add(CreateCol("TienDichVu", "Tiền Dịch Vụ (đ)", 0, DataGridViewContentAlignment.MiddleRight, true, "N0"));
            dgvDoanhThuNgay.Columns.Add(CreateCol("GiamGia", "Khuyến Mãi / Giảm Giá (đ)", 190, DataGridViewContentAlignment.MiddleRight, false, "N0"));
            dgvDoanhThuNgay.Columns.Add(CreateCol("TongDoanhThu", "Tổng Thực Thu (đ)", 0, DataGridViewContentAlignment.MiddleRight, true, "N0", true));
            subTheoNgay.Controls.Add(dgvDoanhThuNgay);

            tabSubGrids.TabPages.Add(subHieuSuat);
            tabSubGrids.TabPages.Add(subTheoNgay);

            tab.Controls.Add(tabSubGrids);
            tab.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6 });
            tab.Controls.Add(tlpCharts);
            tab.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6 });
            tab.Controls.Add(tlpKpi);
        }

        private void XayDungTabDichVuVaTonKho(TabPage tab)
        {
            // Top Row: Top 5 Best-selling Services Chart + Peak Hours Chart
            TableLayoutPanel tlpTopCharts = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 325,
                ColumnCount = 2,
                RowCount = 1
            };
            tlpTopCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTopCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            chartTop5DichVu = TaoKhungChart("TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT");
            chartKhungGio = TaoKhungChart("PHÂN BỔ LƯỢT KHÁCH MỞ BÀN THEO KHUNG GIỜ TRONG NGÀY");

            tlpTopCharts.Controls.Add(WrapControlInCard(chartTop5DichVu), 0, 0);
            tlpTopCharts.Controls.Add(WrapControlInCard(chartKhungGio), 1, 0);

            // Bottom Row: Low Stock Warning Panel + Export CSV
            Panel pnlStockCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 10)
            };

            Panel pnlStockHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 42
            };

            Label lblStockTitle = new Label
            {
                Text = "⚠ DANH SÁCH CẢNH BÁO SẮP HẾT HÀNG (Đồ ăn, Đồ uống có TonKho <= 10) - dgvCanhBaoTonKho",
                ForeColor = ColorTranslator.FromHtml("#DC3545"),
                Font = new Font("Segoe UI", 10.25F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(2, 10)
            };

            chkChiHienSapHet = new CheckBox
            {
                Text = "Chỉ lọc Đồ ăn && Đồ uống có Tồn kho <= 10",
                Checked = true,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Location = new Point(695, 11)
            };
            chkChiHienSapHet.CheckedChanged += (s, e) => NapCanhBaoTonKho();

            Button btnXuatNhapHangCsv = CreateFlatButton("📄 Xuất Báo Cáo Nhập Hàng (CSV)", Point.Empty, 255, 34, "#DC3545");
            btnXuatNhapHangCsv.Dock = DockStyle.Right;
            btnXuatNhapHangCsv.Click += BtnXuatNhapHangCsv_Click;

            pnlStockHeader.Controls.Add(btnXuatNhapHangCsv);
            pnlStockHeader.Controls.Add(chkChiHienSapHet);
            pnlStockHeader.Controls.Add(lblStockTitle);

            dgvCanhBaoTonKho = TaoGridThongKe();
            dgvCanhBaoTonKho.Columns.Add(CreateCol("MaDVHienThi", "Mã DV", 85, DataGridViewContentAlignment.MiddleCenter));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("TenDV", "Tên Dịch Vụ / Mặt Hàng", 0, DataGridViewContentAlignment.MiddleLeft, true));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("LoaiDV", "Nhóm Hàng", 125, DataGridViewContentAlignment.MiddleCenter));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("DonGia", "Đơn Giá Bán", 130, DataGridViewContentAlignment.MiddleRight, false, "N0"));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("TonKho", "Tồn Kho Hiện Tại", 135, DataGridViewContentAlignment.MiddleCenter, false, null, true));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("DinhMucToiThieu", "Định Mức Tối Thiểu", 145, DataGridViewContentAlignment.MiddleCenter));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("SoLuongDeXuatNhap", "Đề Xuất Nhập Thêm", 145, DataGridViewContentAlignment.MiddleCenter));
            dgvCanhBaoTonKho.Columns.Add(CreateCol("TrangThaiCanhBao", "Trạng Thái Cảnh Báo", 230, DataGridViewContentAlignment.MiddleCenter, false, null, true));

            // Sự kiện CellFormatting tô màu đỏ nổi bật dòng cảnh báo tồn kho (Mục 3.3)
            dgvCanhBaoTonKho.CellFormatting += DgvCanhBaoTonKho_CellFormatting;

            pnlStockCard.Controls.Add(dgvCanhBaoTonKho);
            pnlStockCard.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 6 });
            pnlStockCard.Controls.Add(pnlStockHeader);

            tab.Controls.Add(pnlStockCard);
            tab.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            tab.Controls.Add(tlpTopCharts);
        }

        private static Panel TaoTheKpi(string caption, Color backColor, Color accentColor, out Label lblBigVal, out Label lblSubText)
        {
            Panel outer = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 4, 0),
                BackColor = accentColor,
                Padding = new Padding(1)
            };

            Panel inner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backColor,
                Padding = new Padding(14, 8, 12, 8)
            };

            Label lblCap = new Label
            {
                Text = caption,
                ForeColor = Color.FromArgb(73, 80, 87),
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(12, 8)
            };

            lblBigVal = new Label
            {
                Text = "0 đ",
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 30)
            };

            lblSubText = new Label
            {
                Text = "---",
                ForeColor = Color.FromArgb(90, 98, 106),
                Font = new Font("Segoe UI", 8.75F, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(12, 72)
            };

            inner.Controls.Add(lblCap);
            inner.Controls.Add(lblBigVal);
            inner.Controls.Add(lblSubText);
            outer.Controls.Add(inner);
            return outer;
        }

        private static Panel WrapControlInCard(Control child)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                BackColor = Color.White,
                Padding = new Padding(6)
            };
            child.Dock = DockStyle.Fill;
            card.Controls.Add(child);
            return card;
        }

        private static Chart TaoKhungChart(string titleText)
        {
            Chart chart = new Chart { BackColor = Color.White };
            ChartArea area = new ChartArea("MainArea")
            {
                BackColor = Color.White
            };
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(235, 238, 242);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 234, 238);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
            chart.ChartAreas.Add(area);

            Legend legend = new Legend("MainLegend")
            {
                Docking = Docking.Top,
                Alignment = StringAlignment.Near,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };
            chart.Legends.Add(legend);

            Title title = new Title(titleText, Docking.Top, new Font("Segoe UI", 10F, FontStyle.Bold), Color.FromArgb(31, 78, 121));
            chart.Titles.Add(title);
            return chart;
        }

        private static DataGridView TaoGridThongKe()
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
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.25F, FontStyle.Regular)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 30;
            return dgv;
        }

        private static DataGridViewTextBoxColumn CreateCol(
            string prop,
            string header,
            int width,
            DataGridViewContentAlignment align,
            bool fill = false,
            string format = null,
            bool bold = false)
        {
            var style = new DataGridViewCellStyle { Alignment = align };
            if (!string.IsNullOrEmpty(format)) style.Format = format;
            if (bold) style.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);

            var col = new DataGridViewTextBoxColumn
            {
                Name = "col_" + prop,
                DataPropertyName = prop,
                HeaderText = header,
                DefaultCellStyle = style
            };
            if (fill)
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            else
                col.Width = width;
            return col;
        }

        private static Button CreateFlatButton(string text, Point loc, int width, int height, string hexColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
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

        private void TaiToanBoThongKe()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;
                string loaiBan = cboLoaiBan.SelectedItem?.ToString() ?? "Tất cả bàn";

                // 1. KPI Tổng quan
                ThongKeTongQuanDTO kpi = _thongKeBUS.LayThongKeTongQuan(tuNgay, denNgay, loaiBan);
                lblKpiTongDoanhThu.Text = $"{kpi.TongDoanhThu:N0} đ";
                string sign = kpi.PhanTramTangTruong >= 0 ? "+" : "";
                lblKpiSubTongDoanhThu.Text = $"{sign}{kpi.PhanTramTangTruong:0.0}% so với kỳ trước (Giảm giá: {kpi.TongGiamGia:N0}đ)";

                lblKpiTienGio.Text = $"{kpi.TongTienGio:N0} đ";
                lblKpiSubTienGio.Text = $"Chiếm {kpi.TyTrongTienGio:0.0}% tổng doanh thu gộp";

                lblKpiTienDichVu.Text = $"{kpi.TongTienDichVu:N0} đ";
                lblKpiSubTienDichVu.Text = $"Chiếm {kpi.TyTrongDichVu:0.0}% tổng doanh thu gộp";

                lblKpiLuotKhach.Text = $"{kpi.SoLuotKhach} Hóa đơn";
                lblKpiSubLuotKhach.Text = $"Trung bình {kpi.TrungBinhMoiHoaDon:N0} đ / hóa đơn";

                // 2. Doanh thu theo ngày (Bảng + Biểu đồ cột chồng)
                _dtDoanhThuNgayHienTai = _thongKeBUS.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
                dgvDoanhThuNgay.DataSource = _dtDoanhThuNgayHienTai;
                VeBieuDoDoanhThuNgay(_dtDoanhThuNgayHienTai);

                // 3. Tỷ trọng theo loại bàn (Biểu đồ Tròn)
                DataTable dtLoaiBan = _thongKeBUS.LayTyTrongTheoLoaiBan(tuNgay, denNgay);
                VeBieuDoTyTrongLoaiBan(dtLoaiBan);

                // 4. Hiệu suất khai thác từng bàn
                _dtHieuSuatHienTai = _thongKeBUS.LayHieuSuatTungBan(tuNgay, denNgay, loaiBan);
                dgvHieuSuatBan.DataSource = _dtHieuSuatHienTai;

                // 5. Top 5 dịch vụ bán chạy & Khung giờ vàng
                DataTable dtTop5 = _thongKeBUS.LayTop5DichVuBanChay(tuNgay, denNgay, loaiBan);
                VeBieuDoTop5DichVu(dtTop5);

                DataTable dtKhungGio = _thongKeBUS.LayPhanBoKhungGio(tuNgay, denNgay, loaiBan);
                VeBieuDoKhungGio(dtKhungGio);

                // 6. Cảnh báo tồn kho
                NapCanhBaoTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải báo cáo thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void VeBieuDoDoanhThuNgay(DataTable dt)
        {
            chartDoanhThuNgay.Series.Clear();
            ChartArea area = chartDoanhThuNgay.ChartAreas["MainArea"];
            area.AxisY.Title = "Doanh thu (Nghìn VNĐ)";
            area.AxisY.LabelStyle.Format = "N0";
            area.AxisX.Interval = 1;

            Series sGio = new Series("Tiền giờ chơi (Nghìn đ)")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(43, 87, 154),
                IsValueShownAsLabel = false
            };

            Series sDV = new Series("Tiền dịch vụ & đồ uống (Nghìn đ)")
            {
                ChartType = SeriesChartType.StackedColumn,
                Color = Color.FromArgb(237, 125, 49),
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold)
            };

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                decimal tienGioNghin = Math.Round(Convert.ToDecimal(row["TienGioChoi"]) / 1000m, 0);
                decimal tienDvNghin = Math.Round(Convert.ToDecimal(row["TienDichVu"]) / 1000m, 0);
                string labelNgay = ngay.ToString("dd/MM");

                sGio.Points.AddXY(labelNgay, tienGioNghin);
                int idx = sDV.Points.AddXY(labelNgay, tienDvNghin);
                sDV.Points[idx].Label = $"{(tienGioNghin + tienDvNghin):N0}k";
            }

            chartDoanhThuNgay.Series.Add(sGio);
            chartDoanhThuNgay.Series.Add(sDV);
        }

        private void VeBieuDoTyTrongLoaiBan(DataTable dt)
        {
            chartTyTrongLoaiBan.Series.Clear();
            chartTyTrongLoaiBan.Legends["MainLegend"].Docking = Docking.Bottom;
            chartTyTrongLoaiBan.Legends["MainLegend"].Alignment = StringAlignment.Center;

            Series sPie = new Series("LoaiBan")
            {
                ChartType = SeriesChartType.Pie,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                IsValueShownAsLabel = true
            };

            Color[] palette = new[]
            {
                Color.FromArgb(68, 114, 196),
                Color.FromArgb(112, 173, 71),
                Color.FromArgb(255, 192, 0)
            };

            int colorIdx = 0;
            foreach (DataRow row in dt.Rows)
            {
                string loai = row["LoaiBan"].ToString();
                int soBan = Convert.ToInt32(row["SoBan"]);
                decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                if (doanhThu <= 0) continue;

                int pIdx = sPie.Points.AddXY($"{loai} ({soBan} bàn)", doanhThu);
                sPie.Points[pIdx].Color = palette[colorIdx % palette.Length];
                sPie.Points[pIdx].Label = "#PERCENT{P1}";
                sPie.Points[pIdx].LegendText = $"{loai} - {soBan} bàn ({doanhThu:N0}đ)";
                colorIdx++;
            }

            chartTyTrongLoaiBan.Series.Add(sPie);
        }

        private void VeBieuDoTop5DichVu(DataTable dt)
        {
            chartTop5DichVu.Series.Clear();
            chartTop5DichVu.Legends["MainLegend"].Enabled = false;
            ChartArea area = chartTop5DichVu.ChartAreas["MainArea"];
            area.AxisY.Title = "Số lượng bán ra (Đơn vị)";
            area.AxisX.Interval = 1;

            Series sBar = new Series("Top5")
            {
                ChartType = SeriesChartType.Bar,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            Color[] colors = new[]
            {
                ColorTranslator.FromHtml("#DC3545"),
                ColorTranslator.FromHtml("#FD7E14"),
                ColorTranslator.FromHtml("#0D6EFD"),
                ColorTranslator.FromHtml("#3B71CA"),
                ColorTranslator.FromHtml("#6C757D")
            };

            // Đảo ngược thứ tự add để Top 1 nằm trên cùng trên biểu đồ Bar ngang
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow row = dt.Rows[i];
                string ten = row["TenDV"].ToString();
                int sl = Convert.ToInt32(row["TongSoLuong"]);
                decimal dtTien = Convert.ToDecimal(row["TongDoanhThu"]);

                int ptIdx = sBar.Points.AddXY(ten, sl);
                sBar.Points[ptIdx].Color = colors[i % colors.Length];
                sBar.Points[ptIdx].Label = $"{sl} ({dtTien / 1000m:N0}k)";
            }

            chartTop5DichVu.Series.Add(sBar);
        }

        private void VeBieuDoKhungGio(DataTable dt)
        {
            chartKhungGio.Series.Clear();
            chartKhungGio.Legends["MainLegend"].Enabled = false;
            ChartArea area = chartKhungGio.ChartAreas["MainArea"];
            area.AxisY.Title = "Số lượt mở bàn (Hóa đơn)";
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.IsStaggered = false;

            Series sCol = new Series("KhungGio")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 8.75F, FontStyle.Bold)
            };

            Color[] slotColors = new[]
            {
                Color.FromArgb(149, 165, 166), // Sáng
                Color.FromArgb(52, 152, 219),  // Chiều
                Color.FromArgb(220, 53, 69),   // Tối (Giờ vàng)
                Color.FromArgb(125, 60, 152)   // Đêm
            };

            int idx = 0;
            foreach (DataRow row in dt.Rows)
            {
                string khung = row["KhungGio"].ToString();
                int soLuot = Convert.ToInt32(row["SoLuotMo"]);
                int p = sCol.Points.AddXY(khung, soLuot);
                sCol.Points[p].Color = slotColors[idx % slotColors.Length];
                sCol.Points[p].Label = $"{soLuot} lượt";
                idx++;
            }

            chartKhungGio.Series.Add(sCol);
        }

        private void NapCanhBaoTonKho()
        {
            _dtCanhBaoKhoHienTai = _thongKeBUS.LayDanhSachCanhBaoTonKho(chkChiHienSapHet.Checked);
            dgvCanhBaoTonKho.DataSource = _dtCanhBaoKhoHienTai;
        }

        /// <summary>
        /// Mục 3.3: Tô màu đỏ nổi bật các dòng Đồ ăn / Đồ uống có TonKho <= 10 bằng sự kiện CellFormatting.
        /// </summary>
        private void DgvCanhBaoTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoTonKho.Rows.Count) return;

            DataGridViewRow gridRow = dgvCanhBaoTonKho.Rows[e.RowIndex];
            if (!(gridRow.DataBoundItem is DataRowView drv)) return;

            string loaiDV = drv["LoaiDV"]?.ToString() ?? "";
            int tonKho = Convert.ToInt32(drv["TonKho"]);

            bool laNhomTruKho = string.Equals(loaiDV, "Đồ ăn", StringComparison.OrdinalIgnoreCase)
                             || string.Equals(loaiDV, "Đồ uống", StringComparison.OrdinalIgnoreCase);

            if (laNhomTruKho && tonKho <= 5)
            {
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(250, 219, 216);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(169, 30, 34);
                gridRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69);
                gridRow.DefaultCellStyle.SelectionForeColor = Color.White;
            }
            else if (laNhomTruKho && tonKho <= 10)
            {
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(253, 235, 224);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(185, 65, 20);
                gridRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 100, 50);
                gridRow.DefaultCellStyle.SelectionForeColor = Color.White;
            }
            else
            {
                gridRow.DefaultCellStyle.BackColor = Color.FromArgb(230, 244, 234);
                gridRow.DefaultCellStyle.ForeColor = Color.FromArgb(30, 126, 52);
            }
        }

        private void BtnXuatDoanhThuCsv_Click(object sender, EventArgs e)
        {
            if (_dtHieuSuatHienTai == null) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất Báo Cáo Doanh Thu & Hiệu Suất Bàn (CSV)";
                sfd.Filter = "CSV UTF-8 (Excel) (*.csv)|*.csv";
                sfd.FileName = $"BaoCaoDoanhThuBida_{dtpTuNgay.Value:yyyyMMdd}_{dtpDenNgay.Value:yyyyMMdd}.csv";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    _thongKeBUS.XuatBaoCaoRaCSV(
                        _dtHieuSuatHienTai,
                        sfd.FileName,
                        $"BÁO CÁO HIỆU SUẤT & DOANH THU BÀN BIDA ({dtpTuNgay.Value:dd/MM/yyyy} - {dtpDenNgay.Value:dd/MM/yyyy})");
                    MessageBox.Show("Đã xuất báo cáo doanh thu ra file CSV thành công!", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnXuatNhapHangCsv_Click(object sender, EventArgs e)
        {
            if (_dtCanhBaoKhoHienTai == null || _dtCanhBaoKhoHienTai.Rows.Count == 0)
            {
                MessageBox.Show("Không có mặt hàng nào trong danh sách cần xuất báo cáo nhập hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất Báo Cáo Nhập Hàng Cảnh Báo Tồn Kho (CSV)";
                sfd.Filter = "CSV UTF-8 (Excel) (*.csv)|*.csv";
                sfd.FileName = $"PhieuDeXuatNhapHang_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    _thongKeBUS.XuatBaoCaoRaCSV(
                        _dtCanhBaoKhoHienTai,
                        sfd.FileName,
                        "DANH SÁCH CẢNH BÁO SẮP HẾT HÀNG & ĐỀ XUẤT NHẬP KHO (TonKho <= 10)");
                    MessageBox.Show(
                        $"Đã xuất báo cáo nhập hàng thành công!\nĐường dẫn: {sfd.FileName}",
                        "Xuất báo cáo nhập hàng",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }
    }
}
