# ĐẶC TẢ DỰ ÁN: HỆ THỐNG QUẢN LÝ KHÁCH HÀNG CỬA HÀNG TIỆN LỢI (QLKHCHTL)

## 1. Giới thiệu tổng quan
### 1.1 Mục tiêu
Xây dựng hệ thống quản lý khách hàng chuyên nghiệp cho cửa hàng tiện lợi, hỗ trợ quản lý bán hàng, tích điểm, khuyến mãi và chăm sóc khách hàng thông qua trợ lý AI.

### 1.2 Loại ứng dụng
- **Ứng dụng**: Desktop Application
- **Nền tảng**: WPF (.NET Framework 4.8)

### 1.3 Kiến trúc áp dụng
- **Mô hình**: 3 lớp (3-Tier Architecture)
- **Pattern**: MVVM (Model-View-ViewModel)
- **Công nghệ Data**: Entity Framework 6.x
- **CSDL**: SQLite

---

## 2. Phân quyền người dùng
Hệ thống được thiết kế với 3 vai trò chính:

| Vai trò | Mô tả |
| :--- | :--- |
| **Admin** | Quản lý toàn bộ hệ thống, phân quyền, cấu trúc cửa hàng |
| **Nhân viên** | Thực hiện bán hàng (POS), kiểm kho, quản lý đơn hàng |
| **Khách hàng** | Tra cứu thông tin cá nhân, điểm tích lũy, ưu đãi và chat AI |

---

## 3. Cấu trúc giao diện tổng thể
### 3.1 Layout chung
- **Sidebar (Menu trái)**: Điều hướng linh hoạt giữa các chức năng.
- **Header (Thanh trên)**:
    - Hiển thị tên hệ thống.
    - Thông tin người dùng hiện tại (Tên, vai trò).
- **Content Area (Nội dung chính)**: Vùng hiển thị động thay đổi theo menu được lựa chọn.

---

## 4. Đặc tả chi tiết các màn hình
### 4.1 Màn hình Đăng nhập
- **Giao diện**:
    - Logo: QL Bán Hàng.
    - Tab chọn vai trò: Admin / Nhân viên / Khách hàng.
    - Input: Tên đăng nhập và Mật khẩu.
    - Nút action: Đăng nhập, Đăng ký.
- **Chức năng**:
    - Xác thực tài khoản dựa trên vai trò đã chọn.
    - Bảo mật mật khẩu bằng thuật toán **BCrypt**.
- **Kỹ thuật**: `LoginWindow.xaml`, `LoginViewModel`, `AuthService`.

### 4.2 Menu Quản lý - Sidebar (Dành cho Admin)
- **QUẢN LÝ BÁN HÀNG**: Trang chủ, Đơn bán hàng, Khách hàng, Nhóm khách hàng.
- **HÀNG HÓA & KHO**: Hàng hóa, Danh mục hàng, Đơn nhập hàng, Tình trạng kho.
- **BÁO CÁO & THẺ**: Khuyến mãi, Dòng tiền, Báo cáo & Thống kê, Điểm tích lũy.
- **HỆ THỐNG**: Danh sách nhân viên, Cài đặt cửa hàng, Đăng xuất.

### 4.3 Màn hình Quầy bán hàng (Nhân viên - POS)
- **Khu vực POS**:
    - Tìm kiếm khách hàng qua số điện thoại.
    - Danh mục sản phẩm dạng Card/Grid có ảnh và giá.
    - Giỏ hàng: Thêm/Xóa sản phẩm, áp dụng mã giảm giá.
    - Thanh toán: Tự động tính tổng tiền, giảm giá và tạo hóa đơn.
- **Kỹ thuật**: `EmployeePOSWindow.xaml`, `EmployeePOSViewModel`, `OrderService`, `ProductService`, `PromotionService`.

### 4.4 Màn hình Dashboard Khách hàng
- **Thông tin cá nhân**: Hiển thị Avatar, họ tên, hạng thành viên (Thân thiết/VIP).
- **Thành viên**: Thanh tiến trình (progress bar) thể hiện mức điểm để thăng hạng.
- **Trợ lý AI**: Window chat hỗ trợ khách hàng hỏi đáp về ưu đãi và sản phẩm.
- **Kỹ thuật**: `CustomerDashboardWindow.xaml`, `CustomerDashboardViewModel`, `AIService`.

---

## 5. Đặc tả chức năng nghiệp vụ chính
### 5.1 Quản lý khách hàng
- Quản lý thông tin chi tiết (CRUD), phân loại nhóm khách hàng (VIP, Thân thiết).
- Hệ thống tích điểm tự động sau mỗi đơn hàng.

### 5.2 Quản lý bán hàng & Kho
- Tạo đơn hàng nhanh chóng tại quầy.
- Theo dõi tồn kho thực tế, cảnh báo khi hàng hóa sắp hết.

### 5.3 Quản lý khuyến mãi & Dòng tiền
- Thiết lập các chương trình giảm giá theo hạng khách hàng hoặc thời gian.
- Báo cáo thu chi, tổng doanh thu theo ngày/tháng/năm.

---

## 6. Danh sách các Service chính
- `AuthService`: Xử lý đăng nhập, đăng ký và phân quyền.
- `CustomerService`: Nghiệp vụ liên quan đến thông tin khách hàng và tích điểm.
- `ProductService`: Quản lý danh mục và thông tin sản phẩm.
- `OrderService`: Xử lý tạo đơn hàng và lưu trữ lịch sử giao dịch.
- `PromotionService`: Tính toán các chương trình ưu đãi áp dụng.
- `AIService`: Tích hợp logic xử lý ngôn ngữ tự nhiên cho trợ lý ảo.
