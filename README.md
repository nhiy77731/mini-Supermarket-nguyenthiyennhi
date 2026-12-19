<<<<<<< Updated upstream
# Hệ Thống Quản Lý Siêu Thị Mini (MiniSupermarket System)

- **Sinh viên thực hiện:** Nguyễn Thị Yến Nhi
- **MSSV:** 2124110221
- **Lớp:** CCQ2411G
- **Nội dung:** Thực hành Lập trình Ứng dụng .NET Core (ASP.NET Core Web API & WinForms Client)
=======
# Phát triển Phần mềm Quản lý Bán hàng và Tồn kho theo mô hình Client - Server -- Cửa hàng Tiện lợi Alpha Mini

Đồ án gồm **Backend ASP.NET Core Web API** và **Frontend Windows Forms** cho cửa hàng tiện lợi Alpha Mini. Ứng dụng quản lý danh mục, sản phẩm, khách hàng, đơn hàng và chi tiết đơn hàng thông qua REST API.
>>>>>>> Stashed changes

---

<<<<<<< Updated upstream
## Phần 1: Thực hành Buổi 1 - Xây dựng RESTful Web API & WinForms CRUD

### 1. Cấu trúc Solution
- **MiniSupermarket.API:** Backend RESTful Web API, quản lý dữ liệu In-Memory và tích hợp Swagger UI.
  - `Models/`: `Category.cs`, `Customer.cs`
  - `Controllers/`: `CategoriesController.cs`, `CustomersController.cs`
- **MiniSupermarket.WinForms:** Ứng dụng Desktop Windows Forms tiêu thụ dữ liệu từ API qua `HttpClient` và `System.Net.Http.Json`.
  - `FormCategoryManagement.cs`: Giao diện CRUD & tìm kiếm danh mục nhóm hàng.
  - `FormCustomerManagement.cs`: Giao diện CRUD & tìm kiếm khách hàng thân thiết.
=======
| Thành phần | Công nghệ | Mô tả |
|---|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API, .NET 8, EF Core, SQL Server | REST API và EF Core Code-First cho 6 bảng `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`. |
| `MiniSupermarket.WinForms` | Windows Forms, .NET 8 | Giao diện desktop có màn hình chính và các form quản lý danh mục, khách hàng. |

> **Lưu ý về dữ liệu:** API dùng SQL Server và EF Core Code-First. Các thay đổi được lưu vào database sau khi cấu hình connection string và chạy migration.
>>>>>>> Stashed changes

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

<<<<<<< Updated upstream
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
=======
- Tải và hiển thị danh sách khách hàng.
- Tìm kiếm theo tên hoặc số điện thoại.
- Thêm khách hàng mới.
- Chỉnh sửa tên, số điện thoại, địa chỉ và điểm thưởng.
- Xóa khách hàng đã chọn sau khi xác nhận.
- Chọn một dòng trong bảng để đưa thông tin lên các trường nhập liệu.
- API lưu thông tin khách hàng trong SQL Server; hạng thành viên được cập nhật theo logic điểm thưởng hiện có.

## API endpoints

Địa chỉ gốc API theo launch profile:

```text
HTTPS: https://localhost:7234/api
HTTP:  http://localhost:5091/api
```

### Categories

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/categories` | Lấy toàn bộ danh mục |
| `GET` | `/api/categories/{id}` | Lấy danh mục theo ID |
| `GET` | `/api/categories/search?keyword={keyword}` | Tìm danh mục theo tên |
| `POST` | `/api/categories` | Thêm danh mục |
| `PUT` | `/api/categories/{id}` | Cập nhật danh mục |
| `DELETE` | `/api/categories/{id}` | Xóa danh mục |

Ví dụ dữ liệu gửi khi thêm/cập nhật:

```json
{
  "categoryName": "Đồ uống",
  "description": "Nước giải khát và nước đóng chai"
}
```

### Customers

| Method | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/customers` | Lấy toàn bộ khách hàng |
| `GET` | `/api/customers/{id}` | Lấy khách hàng theo ID |
| `GET` | `/api/customers/search?keyword={keyword}` | Tìm theo tên hoặc số điện thoại |
| `POST` | `/api/customers` | Thêm khách hàng |
| `PUT` | `/api/customers/{id}` | Cập nhật khách hàng |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng |

Ví dụ dữ liệu gửi khi thêm/cập nhật:

```json
{
  "customerName": "Nguyễn Văn An",
  "phoneNumber": "0901234567",
  "address": "Quận 1, TP.HCM",
  "rewardPoints": 1200
}
```

