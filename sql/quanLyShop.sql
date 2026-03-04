USE clothing_shop;
GO

CREATE TABLE Users (
    Username NVARCHAR(50) PRIMARY KEY, -- Tên ðãng nh?p (khóa chính)
    Password NVARCHAR(50) NOT NULL,   -- M?t kh?u
    FullName NVARCHAR(100) NOT NULL,  -- H? tên ð?y ð?
    Role NVARCHAR(20) NOT NULL,       -- Vai tr? (ví d?: admin, user)
    Address NVARCHAR(200)             -- Ð?a ch?
);
GO

-- Chèn d? li?u tài kho?n theo yêu c?u
INSERT INTO Users (Username, Password, FullName, Role, Address)
VALUES (N'Toan', N'1', N'Nguy?n Ti?n Toán', N'admin', N'B?c Ninh');
GO

CREATE TABLE Products (
    ProductID INT PRIMARY KEY IDENTITY(1,1), -- M? s?n ph?m (t? tãng)
    ProductName NVARCHAR(100) NOT NULL,      -- Tên s?n ph?m
    Price DECIMAL(18, 2) NOT NULL,           -- Giá (s? th?p phân)
    Stock INT NOT NULL,                      -- S? lý?ng t?n kho
    Description NVARCHAR(500)                -- Mô t? s?n ph?m
);
GO

CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1),   -- M? ðõn hàng (t? tãng)
    Username NVARCHAR(50) NOT NULL,          -- Tên ðãng nh?p c?a ngý?i ð?t (khóa ngo?i)
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày ð?t hàng
    TotalAmount DECIMAL(18, 2) NOT NULL,     -- T?ng ti?n
    FOREIGN KEY (Username) REFERENCES Users(Username) -- Liên k?t v?i b?ng Users
);
GO

SELECT * FROM Users;
GO
