-- ---------------------------------------------------------
-- RETRO RECORD STORE DATABASE (COMPLETE WITH USER SYSTEM)
-- ---------------------------------------------------------
-- UPDATE COMMENT FOR ACTIVITY 7
CREATE DATABASE IF NOT EXISTS RetroRecordStore;
USE RetroRecordStore;

-- 1. TABLES
CREATE TABLE Artists (
    ArtistID INT AUTO_INCREMENT PRIMARY KEY,
    ArtistName VARCHAR(100) NOT NULL,
    Country VARCHAR(50)
);

CREATE TABLE Albums (
    AlbumID INT AUTO_INCREMENT PRIMARY KEY,
    ArtistID INT,
    Title VARCHAR(100) NOT NULL,
    Format VARCHAR(50) NOT NULL, -- e.g., Vinyl, CD, Mixtape
    Price DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (ArtistID) REFERENCES Artists(ArtistID)
);

CREATE TABLE Customers (
    CustomerID INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Orders (
    OrderID INT AUTO_INCREMENT PRIMARY KEY,
    CustomerID INT,
    OrderDate DATE NOT NULL,
    Status VARCHAR(20) DEFAULT 'Pending',
    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID)
);

CREATE TABLE OrderDetails (
    OrderDetailID INT AUTO_INCREMENT PRIMARY KEY,
    OrderID INT,
    AlbumID INT,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (AlbumID) REFERENCES Albums(AlbumID)
);

