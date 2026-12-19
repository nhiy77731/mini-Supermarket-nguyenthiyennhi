USE [NguyenThiYenNhi-MiniSupermarketDb];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryId] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(100) NOT NULL,
        [Description] nvarchar(255) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    CREATE TABLE [Customers] (
        [CustomerId] int NOT NULL IDENTITY,
        [CustomerName] nvarchar(100) NOT NULL,
        [PhoneNumber] nvarchar(15) NOT NULL,
        [Address] nvarchar(200) NULL,
        [RewardPoints] int NOT NULL,
        [MembershipRank] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    CREATE TABLE [Products] (
        [ProductId] int NOT NULL IDENTITY,
        [Barcode] nvarchar(50) NOT NULL,
        [ProductName] nvarchar(150) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [StockQuantity] int NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (1, N''Bánh kẹo & Đồ ăn vặt'', N''Snack, bánh quy, kẹo dẻo''),
    (2, N''Nước giải khát & Trà'', N''Nước ngọt, nước khoáng, trà''),
    (3, N''Sữa & Sản phẩm từ sữa'', N''Sữa tươi, sữa chua, phô mai''),
    (4, N''Mì gói & Thực phẩm ăn liền'', N''Mì ăn liền, phở khô, cháo gói''),
    (5, N''Gia vị & Dầu ăn'', N''Nước mắm, hạt nêm, dầu thực vật'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (1, NULL, N''Nguyễn Văn A'', N''Vàng'', N''0901122334'', 150),
    (2, NULL, N''Trần Thị B'', N''Bạc'', N''0918877665'', 50),
    (3, NULL, N''Lê Văn C'', N''Chuẩn'', N''0983344556'', 10)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212080844_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212080844_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    EXEC sp_rename N'[Products].[Price]', N'SellingPrice', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    ALTER TABLE [Products] ADD [CostPrice] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    ALTER TABLE [Products] ADD [Unit] nvarchar(20) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'MembershipRank');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [Customers] ALTER COLUMN [MembershipRank] nvarchar(50) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE TABLE [Users] (
        [UserId] int NOT NULL IDENTITY,
        [Username] nvarchar(50) NOT NULL,
        [PasswordHash] nvarchar(255) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE TABLE [Orders] (
        [OrderId] int NOT NULL IDENTITY,
        [OrderDate] datetime2 NOT NULL,
        [CustomerId] int NOT NULL,
        [UserId] int NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE TABLE [OrderDetails] (
        [OrderDetailId] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [ProductId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [LineTotal] decimal(18,2) NOT NULL,
        CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
        CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''Phường Phước Long, TP. Hồ Chí Minh''
    WHERE [CustomerId] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''Phường Bến Nghé, TP. Hồ Chí Minh''
    WHERE [CustomerId] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    EXEC(N'UPDATE [Customers] SET [Address] = N''Phường Linh Trung, TP. Thủ Đức''
    WHERE [CustomerId] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'CostPrice', N'ProductName', N'SellingPrice', N'StockQuantity', N'Unit') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [CostPrice], [ProductName], [SellingPrice], [StockQuantity], [Unit])
    VALUES (1, N''8938505974191'', 1, 12000.0, N''Bánh quy bơ'', 18000.0, 50, N''Gói''),
    (2, N''8934588012034'', 2, 4000.0, N''Nước suối'', 7000.0, 100, N''Chai''),
    (3, N''8934673601234'', 3, 8000.0, N''Sữa tươi'', 12000.0, 60, N''Hộp''),
    (4, N''8934563123456'', 4, 3000.0, N''Mì ăn liền'', 5000.0, 120, N''Gói''),
    (5, N''8936017367890'', 5, 32000.0, N''Dầu ăn thực vật'', 42000.0, 25, N''Chai'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'CostPrice', N'ProductName', N'SellingPrice', N'StockQuantity', N'Unit') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Username] ON [Users] ([Username]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212102027_AddAlphaMiniSalesInventorySchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212102027_AddAlphaMiniSalesInventorySchema', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (6, N''Đồ hộp'', N''Thực phẩm đóng hộp''),
    (7, N''Đồ đông lạnh'', N''Thực phẩm đông lạnh''),
    (8, N''Thực phẩm khô'', N''Các loại thực phẩm khô''),
    (9, N''Gia dụng'', N''Vật dụng gia đình''),
    (10, N''Chăm sóc cá nhân'', N''Sản phẩm vệ sinh và chăm sóc''),
    (11, N''Chăm sóc nhà cửa'', N''Sản phẩm vệ sinh nhà cửa''),
    (12, N''Rau củ'', N''Rau củ tươi''),
    (13, N''Trái cây'', N''Trái cây tươi''),
    (14, N''Thịt cá'', N''Thịt và hải sản''),
    (15, N''Bánh mì'', N''Bánh mì và bánh nướng'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CustomerName], [MembershipRank], [PhoneNumber], [RewardPoints])
    VALUES (4, N''Quận 1, TP. Hồ Chí Minh'', N''Phạm Thị D'', N''Chuẩn'', N''0900000004'', 20),
    (5, N''Quận 3, TP. Hồ Chí Minh'', N''Hoàng Văn E'', N''Bạc'', N''0900000005'', 60),
    (6, N''Quận 5, TP. Hồ Chí Minh'', N''Võ Thị F'', N''Chuẩn'', N''0900000006'', 15),
    (7, N''Quận 7, TP. Hồ Chí Minh'', N''Đặng Văn G'', N''Vàng'', N''0900000007'', 180),
    (8, N''TP. Thủ Đức'', N''Bùi Thị H'', N''Chuẩn'', N''0900000008'', 5),
    (9, N''Quận Bình Thạnh, TP. Hồ Chí Minh'', N''Đỗ Văn I'', N''Bạc'', N''0900000009'', 75),
    (10, N''Quận Tân Bình, TP. Hồ Chí Minh'', N''Hồ Thị K'', N''Chuẩn'', N''0900000010'', 30),
    (11, N''Quận Gò Vấp, TP. Hồ Chí Minh'', N''Ngô Văn L'', N''Chuẩn'', N''0900000011'', 12),
    (12, N''Quận 10, TP. Hồ Chí Minh'', N''Dương Thị M'', N''Bạc'', N''0900000012'', 90),
    (13, N''Quận Phú Nhuận, TP. Hồ Chí Minh'', N''Lý Văn N'', N''Chuẩn'', N''0900000013'', 8),
    (14, N''Quận 11, TP. Hồ Chí Minh'', N''Mai Thị O'', N''Vàng'', N''0900000014'', 220),
    (15, N''Quận Tân Phú, TP. Hồ Chí Minh'', N''Trịnh Văn P'', N''Chuẩn'', N''0900000015'', 0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CustomerName', N'MembershipRank', N'PhoneNumber', N'RewardPoints') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([UserId], [FullName], [IsActive], [PasswordHash], [Role], [Username])
    VALUES (1, N''Nguyễn Thị Yến Nhi'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Admin'', N''admin''),
    (2, N''Nhân viên 02'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier02''),
    (3, N''Nhân viên 03'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier03''),
    (4, N''Nhân viên 04'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier04''),
    (5, N''Nhân viên 05'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier05''),
    (6, N''Nhân viên 06'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier06''),
    (7, N''Nhân viên 07'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier07''),
    (8, N''Nhân viên 08'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier08''),
    (9, N''Nhân viên 09'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier09''),
    (10, N''Nhân viên 10'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier10''),
    (11, N''Nhân viên 11'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier11''),
    (12, N''Nhân viên 12'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier12''),
    (13, N''Nhân viên 13'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier13''),
    (14, N''Nhân viên 14'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier14''),
    (15, N''Nhân viên 15'', CAST(1 AS bit), N''PBKDF2-SHA256$210000$bWluaS1zdXBlcm1hcmtldC1zZWVkLXNhbHQ=$sSAA6dzRvcaCAArejOL1+9LFLOOUC4686egvJVHDzQ4='', N''Cashier'', N''cashier15'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'UserId', N'FullName', N'IsActive', N'PasswordHash', N'Role', N'Username') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CustomerId', N'OrderDate', N'Status', N'TotalAmount', N'UserId') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([OrderId], [CustomerId], [OrderDate], [Status], [TotalAmount], [UserId])
    VALUES (1, 1, ''2026-12-01T08:00:00.0000000Z'', N''Completed'', 36000.0, 1),
    (2, 2, ''2026-12-02T08:00:00.0000000Z'', N''Completed'', 21000.0, 2),
    (3, 3, ''2026-12-03T08:00:00.0000000Z'', N''Completed'', 12000.0, 3),
    (4, 4, ''2026-12-04T08:00:00.0000000Z'', N''Completed'', 20000.0, 4),
    (5, 5, ''2026-12-05T08:00:00.0000000Z'', N''Completed'', 42000.0, 5),
    (6, 6, ''2026-12-06T08:00:00.0000000Z'', N''Completed'', 30000.0, 6),
    (7, 7, ''2026-12-07T08:00:00.0000000Z'', N''Completed'', 22000.0, 7),
    (8, 8, ''2026-12-08T08:00:00.0000000Z'', N''Completed'', 25000.0, 8),
    (9, 9, ''2026-12-09T08:00:00.0000000Z'', N''Completed'', 27000.0, 9),
    (10, 10, ''2026-12-10T08:00:00.0000000Z'', N''Completed'', 12000.0, 10),
    (11, 11, ''2026-12-11T08:00:00.0000000Z'', N''Completed'', 36000.0, 11),
    (12, 12, ''2026-12-12T08:00:00.0000000Z'', N''Completed'', 28000.0, 12),
    (13, 13, ''2026-12-13T08:00:00.0000000Z'', N''Completed'', 24000.0, 13),
    (14, 14, ''2026-12-14T08:00:00.0000000Z'', N''Completed'', 18000.0, 14),
    (15, 15, ''2026-12-15T08:00:00.0000000Z'', N''Completed'', 48000.0, 15)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderId', N'CustomerId', N'OrderDate', N'Status', N'TotalAmount', N'UserId') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'CostPrice', N'ProductName', N'SellingPrice', N'StockQuantity', N'Unit') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] ON;
    EXEC(N'INSERT INTO [Products] ([ProductId], [Barcode], [CategoryId], [CostPrice], [ProductName], [SellingPrice], [StockQuantity], [Unit])
    VALUES (6, N''8938505974207'', 6, 10000.0, N''Cá hộp sốt cà'', 15000.0, 35, N''Hộp''),
    (7, N''8934588012041'', 7, 7500.0, N''Chả giò đông lạnh'', 11000.0, 40, N''Gói''),
    (8, N''8934673601241'', 8, 18000.0, N''Đậu xanh'', 25000.0, 30, N''Kg''),
    (9, N''8934563123463'', 9, 6500.0, N''Nước rửa chén'', 9000.0, 55, N''Chai''),
    (10, N''8936017367906'', 10, 4000.0, N''Kem đánh răng'', 6000.0, 70, N''Tuýp''),
    (11, N''8938505974214'', 11, 28000.0, N''Nước giặt'', 36000.0, 25, N''Chai''),
    (12, N''8934588012058'', 12, 9000.0, N''Cà rốt'', 14000.0, 40, N''Kg''),
    (13, N''8934673601258'', 13, 5000.0, N''Táo'', 8000.0, 45, N''Kg''),
    (14, N''8934563123470'', 14, 3000.0, N''Cá basa'', 4500.0, 50, N''100g''),
    (15, N''8936017367913'', 15, 30000.0, N''Bánh mì sandwich'', 48000.0, 20, N''Ổ'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ProductId', N'Barcode', N'CategoryId', N'CostPrice', N'ProductName', N'SellingPrice', N'StockQuantity', N'Unit') AND [object_id] = OBJECT_ID(N'[Products]'))
        SET IDENTITY_INSERT [Products] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] ON;
    EXEC(N'INSERT INTO [OrderDetails] ([OrderDetailId], [LineTotal], [OrderId], [ProductId], [Quantity], [UnitPrice])
    VALUES (1, 36000.0, 1, 1, 2, 18000.0),
    (2, 21000.0, 2, 2, 3, 7000.0),
    (3, 12000.0, 3, 3, 1, 12000.0),
    (4, 20000.0, 4, 4, 4, 5000.0),
    (5, 42000.0, 5, 5, 1, 42000.0),
    (6, 30000.0, 6, 6, 2, 15000.0),
    (7, 22000.0, 7, 7, 2, 11000.0),
    (8, 25000.0, 8, 8, 1, 25000.0),
    (9, 27000.0, 9, 9, 3, 9000.0),
    (10, 12000.0, 10, 10, 2, 6000.0),
    (11, 36000.0, 11, 11, 1, 36000.0),
    (12, 28000.0, 12, 12, 2, 14000.0),
    (13, 24000.0, 13, 13, 3, 8000.0),
    (14, 18000.0, 14, 14, 4, 4500.0),
    (15, 48000.0, 15, 15, 1, 48000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'OrderDetailId', N'LineTotal', N'OrderId', N'ProductId', N'Quantity', N'UnitPrice') AND [object_id] = OBJECT_ID(N'[OrderDetails]'))
        SET IDENTITY_INSERT [OrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261219075430_SeedAllSixTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261219075430_SeedAllSixTables', N'8.0.22');
END;
GO

COMMIT;
GO

