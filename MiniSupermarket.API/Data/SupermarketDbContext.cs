using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
                new Category { CategoryId = 6, CategoryName = "Đồ hộp", Description = "Thực phẩm đóng hộp" },
                new Category { CategoryId = 7, CategoryName = "Đồ đông lạnh", Description = "Thực phẩm đông lạnh" },
                new Category { CategoryId = 8, CategoryName = "Thực phẩm khô", Description = "Các loại thực phẩm khô" },
                new Category { CategoryId = 9, CategoryName = "Gia dụng", Description = "Vật dụng gia đình" },
                new Category { CategoryId = 10, CategoryName = "Chăm sóc cá nhân", Description = "Sản phẩm vệ sinh và chăm sóc" },
                new Category { CategoryId = 11, CategoryName = "Chăm sóc nhà cửa", Description = "Sản phẩm vệ sinh nhà cửa" },
                new Category { CategoryId = 12, CategoryName = "Rau củ", Description = "Rau củ tươi" },
                new Category { CategoryId = 13, CategoryName = "Trái cây", Description = "Trái cây tươi" },
                new Category { CategoryId = 14, CategoryName = "Thịt cá", Description = "Thịt và hải sản" },
                new Category { CategoryId = 15, CategoryName = "Bánh mì", Description = "Bánh mì và bánh nướng" });

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Phường Phước Long, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Phường Bến Nghé, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Phường Linh Trung, TP. Thủ Đức", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thị D", PhoneNumber = "0900000004", Address = "Quận 1, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 20 },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Văn E", PhoneNumber = "0900000005", Address = "Quận 3, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 60 },
                new Customer { CustomerId = 6, CustomerName = "Võ Thị F", PhoneNumber = "0900000006", Address = "Quận 5, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 7, CustomerName = "Đặng Văn G", PhoneNumber = "0900000007", Address = "Quận 7, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 180 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Thị H", PhoneNumber = "0900000008", Address = "TP. Thủ Đức", MembershipRank = "Chuẩn", RewardPoints = 5 },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Văn I", PhoneNumber = "0900000009", Address = "Quận Bình Thạnh, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 75 },
                new Customer { CustomerId = 10, CustomerName = "Hồ Thị K", PhoneNumber = "0900000010", Address = "Quận Tân Bình, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 11, CustomerName = "Ngô Văn L", PhoneNumber = "0900000011", Address = "Quận Gò Vấp, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 12 },
                new Customer { CustomerId = 12, CustomerName = "Dương Thị M", PhoneNumber = "0900000012", Address = "Quận 10, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 90 },
                new Customer { CustomerId = 13, CustomerName = "Lý Văn N", PhoneNumber = "0900000013", Address = "Quận Phú Nhuận, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 8 },
                new Customer { CustomerId = 14, CustomerName = "Mai Thị O", PhoneNumber = "0900000014", Address = "Quận 11, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 220 },
                new Customer { CustomerId = 15, CustomerName = "Trịnh Văn P", PhoneNumber = "0900000015", Address = "Quận Tân Phú, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 0 });

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938505974191", ProductName = "Bánh quy bơ", CategoryId = 1, CostPrice = 12000m, SellingPrice = 18000m, StockQuantity = 50, Unit = "Gói" },
                new Product { ProductId = 2, Barcode = "8934588012034", ProductName = "Nước suối", CategoryId = 2, CostPrice = 4000m, SellingPrice = 7000m, StockQuantity = 100, Unit = "Chai" },
                new Product { ProductId = 3, Barcode = "8934673601234", ProductName = "Sữa tươi", CategoryId = 3, CostPrice = 8000m, SellingPrice = 12000m, StockQuantity = 60, Unit = "Hộp" },
                new Product { ProductId = 4, Barcode = "8934563123456", ProductName = "Mì ăn liền", CategoryId = 4, CostPrice = 3000m, SellingPrice = 5000m, StockQuantity = 120, Unit = "Gói" },
                new Product { ProductId = 5, Barcode = "8936017367890", ProductName = "Dầu ăn thực vật", CategoryId = 5, CostPrice = 32000m, SellingPrice = 42000m, StockQuantity = 25, Unit = "Chai" },
                new Product { ProductId = 6, Barcode = "8938505974207", ProductName = "Cá hộp sốt cà", CategoryId = 6, CostPrice = 10000m, SellingPrice = 15000m, StockQuantity = 35, Unit = "Hộp" },
                new Product { ProductId = 7, Barcode = "8934588012041", ProductName = "Chả giò đông lạnh", CategoryId = 7, CostPrice = 7500m, SellingPrice = 11000m, StockQuantity = 40, Unit = "Gói" },
                new Product { ProductId = 8, Barcode = "8934673601241", ProductName = "Đậu xanh", CategoryId = 8, CostPrice = 18000m, SellingPrice = 25000m, StockQuantity = 30, Unit = "Kg" },
                new Product { ProductId = 9, Barcode = "8934563123463", ProductName = "Nước rửa chén", CategoryId = 9, CostPrice = 6500m, SellingPrice = 9000m, StockQuantity = 55, Unit = "Chai" },
                new Product { ProductId = 10, Barcode = "8936017367906", ProductName = "Kem đánh răng", CategoryId = 10, CostPrice = 4000m, SellingPrice = 6000m, StockQuantity = 70, Unit = "Tuýp" },
                new Product { ProductId = 11, Barcode = "8938505974214", ProductName = "Nước giặt", CategoryId = 11, CostPrice = 28000m, SellingPrice = 36000m, StockQuantity = 25, Unit = "Chai" },
                new Product { ProductId = 12, Barcode = "8934588012058", ProductName = "Cà rốt", CategoryId = 12, CostPrice = 9000m, SellingPrice = 14000m, StockQuantity = 40, Unit = "Kg" },
                new Product { ProductId = 13, Barcode = "8934673601258", ProductName = "Táo", CategoryId = 13, CostPrice = 5000m, SellingPrice = 8000m, StockQuantity = 45, Unit = "Kg" },
                new Product { ProductId = 14, Barcode = "8934563123470", ProductName = "Cá basa", CategoryId = 14, CostPrice = 3000m, SellingPrice = 4500m, StockQuantity = 50, Unit = "100g" },
                new Product { ProductId = 15, Barcode = "8936017367913", ProductName = "Bánh mì sandwich", CategoryId = 15, CostPrice = 30000m, SellingPrice = 48000m, StockQuantity = 20, Unit = "Ổ" });

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nguyễn Thị Yến Nhi", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "cashier02", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 02", Role = "Cashier", IsActive = true },
                new User { UserId = 3, Username = "cashier03", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 03", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier04", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 04", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier05", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 05", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier06", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 06", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier07", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 07", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier08", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 08", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier09", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 09", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier10", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 10", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "cashier11", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 11", Role = "Cashier", IsActive = true },
                new User { UserId = 12, Username = "cashier12", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 12", Role = "Cashier", IsActive = true },
                new User { UserId = 13, Username = "cashier13", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 13", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier14", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 14", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "cashier15", PasswordHash = "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", FullName = "Nhân viên 15", Role = "Cashier", IsActive = true });

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc), CustomerId = 1, UserId = 1, TotalAmount = 36000m, Status = "Completed" },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 2, 8, 0, 0, DateTimeKind.Utc), CustomerId = 2, UserId = 2, TotalAmount = 21000m, Status = "Completed" },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc), CustomerId = 3, UserId = 3, TotalAmount = 12000m, Status = "Completed" },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 4, 8, 0, 0, DateTimeKind.Utc), CustomerId = 4, UserId = 4, TotalAmount = 20000m, Status = "Completed" },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc), CustomerId = 5, UserId = 5, TotalAmount = 42000m, Status = "Completed" },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 6, 8, 0, 0, DateTimeKind.Utc), CustomerId = 6, UserId = 6, TotalAmount = 30000m, Status = "Completed" },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 7, 8, 0, 0, DateTimeKind.Utc), CustomerId = 7, UserId = 7, TotalAmount = 22000m, Status = "Completed" },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 8, 8, 0, 0, DateTimeKind.Utc), CustomerId = 8, UserId = 8, TotalAmount = 25000m, Status = "Completed" },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 9, 8, 0, 0, DateTimeKind.Utc), CustomerId = 9, UserId = 9, TotalAmount = 27000m, Status = "Completed" },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc), CustomerId = 10, UserId = 10, TotalAmount = 12000m, Status = "Completed" },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 11, 8, 0, 0, DateTimeKind.Utc), CustomerId = 11, UserId = 11, TotalAmount = 36000m, Status = "Completed" },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 12, 8, 0, 0, DateTimeKind.Utc), CustomerId = 12, UserId = 12, TotalAmount = 28000m, Status = "Completed" },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 13, 8, 0, 0, DateTimeKind.Utc), CustomerId = 13, UserId = 13, TotalAmount = 24000m, Status = "Completed" },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 14, 8, 0, 0, DateTimeKind.Utc), CustomerId = 14, UserId = 14, TotalAmount = 18000m, Status = "Completed" },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 15, 8, 0, 0, DateTimeKind.Utc), CustomerId = 15, UserId = 15, TotalAmount = 48000m, Status = "Completed" });

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 7000m, LineTotal = 21000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 12000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 4, UnitPrice = 5000m, LineTotal = 20000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 42000m, LineTotal = 42000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 11000m, LineTotal = 22000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 3, UnitPrice = 9000m, LineTotal = 27000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 2, UnitPrice = 6000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 36000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 14000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 3, UnitPrice = 8000m, LineTotal = 24000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 4, UnitPrice = 4500m, LineTotal = 18000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 48000m, LineTotal = 48000m });

            modelBuilder.Entity<User>()
                .HasIndex(user => user.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasOne(order => order.Customer)
                .WithMany()
                .HasForeignKey(order => order.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(order => order.User)
                .WithMany(user => user.Orders)
                .HasForeignKey(order => order.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails)
                .HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(detail => detail.Product)
                .WithMany()
                .HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