CREATE TABLE StoreActivityLog (
    LogID INT AUTO_INCREMENT PRIMARY KEY,
    ActivityType VARCHAR(10),     -- 'INSERT', 'UPDATE', or 'DELETE'
    TableName VARCHAR(50),        -- Which table was affected
    RecordID INT,                 -- The ID of the affected row
    Description VARCHAR(255),     -- Details of what happened
    LogDate DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- NEW TABLE: System Users for Activity 4
CREATE TABLE SystemUsers (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    IsActive BOOLEAN DEFAULT TRUE
);

-- 2. DATA INSERTION
INSERT INTO Artists (ArtistName, Country) VALUES 
('slowerpace', 'USA'), ('macroblank', 'UK'), ('Haircuts for Men', 'USA'), 
('Saint Pepsi', 'USA'), ('Macintosh Plus', 'USA'), ('Blank Banshee', 'Canada'), 
('Desert Sand Feels Warm', 'UK'), ('2814', 'UK'), ('Dan Mason', 'USA'), ('Windows 96', 'Brazil');

INSERT INTO Albums (ArtistID, Title, Format, Price) VALUES 
(1, 'Slowed and Reverb Vol 1', 'Vinyl', 25.00), (2, 'Rare Occasions', 'CD', 15.00), 
(3, 'Marmalade March', 'Mixtape', 10.00), (4, 'Hit Vibes', 'Vinyl', 30.00), 
(5, 'Floral Shoppe', 'Vinyl', 35.00), (6, 'Blank Banshee 0', 'CD', 12.00), 
(7, 'New World', 'Mixtape', 8.00), (8, 'Birth of a New Day', 'Vinyl', 40.00), 
(9, 'Miami Virtual', 'CD', 14.00), (10, 'One Hundred Mornings', 'Vinyl', 28.00);

INSERT INTO Customers (FirstName, LastName, Email) VALUES 
('Juan', 'Dela Cruz', 'juan@email.com'), ('Maria', 'Santos', 'maria@email.com'), 
('Alex', 'Reyes', 'alex@email.com'), ('Chloe', 'Garcia', 'chloe@email.com'), 
('Ben', 'Torres', 'ben@email.com'), ('Diana', 'Lim', 'diana@email.com'), 
('Ethan', 'Cruz', 'ethan@email.com'), ('Fiona', 'Sy', 'fiona@email.com'), 
('George', 'Tan', 'george@email.com'), ('Hannah', 'Chua', 'hannah@email.com');

INSERT INTO Orders (CustomerID, OrderDate, Status) VALUES 
(1, '2026-02-01', 'Shipped'), (2, '2026-02-02', 'Shipped'), 
(3, '2026-02-05', 'Pending'), (4, '2026-02-10', 'Shipped'), 
(5, '2026-02-12', 'Pending'), (6, '2026-02-14', 'Shipped'), 
(7, '2026-02-15', 'Shipped'), (8, '2026-02-18', 'Processing'), 
(9, '2026-02-20', 'Pending'), (10, '2026-02-22', 'Processing');

INSERT INTO OrderDetails (OrderID, AlbumID, Quantity, UnitPrice) VALUES 
(1, 1, 1, 25.00), (2, 5, 2, 35.00), 
(3, 2, 1, 15.00), (4, 8, 1, 40.00), 
(5, 3, 3, 10.00), (6, 4, 1, 30.00), 
(7, 10, 2, 28.00), (8, 6, 1, 12.00), 
(9, 7, 4, 8.00), (10, 9, 1, 14.00);

-- Insert Default Admin Account for Login
INSERT INTO SystemUsers (Username, Password, Email, IsActive) 
VALUES ('admin', 'admin123', 'admin@retrostore.com', TRUE);

-- 3. VIEWS
CREATE VIEW vw_CustomerOrderSummary AS
SELECT c.FirstName, c.LastName, o.OrderID, o.OrderDate, o.Status
FROM Customers c
JOIN Orders o ON c.CustomerID = o.CustomerID;

CREATE VIEW vw_AlbumCatalog AS
SELECT a.Title AS AlbumTitle, a.Format, a.Price, art.ArtistName
FROM Albums a
JOIN Artists art ON a.ArtistID = art.ArtistID;

CREATE VIEW vw_DetailedSales AS
SELECT o.OrderID, o.OrderDate, al.Title, od.Quantity, od.UnitPrice, (od.Quantity * od.UnitPrice) AS TotalLinePrice
FROM OrderDetails od
JOIN Orders o ON od.OrderID = o.OrderID
JOIN Albums al ON od.AlbumID = al.AlbumID;

-- 4. STORED PROCEDURE AND FUNCTION
DELIMITER //

CREATE PROCEDURE sp_UpdateOrderStatus(
    IN p_OrderID INT,
    IN p_NewStatus VARCHAR(20)
)
BEGIN
    UPDATE Orders
    SET Status = p_NewStatus
    WHERE OrderID = p_OrderID;
END //

CREATE FUNCTION fn_CalculateOrderTotal(p_OrderID INT) 
RETURNS DECIMAL(10,2)
DETERMINISTIC
BEGIN
    DECLARE total DECIMAL(10,2);
    SELECT SUM(Quantity * UnitPrice) INTO total
    FROM OrderDetails
    WHERE OrderID = p_OrderID;
    
    IF total IS NULL THEN
        SET total = 0.00;
    END IF;
    
    RETURN total;
END //

-- 5. TRIGGERS
CREATE TRIGGER trg_AfterInsertArtist
AFTER INSERT ON Artists
FOR EACH ROW
BEGIN
    INSERT INTO StoreActivityLog (ActivityType, TableName, RecordID, Description)
    VALUES ('INSERT', 'Artists', NEW.ArtistID, CONCAT('New artist added: ', NEW.ArtistName));
END //

CREATE TRIGGER trg_AfterUpdateAlbumPrice
AFTER UPDATE ON Albums
FOR EACH ROW
BEGIN
    IF OLD.Price <> NEW.Price THEN
        INSERT INTO StoreActivityLog (ActivityType, TableName, RecordID, Description)
        VALUES ('UPDATE', 'Albums', NEW.AlbumID, CONCAT('Album price changed from $', OLD.Price, ' to $', NEW.Price));
    END IF;
END //

CREATE TRIGGER trg_AfterDeleteOrderDetail
AFTER DELETE ON OrderDetails
FOR EACH ROW
BEGIN
    INSERT INTO StoreActivityLog (ActivityType, TableName, RecordID, Description)
    VALUES ('DELETE', 'OrderDetails', OLD.OrderDetailID, CONCAT('AlbumID ', OLD.AlbumID, ' was removed from OrderID ', OLD.OrderID));
END //

DELIMITER ;