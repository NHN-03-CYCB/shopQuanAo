CREATE TABLE Orders (
    OrderID INT PRIMARY KEY IDENTITY(1,1), -- M? ðõn hàng, t? ð?ng tãng (dùng IDENTITY thay cho AUTO_INCREMENT), khóa chính
    UserID INT NOT NULL, -- M? ngý?i dùng, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Users
    OrderDate DATETIME NOT NULL DEFAULT GETDATE(), -- Ngày ð?t hàng, m?c ð?nh là th?i gian hi?n t?i (dùng GETDATE() thay cho CURRENT_TIMESTAMP)
    TotalAmount DECIMAL(18, 2) NOT NULL, -- T?ng s? ti?n c?a ðõn hàng, không ðý?c ð? tr?ng
    OrderStatus NVARCHAR(100) DEFAULT 'Pending', -- Tr?ng thái ðõn hàng (ví d?: Pending, Shipped, Delivered), m?c ð?nh là 'Pending'
    ProductID INT NOT NULL, -- M? s?n ph?m, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Products
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE, -- Khóa ngo?i liên k?t v?i b?ng Users
    CONSTRAINT FK_Orders_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE NO ACTION -- Khóa ngo?i liên k?t v?i b?ng Products
);


CREATE TABLE Order_Items (
    OrderItemID INT PRIMARY KEY IDENTITY(1,1), -- M? chi ti?t ðõn hàng, t? ð?ng tãng, khóa chính
    OrderID INT NOT NULL, -- M? ðõn hàng, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Orders
    ProductID INT NOT NULL, -- M? s?n ph?m, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Products
    Quantity INT NOT NULL DEFAULT 1, -- S? lý?ng s?n ph?m, m?c ð?nh là 1
    PriceAtOrder DECIMAL(18, 2) NOT NULL, -- Giá s?n ph?m t?i th?i ði?m ð?t hàng
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderID) REFERENCES Orders(OrderID) ON DELETE CASCADE, -- Khóa ngo?i liên k?t v?i b?ng Orders
    CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE NO ACTION -- Khóa ngo?i liên k?t v?i b?ng Products
);

-- T?o b?ng Cart (Gi? hàng)
CREATE TABLE Cart (
    CartID INT PRIMARY KEY IDENTITY(1,1), -- M? gi? hàng, t? ð?ng tãng, khóa chính
    UserID INT NOT NULL, -- M? ngý?i dùng, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Users
    CreatedAt DATETIME DEFAULT GETDATE(), -- Th?i gian t?o gi? hàng, m?c ð?nh là th?i gian hi?n t?i
    CONSTRAINT FK_Cart_Users FOREIGN KEY (UserID) REFERENCES Users(UserID) ON DELETE CASCADE -- Khóa ngo?i liên k?t v?i b?ng Users
);
-- T?o b?ng Cart_Items (Chi ti?t các m?c trong gi? hàng)
CREATE TABLE Cart_Items (
    CartItemID INT PRIMARY KEY IDENTITY(1,1), -- M? m?c trong gi? hàng, t? ð?ng tãng, khóa chính
    CartID INT NOT NULL, -- M? gi? hàng, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Cart
    ProductID INT NOT NULL, -- M? s?n ph?m, không ðý?c ð? tr?ng, tham chi?u ð?n b?ng Products
    Quantity INT NOT NULL DEFAULT 1, -- S? lý?ng s?n ph?m, m?c ð?nh là 1
    AddedAt DATETIME DEFAULT GETDATE(), -- Th?i gian thêm s?n ph?m vào gi? hàng, m?c ð?nh là th?i gian hi?n t?i
    CONSTRAINT FK_CartItems_Cart FOREIGN KEY (CartID) REFERENCES Cart(CartID) ON DELETE CASCADE, -- Khóa ngo?i liên k?t v?i b?ng Cart
    CONSTRAINT FK_CartItems_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID) ON DELETE NO ACTION -- Khóa ngo?i liên k?t v?i b?ng Products
);

-- T?o b?ng SalesReport (B?ng báo cáo t?ng h?p)
CREATE TABLE SalesReport (
    ReportID INT PRIMARY KEY IDENTITY(1,1), -- M? báo cáo, t? ð?ng tãng, khóa chính
    ReportDate DATE NOT NULL, -- Ngày báo cáo (ví d?: 2025-03-28)
    TotalCompletedOrders INT NOT NULL, -- T?ng s? ðõn hàng hoàn thành
    TotalItemsSold INT NOT NULL, -- T?ng s? s?n ph?m bán ðý?c
    BestSellingProductID INT NULL, -- M? s?n ph?m bán ch?y nh?t
    BestSellingProductName NVARCHAR(100) NULL, -- Tên s?n ph?m bán ch?y nh?t
    BestSellingQuantity INT NULL, -- S? lý?ng bán ra c?a s?n ph?m bán ch?y nh?t
    TotalCustomers INT NOT NULL, -- T?ng s? khách hàng
    CreatedAt DATETIME DEFAULT GETDATE(), -- Th?i gian t?o báo cáo
    CONSTRAINT FK_SalesReport_Products FOREIGN KEY (BestSellingProductID) REFERENCES Products(ProductID) ON DELETE SET NULL -- Khóa ngo?i liên k?t v?i b?ng Products
);