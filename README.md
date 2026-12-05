# Hệ Thống Quản Lý Siêu Thị Mini (MiniSupermarket System)

- **Sinh viên thực hiện:** Nguyễn Thị Yến Nhi
- **MSSV:** 2124110221
- **Lớp:** CCQ2411G
- **Nội dung:** Thực hành Lập trình Ứng dụng .NET Core (ASP.NET Core Web API & WinForms Client)

---

## Phần 1: Thực hành Buổi 1 - Xây dựng RESTful Web API & WinForms CRUD

### 1. Cấu trúc Solution
- **MiniSupermarket.API:** Backend RESTful Web API, quản lý dữ liệu In-Memory và tích hợp Swagger UI.
  - `Models/`: `Category.cs`, `Customer.cs`
  - `Controllers/`: `CategoriesController.cs`, `CustomersController.cs`
- **MiniSupermarket.WinForms:** Ứng dụng Desktop Windows Forms tiêu thụ dữ liệu từ API qua `HttpClient` và `System.Net.Http.Json`.
  - `FormCategoryManagement.cs`: Giao diện CRUD & tìm kiếm danh mục nhóm hàng.
  - `FormCustomerManagement.cs`: Giao diện CRUD & tìm kiếm khách hàng thân thiết.

### 2. Hướng dẫn chạy dự án (Buổi 1)
1. Mở file `mini-Supermarket-nguyenthiyennhi.sln` bằng Visual Studio.
2. Chuột phải vào Solution -> **Configure Startup Projects...** -> chọn **Multiple startup projects**, đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
3. Nhấn **F5** để khởi chạy đồng thời Web API (`http://localhost:5091/swagger`) và ứng dụng WinForms.

---

## Phần 2: Thực hành Buổi 2 - Bảo mật JWT Authentication & Phân quyền (Role-Based Access Control)

### 1. Các thành phần bổ sung
- **MiniSupermarket.API:**
  - **Cấu hình JWT Bearer (`Program.cs`, `appsettings.json`):** Tích hợp xác thực bằng JWT Token (`AddAuthentication().AddJwtBearer()`), cấu hình Swagger UI hỗ trợ nút **Authorize** nhập Bearer Token.
  - **Auth API (`Controllers/AuthController.cs`):** Cung cấp endpoint `POST /api/auth/login` để xác thực người dùng, sinh `accessToken` kèm thông tin định danh và vai trò (`Role`).
  - **Phân quyền Endpoint (`[Authorize]`):** Bảo vệ các API trong `CategoriesController` và `CustomersController`, phân tách quyền truy cập theo vai trò (`Admin`, `Cashier`).
- **MiniSupermarket.WinForms:**
  - **`ApiClient.cs`:** Cập nhật địa chỉ gọi API sang cổng HTTPS (`https://localhost:7234/api/`) và tự động đính kèm header `Authorization: Bearer <token>` vào các request.
  - **Giao diện Đăng nhập (`FormLogin.cs`):** Form đăng nhập đầu vào, lưu phiên làm việc (Token, Role) và xử lý các lỗi xác thực/phân quyền (`401 Unauthorized`, `403 Forbidden`).

### 2. Danh sách tài khoản kiểm thử
| Vai trò (Role) | Tên đăng nhập | Mật khẩu | Quyền hạn |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `123456` | Toàn quyền quản trị (Xem, Thêm, Sửa, Xóa dữ liệu và truy cập Dashboard). |
| **Cashier** | `cashier` | `123456` | Quyền thu ngân (Xem dữ liệu cơ bản, bị giới hạn các thao tác quản trị của Admin). |

### 3. Hướng dẫn chạy & kiểm thử (Buổi 2)
1. Mở file `mini-Supermarket-nguyenthiyennhi.sln` bằng Visual Studio.
2. Chuột phải vào Solution -> **Configure Startup Projects...** -> chọn **Multiple startup projects**, đặt **Start** cho cả `MiniSupermarket.API` (chạy profile **https** cổng `7234`) và `MiniSupermarket.WinForms`.
3. Nhấn **F5** để khởi chạy đồng thời Web API (`https://localhost:7234/swagger`) và ứng dụng WinForms.
4. **Kiểm thử trên Swagger UI:**
   - Gọi `POST /api/auth/login` với tài khoản `admin` hoặc `cashier` để lấy chuỗi `accessToken`.
   - Bấm nút **Authorize** ở đầu trang Swagger, dán chuỗi `accessToken` vào ô **Value** (không cần gõ thêm chữ `Bearer`) -> bấm **Authorize** -> **Close**.
   - Gọi thử các endpoint `GET /api/Categories`, `POST`, `PUT`, `DELETE` để kiểm tra mã phản hồi `200 OK` / `403 Forbidden`.
5. **Kiểm thử trên WinForms:**
   - Đăng nhập trên form **Đăng nhập - MiniSupermarket** bằng tài khoản `admin` và `cashier` để kiểm tra luồng tải dữ liệu và phân quyền trên giao diện.
