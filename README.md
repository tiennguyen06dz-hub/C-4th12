## THÔNG TIN SINH VIÊN

- **Mã lớp:** `D19CNPM3`
- **Mã số sinh viên (MSSV):** `24810310274`
- **Họ và tên:** `Nguyễn Văn Tiến`

---

# HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

> **Bài 6.8 – Lập trình Windows Forms C# (.NET Framework 4.8) & ADO.NET theo kiến trúc phân tầng 3-Tier**

---

## 1. BÁO CÁO TỔNG KẾT ĐỀ TÀI

### 1.1. Mục tiêu đạt được

Hệ thống **Billiards Club Management System** được xây dựng nhằm giải quyết bài toán vận hành thực tế tại câu lạc bộ Bida từ khâu quản lý bàn chơi theo thời gian thực, phục vụ đồ ăn/thức uống/phụ kiện tại bàn cho đến thanh toán an toàn giao dịch và phân tích hiệu quả kinh doanh:

1. **Sơ đồ bàn trực quan động (Visual Table Grid Layout):** Tự động sinh danh sách bàn từ CSDL vào `FlowLayoutPanel`, phân biệt màu sắc trực quan (`#28A745` Trống, `#DC3545` Đang chơi, `#6C757D` Bảo trì) kết hợp `System.Windows.Forms.Timer` đếm thời gian chơi theo từng giây (`HH:mm:ss`) và hỗ trợ **Mở bàn**, **Chuyển bàn**, **Bảo trì bàn**.
2. **Mô hình dữ liệu ngắt kết nối (`Disconnected Model`):** Sử dụng `SqlDataAdapter` nạp dữ liệu vào `DataTable`, hiển thị trên `DataGridView` (`AutoGenerateColumns = false`), đồng bộ các thao tác Thêm món / Cộng dồn số lượng / Giảm số lượng / Xóa món qua `SqlDataAdapter.Update(DataTable)` và kiểm soát chặt tồn kho đối với nhóm **Đồ ăn**, **Đồ uống**.
3. **Toàn vẹn giao dịch thanh toán & kho hàng (`SqlTransaction`):** Đảm bảo tính nguyên tử (ACID) tại tầng `DAL` khi chốt hóa đơn: cập nhật tiền giờ (hỗ trợ làm tròn theo **Block 15 phút** tối thiểu 0.25 giờ hoặc tính chính xác từng phút), trừ tồn kho mặt hàng tiêu hao (**tự động bỏ qua nhóm `Phụ kiện`** như thuê gậy, găng tay, phấn bida) và giải phóng trạng thái bàn về `"Trống"`.
4. **Phân hệ Báo cáo & Thống kê vận hành (`frmStatistics`):** Cung cấp 4 thẻ KPI tổng quan, biểu đồ doanh thu theo ngày (Tiền giờ vs. Dịch vụ), biểu đồ tròn tỷ trọng theo loại bàn (`Pool`, `Carom`, `Snooker`), bảng hiệu suất từng bàn, biểu đồ khung giờ vàng, Top 5 dịch vụ bán chạy nhất và bảng cảnh báo tồn kho (`TonKho <= 10`) tô đỏ tự động bằng `CellFormatting` kèm chức năng xuất báo cáo CSV (UTF-8 BOM mở trực tiếp bằng Excel).

---

### 1.2. Kiến trúc phân tầng 3-Tier (`DTO – DAL – BUS – GUI`)

```mermaid
flowchart LR
    GUI["Tầng GUI (WinForms)\nfrmMain, frmThanhToan,\nfrmStatistics, frmQuanLyMenu"] --> BUS["Tầng BUS (Business Logic)\nBanBidaBUS, MenuDichVuBUS,\nHoaDonBUS, ThongKeBUS"]
    BUS --> DAL["Tầng DAL (Data Access)\nDBConnection, BanBidaDAL, MenuDichVuDAL,\nHoaDonDAL (SqlDataAdapter & SqlTransaction),\nThongKeDAL"]
    DAL --> DB[("SQL Server\nBilliardsDB")]
    GUI -.-> DTO["Tầng DTO (Entities)\nBanBidaDTO, MenuDichVuDTO,\nHoaDonDTO, ChiTietHoaDonDTO"]
    BUS -.-> DTO
    DAL -.-> DTO
```

### 1.3. Cấu trúc thư mục dự án

```text
D19CNPM3_24810310274_NguyenVanTien_BilliardsClub/
├── .gitignore                      # Loại bỏ bin/, obj/, .vs/
├── README.md                       # Báo cáo tổng kết + Hướng dẫn chạy + 5 ảnh minh họa + Link video demo
├── Database/
│   └── ScriptDB.sql                # Script tạo CSDL BilliardsDB, ràng buộc toàn vẹn và dữ liệu mẫu
├── docs/                           # Thư mục lưu 5 ảnh chụp màn hình chức năng thực tế
│   ├── 01_so_do_ban.png            # Sơ đồ bàn trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ)
│   ├── 02_goi_dich_vu.png          # Giao diện gọi đồ uống, phụ kiện & DataGridView
│   ├── 03_thanh_toan.png           # Hộp thoại xác nhận thanh toán & tính tiền tự động
│   ├── 04_bao_cao_doanh_thu.png    # Báo cáo cơ cấu doanh thu & hiệu suất khai thác bàn
│   └── 05_canh_bao_ton_kho.png     # Thống kê Top 5 dịch vụ, khung giờ vàng & cảnh báo tồn kho
└── src/
    ├── BilliardsClub.sln           # Solution Visual Studio
    ├── DTO/                        # BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO
    ├── DAL/                        # DBConnection, BanBidaDAL, MenuDichVuDAL, HoaDonDAL, ThongKeDAL
    ├── BUS/                        # BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS
    └── GUI/                        # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu
```

