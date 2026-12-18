CREATE DATABASE TicketDB;
GO
USE TicketDB;
GO

CREATE TABLE Events (
    EventId INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL,
    Venue NVARCHAR(100) NOT NULL,
    EventDate DATETIME NOT NULL,
    BasePrice DECIMAL(10,2) NOT NULL CHECK (BasePrice > 0)
);

CREATE TABLE Tickets (
    TicketId INT PRIMARY KEY IDENTITY(1,1),
    EventId INT NOT NULL FOREIGN KEY REFERENCES Events(EventId) ON DELETE CASCADE,
    SeatNumber NVARCHAR(10) NOT NULL,
    CustomerName NVARCHAR(100) NOT NULL,
    IsVip BIT NOT NULL DEFAULT 0,
    FinalPrice DECIMAL(10,2) NOT NULL CHECK (FinalPrice > 0),
    PurchaseDate DATETIME NOT NULL DEFAULT GETDATE(),
    TicketCode NVARCHAR(30) NULL,
    CONSTRAINT UQ_Event_Seat UNIQUE (EventId, SeatNumber)
);

-- Hazir tedbirler
INSERT INTO Events (Title, Venue, EventDate, BasePrice) VALUES
(N'Crystall Hall: Gecə Simfoniyası', N'Bakı Kristal Zalı', '2026-12-20 20:00', 35.00),
(N'Qarabağ FK — Avropa Gecəsi', N'Tofiq Bəhramov Stadionu', '2026-12-24 21:45', 25.00),
(N'Arşın Mal Alan — Müasir Quruluş', N'Akademik Milli Dram Teatrı', '2026-12-27 19:00', 20.00),
(N'Ulduzlararası: IMAX 3D', N'Park Cinema Flame Towers', '2026-12-29 22:30', 15.00);

-- Hazir satilmis biletler (her tedbir ucun)
INSERT INTO Tickets (EventId, SeatNumber, CustomerName, IsVip, FinalPrice, TicketCode) VALUES
(1, 'A2', N'Əli Məmmədov', 1, 52.50, 'BK-100241'),
(1, 'B4', N'Leyla Həsənova', 1, 52.50, 'BK-100242'),
(1, 'C3', N'Murad Kərimov', 0, 35.00, 'BK-100243'),
(2, 'A1', N'Rəşad Quliyev', 1, 37.50, 'BK-200118'),
(2, 'D5', N'Nigar Əliyeva', 0, 25.00, 'BK-200119'),
(3, 'A3', N'Aysel Rəhimova', 1, 30.00, 'BK-300412'),
(3, 'B2', N'Kamran Əliyev', 1, 30.00, 'BK-300413'),
(3, 'C4', N'Səbinə Qasımova', 0, 20.00, 'BK-300414'),
(4, 'A4', N'Orxan Məmmədli', 1, 22.50, 'BK-400501'),
(4, 'C2', N'Fidan Hüseynova', 0, 15.00, 'BK-400502'),
(4, 'D3', N'Tural Babayev', 0, 15.00, 'BK-400503');
GO
