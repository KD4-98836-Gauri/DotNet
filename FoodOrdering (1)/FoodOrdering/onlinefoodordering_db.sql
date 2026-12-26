-- Optional setup in SSMS on (localdb)\MSSQLLocalDB
-- The application can also create this schema at first launch.
USE master;
GO
IF DB_ID(N'onlinefoodordering_db') IS NULL
    EXEC(N'CREATE DATABASE [onlinefoodordering_db]');
GO
USE [onlinefoodordering_db];
GO
IF DB_NAME() <> N'onlinefoodordering_db'
    THROW 50000, 'Check the selected database.', 1;
IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
    PRINT 'Existing tables found. No changes were made.';
    RETURN;
END;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE [Food] (
    [Fid] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NULL,
    [Price] decimal(10,2) NULL,
    [Description] nvarchar(500) NULL,
    [ImageFilename] nvarchar(255) NULL,
    CONSTRAINT [PK__Food__C1D1314A6AEB3EB5] PRIMARY KEY ([Fid])
);

CREATE TABLE [Users] (
    [Uid] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NULL,
    [Email] nvarchar(100) NULL,
    [Password] nvarchar(255) NULL,
    [Mobile] nvarchar(15) NULL,
    CONSTRAINT [PK__Users__C5B69A4A36203773] PRIMARY KEY ([Uid])
);

CREATE TABLE [Orders] (
    [Oid] int NOT NULL IDENTITY,
    [Uid] int NULL,
    [TotalAmount] decimal(10,2) NULL,
    [OrderDate] datetime NULL DEFAULT (GETDATE()),
    CONSTRAINT [PK__Orders__CB3E4F31274BA0D8] PRIMARY KEY ([Oid]),
    CONSTRAINT [FK__Orders__Uid__619B8048] FOREIGN KEY ([Uid]) REFERENCES [Users] ([Uid])
);

CREATE TABLE [OrderDetails] (
    [OdId] int NOT NULL IDENTITY,
    [Oid] int NULL,
    [Fid] int NULL,
    [Quantity] int NULL,
    [Price] decimal(10,2) NULL,
    CONSTRAINT [PK__OrderDet__45EF7E03D6937886] PRIMARY KEY ([OdId]),
    CONSTRAINT [FK__OrderDetail__Fid__66603565] FOREIGN KEY ([Fid]) REFERENCES [Food] ([Fid]),
    CONSTRAINT [FK__OrderDetail__Oid__656C112C] FOREIGN KEY ([Oid]) REFERENCES [Orders] ([Oid])
);

CREATE INDEX [IX_OrderDetails_Fid] ON [OrderDetails] ([Fid]);

CREATE INDEX [IX_OrderDetails_Oid] ON [OrderDetails] ([Oid]);

CREATE INDEX [IX_Orders_Uid] ON [Orders] ([Uid]);

CREATE UNIQUE INDEX [UQ__Users__A9D1053465F57552] ON [Users] ([Email]) WHERE [Email] IS NOT NULL;

COMMIT TRANSACTION;
GO