Hạng thành viên được API tính tự động dựa trên `rewardPoints`; số điện thoại khách hàng phải là duy nhất.

## Buổi 3: SQL Server và EF Core Code-First

API sử dụng `SupermarketDbContext` với schema sáu bảng: `Users`, `Categories`, `Products`, `Customers`, `Orders` và `OrderDetails`. Connection string `ConnectionStrings:DefaultConnection` được cấu hình trong `MiniSupermarket.API/appsettings.json`; hiện dùng LocalDB `v11.0` với `TrustServerCertificate=True`. Hãy điều chỉnh `Server` nếu SQL Server của bạn dùng instance khác.

Migration ban đầu đã tạo ba bảng Category/Product/Customer. Để cập nhật database hiện có lên schema Alpha Mini, chạy trong Package Manager Console (Default project: `MiniSupermarket.API`):

```powershell
Update-Database
```

Migration CLI tương đương:

```powershell
dotnet ef database update --project MiniSupermarket.API
```

Migration `AddAlphaMiniSalesInventorySchema` mở rộng bảng Products (giữ giá bán cũ bằng cách đổi tên sang `SellingPrice`), thêm giá vốn/đơn vị, cập nhật địa chỉ mẫu và tạo các bảng Users, Orders, OrderDetails. DbContext seed 5 danh mục, 5 sản phẩm gắn với danh mục hợp lệ và 3 khách hàng có địa chỉ gồm Phường và Thành phố. CRUD danh mục/khách hàng trên WinForms gọi API bất đồng bộ; API lưu các thay đổi vào SQL Server.

## Cấu hình và chạy trong Visual Studio

### Yêu cầu

- Windows và Visual Studio có workload **.NET desktop development**.
- .NET 8 SDK.

### Chạy đồng thời API và WinForms

1. Mở `mini-Supermarket-nguyenthiyennhi.sln` trong Visual Studio.
2. Trong **Solution Explorer**, nhấp phải solution và chọn **Configure Startup Projects...** (hoặc **Set Startup Projects...**, tùy phiên bản Visual Studio).
3. Chọn **Multiple startup projects**.
4. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
5. Với `MiniSupermarket.API`, chọn launch profile **http**. Profile này chạy API tại `http://localhost:5091`.
6. Nhấn **F5** để chạy đồng thời; API khởi động cùng ứng dụng WinForms.

Solution cũng có cấu hình khởi chạy Visual Studio tại `mini-Supermarket-nguyenthiyennhi.slnLaunch` với tên **MiniSupermarket API + WinForms**. Nếu phiên bản Visual Studio nhận cấu hình này, có thể chọn cấu hình đó thay cho việc thiết lập thủ công ở trên.

WinForms gọi API tại `https://localhost:7234/api/`, khớp với BaseAddress hiện có trong `MiniSupermarket.WinForms/ApiClient.cs`. Profile HTTP vẫn sử dụng `http://localhost:5091`; nếu đổi cổng API, hãy cập nhật BaseAddress tương ứng.

### Chạy riêng từng project

- Chạy API: đặt `MiniSupermarket.API` làm startup project và chọn profile **http**.
- Chạy giao diện: đặt `MiniSupermarket.WinForms` làm startup project; API phải đang chạy ở cổng `5091` để các chức năng dữ liệu hoạt động.

## Swagger và kiểm tra nhanh

Khi API chạy ở môi trường Development, Swagger UI có tại:

```text
https://localhost:7234/swagger
```

Nếu chạy profile HTTP, dùng `http://localhost:5091/swagger`.

Có thể kiểm tra nhanh một endpoint bằng trình duyệt:

```text
http://localhost:5091/api/categories
```

## Cấu trúc solution

```text
.
├── MiniSupermarket.API/
│   ├── Controllers/
│   ├── Data/SupermarketDbContext.cs
│   ├── Models/ (User, Category, Product, Customer, Order, OrderDetail)
│   ├── Migrations/
│   └── Properties/launchSettings.json
├── MiniSupermarket.WinForms/
│   ├── Form1.cs
│   ├── FormCustomerManagement.cs
│   ├── FormCategoryManagement.cs
│   └── ApiClient.cs
├── mini-Supermarket-nguyenthiyennhi.sln
└── README.md
```

## 5. Tác giả

- **Họ tên sinh viên:** Nguyễn Thị Yến Nhi
- **Mã sinh viên:** 2124110221
- **Lớp học phần:** CCQ2411G
>>>>>>> Stashed changes
