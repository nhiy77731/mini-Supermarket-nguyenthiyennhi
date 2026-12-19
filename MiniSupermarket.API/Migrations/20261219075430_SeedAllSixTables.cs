using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedAllSixTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Đồ hộp", "Thực phẩm đóng hộp" },
                    { 7, "Đồ đông lạnh", "Thực phẩm đông lạnh" },
                    { 8, "Thực phẩm khô", "Các loại thực phẩm khô" },
                    { 9, "Gia dụng", "Vật dụng gia đình" },
                    { 10, "Chăm sóc cá nhân", "Sản phẩm vệ sinh và chăm sóc" },
                    { 11, "Chăm sóc nhà cửa", "Sản phẩm vệ sinh nhà cửa" },
                    { 12, "Rau củ", "Rau củ tươi" },
                    { 13, "Trái cây", "Trái cây tươi" },
                    { 14, "Thịt cá", "Thịt và hải sản" },
                    { 15, "Bánh mì", "Bánh mì và bánh nướng" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận 1, TP. Hồ Chí Minh", "Phạm Thị D", "Chuẩn", "0900000004", 20 },
                    { 5, "Quận 3, TP. Hồ Chí Minh", "Hoàng Văn E", "Bạc", "0900000005", 60 },
                    { 6, "Quận 5, TP. Hồ Chí Minh", "Võ Thị F", "Chuẩn", "0900000006", 15 },
                    { 7, "Quận 7, TP. Hồ Chí Minh", "Đặng Văn G", "Vàng", "0900000007", 180 },
                    { 8, "TP. Thủ Đức", "Bùi Thị H", "Chuẩn", "0900000008", 5 },
                    { 9, "Quận Bình Thạnh, TP. Hồ Chí Minh", "Đỗ Văn I", "Bạc", "0900000009", 75 },
                    { 10, "Quận Tân Bình, TP. Hồ Chí Minh", "Hồ Thị K", "Chuẩn", "0900000010", 30 },
                    { 11, "Quận Gò Vấp, TP. Hồ Chí Minh", "Ngô Văn L", "Chuẩn", "0900000011", 12 },
                    { 12, "Quận 10, TP. Hồ Chí Minh", "Dương Thị M", "Bạc", "0900000012", 90 },
                    { 13, "Quận Phú Nhuận, TP. Hồ Chí Minh", "Lý Văn N", "Chuẩn", "0900000013", 8 },
                    { 14, "Quận 11, TP. Hồ Chí Minh", "Mai Thị O", "Vàng", "0900000014", 220 },
                    { 15, "Quận Tân Phú, TP. Hồ Chí Minh", "Trịnh Văn P", "Chuẩn", "0900000015", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Thị Yến Nhi", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Admin", "admin" },
                    { 2, "Nhân viên 02", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier02" },
                    { 3, "Nhân viên 03", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier03" },
                    { 4, "Nhân viên 04", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier04" },
                    { 5, "Nhân viên 05", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier05" },
                    { 6, "Nhân viên 06", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier06" },
                    { 7, "Nhân viên 07", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier07" },
                    { 8, "Nhân viên 08", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier08" },
                    { 9, "Nhân viên 09", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier09" },
                    { 10, "Nhân viên 10", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier10" },
                    { 11, "Nhân viên 11", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier11" },
                    { 12, "Nhân viên 12", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier12" },
                    { 13, "Nhân viên 13", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier13" },
                    { 14, "Nhân viên 14", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier14" },
                    { 15, "Nhân viên 15", true, "PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4=", "Cashier", "cashier15" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 36000m, 1 },
                    { 2, 2, new DateTime(2026, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 21000m, 2 },
                    { 3, 3, new DateTime(2026, 12, 3, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 12000m, 3 },
                    { 4, 4, new DateTime(2026, 12, 4, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 20000m, 4 },
                    { 5, 5, new DateTime(2026, 12, 5, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 42000m, 5 },
                    { 6, 6, new DateTime(2026, 12, 6, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 30000m, 6 },
                    { 7, 7, new DateTime(2026, 12, 7, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 22000m, 7 },
                    { 8, 8, new DateTime(2026, 12, 8, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 25000m, 8 },
                    { 9, 9, new DateTime(2026, 12, 9, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 27000m, 9 },
                    { 10, 10, new DateTime(2026, 12, 10, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 12000m, 10 },
                    { 11, 11, new DateTime(2026, 12, 11, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 36000m, 11 },
                    { 12, 12, new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 28000m, 12 },
                    { 13, 13, new DateTime(2026, 12, 13, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 24000m, 13 },
                    { 14, 14, new DateTime(2026, 12, 14, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 18000m, 14 },
                    { 15, 15, new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Utc), "Completed", 48000m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 6, "8938505974207", 6, 10000m, "Cá hộp sốt cà", 15000m, 35, "Hộp" },
                    { 7, "8934588012041", 7, 7500m, "Chả giò đông lạnh", 11000m, 40, "Gói" },
                    { 8, "8934673601241", 8, 18000m, "Đậu xanh", 25000m, 30, "Kg" },
                    { 9, "8934563123463", 9, 6500m, "Nước rửa chén", 9000m, 55, "Chai" },
                    { 10, "8936017367906", 10, 4000m, "Kem đánh răng", 6000m, 70, "Tuýp" },
                    { 11, "8938505974214", 11, 28000m, "Nước giặt", 36000m, 25, "Chai" },
                    { 12, "8934588012058", 12, 9000m, "Cà rốt", 14000m, 40, "Kg" },
                    { 13, "8934673601258", 13, 5000m, "Táo", 8000m, 45, "Kg" },
                    { 14, "8934563123470", 14, 3000m, "Cá basa", 4500m, 50, "100g" },
                    { 15, "8936017367913", 15, 30000m, "Bánh mì sandwich", 48000m, 20, "Ổ" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 36000m, 1, 1, 2, 18000m },
                    { 2, 21000m, 2, 2, 3, 7000m },
                    { 3, 12000m, 3, 3, 1, 12000m },
                    { 4, 20000m, 4, 4, 4, 5000m },
                    { 5, 42000m, 5, 5, 1, 42000m },
                    { 6, 30000m, 6, 6, 2, 15000m },
                    { 7, 22000m, 7, 7, 2, 11000m },
                    { 8, 25000m, 8, 8, 1, 25000m },
                    { 9, 27000m, 9, 9, 3, 9000m },
                    { 10, 12000m, 10, 10, 2, 6000m },
                    { 11, 36000m, 11, 11, 1, 36000m },
                    { 12, 28000m, 12, 12, 2, 14000m },
                    { 13, 24000m, 13, 13, 3, 8000m },
                    { 14, 18000m, 14, 14, 4, 4500m },
                    { 15, 48000m, 15, 15, 1, 48000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}