---

## 2. THIẾT KẾ CƠ SỞ DỮ LIỆU (`BilliardsDB`)

Cơ sở dữ liệu SQL Server `BilliardsDB` gồm 4 bảng quan hệ chặt chẽ:

| Tên bảng            | Khóa chính           | Mô tả & Ràng buộc chính                                                                                                                               |
| :------------------ | :------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------- |
| **`BanBida`**       | `MaBan` (`IDENTITY`) | Lưu tên bàn, loại bàn (`Pool (Lỗ)`, `Carom (Phăng)`, `Snooker`), đơn giá theo giờ (`GiaTheoGio > 0`) và trạng thái (`Trống`, `Đang chơi`, `Bảo trì`). |
| **`MenuDichVu`**    | `MaDV` (`IDENTITY`)  | Lưu danh mục đồ uống, đồ ăn, phụ kiện; phân loại qua `LoaiDV` để xác định mặt hàng có trừ tồn kho hay không; kiểm tra `TonKho >= 0`.                  |
| **`HoaDon`**        | `MaHD` (`IDENTITY`)  | Lưu phiên mở bàn (`GioBatDau`, `GioKetThuc`), `TienGioChoi`, `TienDichVu`, `GiamGia` và `TrangThai` (`0`: Đang mở, `1`: Đã thanh toán).               |
| **`ChiTietHoaDon`** | `(MaHD, MaDV)`       | Khóa chính tổ hợp lưu số lượng (`SoLuong > 0`) và đơn giá tại thời điểm gọi món (`DonGia`).                                                           |

---

## 3. HƯỚNG DẪN CÀI ĐẶT & CHẠY CHƯƠNG TRÌNH

### Yêu cầu môi trường

- **Hệ điều hành:** Windows 10 / 11
- **IDE / SDK:** Visual Studio 2019 / 2022 / 2026 (có `.NET Desktop Development` - `.NET Framework 4.8`)
- **Hệ quản trị CSDL:** Microsoft SQL Server (Developer / Express / LocalDB) & SSMS

### Các bước thực hiện

1. **Khởi tạo Cơ sở dữ liệu:**
   - Mở **SQL Server Management Studio (SSMS)** (hoặc dùng lệnh `sqlcmd -S . -E -i Database\ScriptDB.sql`).
   - Mở file `Database/ScriptDB.sql` và nhấn **Execute (F5)** để tự động tạo CSDL `BilliardsDB`, 4 bảng dữ liệu và nạp sẵn dữ liệu mẫu (12 bàn bida, 14 món thực đơn/phụ kiện, hóa đơn lịch sử 7 ngày gần nhất và 3 bàn đang chơi).
2. **Kiểm tra chuỗi kết nối:**
   - Mở file `src/GUI/App.config` và kiểm tra thẻ `connectionStrings` (`Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True`).
   - Lớp `DBConnection` cũng tích hợp cơ chế tự động dò tìm SQL Server nội bộ (`.`, `localhost`, `.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`) giúp chạy ngay không gặp lỗi sai tên Instance.
3. **Biên dịch & Chạy ứng dụng:**
   - Mở `src/BilliardsClub.sln` bằng **Visual Studio**.
   - Đặt project **`GUI`** làm **Startup Project** (mặc định đã cấu hình sẵn).
   - Nhấn **Start (F5)** hoặc **Ctrl + F5** để khởi chạy hệ thống.

---

## 4. HÌNH ẢNH CHỤP MÀN HÌNH CHỨC NĂNG HỆ THỐNG

### 4.1. Sơ đồ bàn Bida trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ thực tế)

![Sơ đồ bàn trực quan](docs/01_so_do_ban.png)

### 4.2. Giao diện gọi đồ uống, thuê phụ kiện & DataGridView (Disconnected Model)

![Giao diện gọi dịch vụ](docs/02_goi_dich_vu.png)

### 4.3. Hộp thoại xác nhận thanh toán & tính tiền giờ tự động (`SqlTransaction`)

![Xác nhận thanh toán](docs/03_thanh_toan.png)

### 4.4. Báo cáo cơ cấu doanh thu (Tiền giờ vs. Dịch vụ) & Hiệu suất khai thác bàn

![Báo cáo cơ cấu doanh thu](docs/04_bao_cao_doanh_thu.png)

### 4.5. Thống kê Top 5 dịch vụ bán chạy, Khung giờ vàng & Cảnh báo tồn kho (`TonKho <= 10`)

![Thống kê dịch vụ & cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)

---

## 5. ĐIỂM NHẤN NGHIỆP VỤ & KỸ THUẬT ĐÁP ỨNG YÊU CẦU ĐỀ BÀI

- **Làm tròn giờ chơi linh hoạt:** Hỗ trợ song song chế độ **Block 15 phút** (chơi dưới 15 phút tính tối thiểu 0.25 giờ) và chế độ **Tính chính xác từng phút** ngay trên giao diện thanh toán hoặc cấu hình trong `App.config`.
- **Bảo vệ tồn kho thông minh:** Cảnh báo ngay khi gọi món vượt số lượng tồn kho đối với `Đồ ăn` và `Đồ uống`; đồng thời không giới hạn và không trừ tồn kho đối với nhóm `Phụ kiện` (thuê gậy Carbon, găng tay, phấn bida) bên trong `SqlTransaction`.
- **An toàn giao dịch tuyệt đối:** Mọi thao tác Mở bàn, Chuyển bàn, Đồng bộ `DataTable` gọi món và Chốt thanh toán đều đặt trong khối `try-catch` với `SqlTransaction.Commit()` / `SqlTransaction.Rollback()`.
