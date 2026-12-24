
USE WHNPOS;
GO

CREATE TABLE dbo.AdjustedReportBatch
(
    BatchID UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT PK_AdjustedReportBatch PRIMARY KEY,

    CreatedAt DATETIME2(0) NOT NULL
        DEFAULT SYSDATETIME(),

    CreatedBy NVARCHAR(100) NOT NULL,

    StartDate DATETIME2(0) NOT NULL,
    EndDate DATETIME2(0) NOT NULL,

    AdjustmentPercentage DECIMAL(5,2) NOT NULL,

    ReportCategory VARCHAR(20) NOT NULL,

    TransactionTypeFilter NVARCHAR(100) NULL,
    PaymentTypeFilter NVARCHAR(100) NULL,
    ShopIDFilter NVARCHAR(100) NULL,
    UserIDFilter NVARCHAR(100) NULL,
    RemarksFilter NVARCHAR(500) NULL,

    ActualTransactionCount INT NOT NULL,
    SelectedTransactionCount INT NOT NULL,

    CONSTRAINT CK_AdjustedPercentage
        CHECK (AdjustmentPercentage BETWEEN 0 AND 100)
);
GO

CREATE TABLE dbo.AdjustedReportTransactionMap
(
    BatchID UNIQUEIDENTIFIER NOT NULL,
    OriginalTransactionID NVARCHAR(150) NOT NULL,
    ShopID NVARCHAR(100) NOT NULL,

    DisplaySequence INT NULL,
    DisplayTransactionID NVARCHAR(150) NULL,

    IsSelected BIT NOT NULL,

    CONSTRAINT PK_AdjustedReportTransactionMap
        PRIMARY KEY
        (BatchID, OriginalTransactionID, ShopID),

    CONSTRAINT FK_AdjustedReportMap_Batch
        FOREIGN KEY (BatchID)
        REFERENCES dbo.AdjustedReportBatch(BatchID)
);
GO

CREATE INDEX IX_AdjustedMap_Display
ON dbo.AdjustedReportTransactionMap
(BatchID, IsSelected, DisplaySequence);
GO

-- Salinan struktur tabel asli.
-- Jalankan sekali pada database yang benar.

SELECT TOP (0)
    T.*,
    CAST(NULL AS UNIQUEIDENTIFIER) AS BatchID
INTO dbo.TransaksiAdjusted
FROM dbo.Transaksi T;
GO

SELECT TOP (0)
    D.*,
    CAST(NULL AS UNIQUEIDENTIFIER) AS BatchID
INTO dbo.TransaksiDetailAdjusted
FROM dbo.TransaksiDetail D;
GO

IF OBJECT_ID('dbo.TransaksiTiketDetail', 'U') IS NOT NULL
BEGIN
    SELECT TOP (0)
        D.*,
        CAST(NULL AS UNIQUEIDENTIFIER) AS BatchID
    INTO dbo.TransaksiTiketDetailAdjusted
    FROM dbo.TransaksiTiketDetail D;
END;
GO
