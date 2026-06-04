-- =============================================
-- PharmaCare - Database Setup Script
-- Run this in SQL Server Management Studio
-- =============================================

CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- ----------------------------
-- 1. Categories
-- ----------------------------
CREATE TABLE Categories (
    CategoryId   INT PRIMARY KEY IDENTITY(1,1),
    Name         NVARCHAR(100) NOT NULL,
    Description  NVARCHAR(255),
    CreatedAt    DATETIME DEFAULT GETDATE()
);

-- ----------------------------
-- 2. Medicines
-- ----------------------------
CREATE TABLE Medicines (
    MedicineId           INT PRIMARY KEY IDENTITY(1,1),
    Name                 NVARCHAR(200) NOT NULL,
    Description          NVARCHAR(500),
    CategoryId           INT FOREIGN KEY REFERENCES Categories(CategoryId),
    Dosage               NVARCHAR(100),
    Packaging            NVARCHAR(100),
    Price                DECIMAL(10,2) NOT NULL,
    StockQuantity        INT NOT NULL DEFAULT 0,
    RequiresPrescription BIT NOT NULL DEFAULT 0,
    ImageUrl             NVARCHAR(500),
    IsActive             BIT DEFAULT 1,
    CreatedAt            DATETIME DEFAULT GETDATE()
);

-- ----------------------------
-- 3. Customers
-- ----------------------------
CREATE TABLE Customers (
    CustomerId INT PRIMARY KEY IDENTITY(1,1),
    FullName   NVARCHAR(200) NOT NULL,
    Email      NVARCHAR(200) NOT NULL UNIQUE,
    Phone      NVARCHAR(20),
    Address    NVARCHAR(500),
    CreatedAt  DATETIME DEFAULT GETDATE()
);

-- ----------------------------
-- 4. Orders
-- ----------------------------
CREATE TABLE Orders (
    OrderId         INT PRIMARY KEY IDENTITY(1,1),
    CustomerId      INT FOREIGN KEY REFERENCES Customers(CustomerId),
    OrderDate       DATETIME DEFAULT GETDATE(),
    Status          NVARCHAR(50) DEFAULT 'Pending',
    TotalAmount     DECIMAL(10,2) NOT NULL,
    DeliveryAddress NVARCHAR(500),
    Notes           NVARCHAR(500)
);

-- ----------------------------
-- 5. OrderItems
-- ----------------------------
CREATE TABLE OrderItems (
    OrderItemId INT PRIMARY KEY IDENTITY(1,1),
    OrderId     INT FOREIGN KEY REFERENCES Orders(OrderId),
    MedicineId  INT FOREIGN KEY REFERENCES Medicines(MedicineId),
    Quantity    INT NOT NULL,
    UnitPrice   DECIMAL(10,2) NOT NULL
);

-- ----------------------------
-- 6. Prescriptions
-- ----------------------------
CREATE TABLE Prescriptions (
    PrescriptionId INT PRIMARY KEY IDENTITY(1,1),
    CustomerId     INT FOREIGN KEY REFERENCES Customers(CustomerId),
    OrderId        INT FOREIGN KEY REFERENCES Orders(OrderId) NULL,
    FileName       NVARCHAR(300) NOT NULL,
    FilePath       NVARCHAR(500) NOT NULL,
    UploadedAt     DATETIME DEFAULT GETDATE(),
    IsVerified     BIT DEFAULT 0
);
GO

-- ----------------------------
-- Seed Data
-- ----------------------------
INSERT INTO Categories (Name, Description) VALUES
('Pain Relief',          'Medicines for pain management'),
('Antibiotics',          'Antibiotic medications'),
('Vitamins & Supplements','Health supplements'),
('Diabetes Care',        'Diabetes management products'),
('Cold & Flu',           'Cold and flu remedies');

INSERT INTO Medicines (Name, Description, CategoryId, Dosage, Packaging, Price, StockQuantity, RequiresPrescription) VALUES
('Paracetamol 500mg',  'Common pain reliever and fever reducer',      1, '500mg',    'Strip of 10 tablets',  2.50, 200, 0),
('Ibuprofen 400mg',    'Anti-inflammatory pain reliever',              1, '400mg',    'Strip of 10 tablets',  3.00, 150, 0),
('Amoxicillin 500mg',  'Broad spectrum antibiotic',                    2, '500mg',    'Capsules x 14',       12.00, 100, 1),
('Vitamin C 1000mg',   'Immune system support',                        3, '1000mg',   'Bottle of 60 tablets', 8.00, 300, 0),
('Metformin 500mg',    'Type 2 diabetes medication',                   4, '500mg',    'Strip of 15 tablets',  5.50,  80, 1),
('Cetirizine 10mg',    'Antihistamine for cold and allergies',         5, '10mg',     'Strip of 10 tablets',  4.00, 120, 0),
('Vitamin D3 1000IU',  'Bone health supplement',                       3, '1000 IU',  'Bottle of 90 softgels',10.00, 250, 0),
('Azithromycin 250mg', 'Antibiotic for respiratory infections',        2, '250mg',    'Pack of 6 tablets',   18.00,  60, 1);

INSERT INTO Customers (FullName, Email, Phone, Address) VALUES
('Ravi Kumar',   'ravi@email.com',  '9876543210', '12 MG Road, Chennai'),
('Priya Sharma', 'priya@email.com', '9123456780', '45 Anna Nagar, Coimbatore');
GO
