
USE WHNPOS;
GO

CREATE OR ALTER PROCEDURE dbo.GenerateAdjustedReportBatch
    @StartDate DATETIME2,
    @EndDate DATETIME2,
    @Percentage DECIMAL(5,2),
    @ReportCategory VARCHAR(20),
    @TransactionType NVARCHAR(100) = '%%',
    @PaymentType NVARCHAR(100) = '%%',
    @ShopID NVARCHAR(100) = '%%',
    @UserID NVARCHAR(100) = '%%',
    @Remarks NVARCHAR(500) = '%%',
    @CreatedBy NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Percentage < 0 OR @Percentage > 100
        THROW 50001, 'Percentage harus 0 sampai 100.', 1;

    IF @ReportCategory NOT IN ('PENJUALAN','PENDAPATAN')
        THROW 50002, 'Kategori laporan tidak valid.', 1;

    DECLARE @BatchID UNIQUEIDENTIFIER = NEWID();
    DECLARE @Count INT;
    DECLARE @SelectedCount INT;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Satu baris per transaksi, bukan per item.
        SELECT
            X.TransactionID,
            X.ShopID,
            MIN(X.TransactionDate) AS TransactionDate
        INTO #Candidates
        FROM WHNPOS.dbo.GetUnionTransaction() X
        WHERE X.TransactionDate >= @StartDate
          AND X.TransactionDate <= @EndDate
          AND ISNULL(X.TransactionType, '') LIKE @TransactionType
          AND ISNULL(X.PaymentType, '') LIKE @PaymentType
          AND ISNULL(X.ShopID, '') LIKE @ShopID
          AND ISNULL(X.UserID, '') LIKE @UserID
          AND ISNULL(X.Remarks, '') LIKE @Remarks
          AND (
              (@ReportCategory = 'PENJUALAN'
                 AND ISNULL(X.TransactionType, '') <> 'TOP-UP')
              OR
              (@ReportCategory = 'PENDAPATAN'
                 AND ISNULL(X.PaymentType, '') <> 'CARD')
          )
        GROUP BY X.TransactionID, X.ShopID;

        SELECT @Count = COUNT(*)
        FROM #Candidates;

        -- 100 transaksi, 10% -> 90 transaksi.
        SET @SelectedCount =
            @Count - CAST(
                ROUND(@Count * @Percentage / 100.0, 0)
                AS INT
            );

        INSERT INTO dbo.AdjustedReportBatch
        (
            BatchID, CreatedBy, StartDate, EndDate,
            AdjustmentPercentage, ReportCategory,
            TransactionTypeFilter, PaymentTypeFilter,
            ShopIDFilter, UserIDFilter, RemarksFilter,
            ActualTransactionCount, SelectedTransactionCount
        )
        VALUES
        (
            @BatchID, @CreatedBy, @StartDate, @EndDate,
            @Percentage, @ReportCategory,
            @TransactionType, @PaymentType,
            @ShopID, @UserID, @Remarks,
            @Count, @SelectedCount
        );

        SELECT
            C.TransactionID,
            C.ShopID,
            C.TransactionDate,
            ROW_NUMBER() OVER (
                ORDER BY NEWID()
            ) AS RandomNumber
        INTO #Randomized
        FROM #Candidates C;

        INSERT INTO dbo.AdjustedReportTransactionMap
        (
            BatchID,
            OriginalTransactionID,
            ShopID,
            IsSelected
        )
        SELECT
            @BatchID,
            TransactionID,
            ShopID,
            CASE WHEN RandomNumber <= @SelectedCount
                 THEN 1 ELSE 0 END
        FROM #Randomized;

        -- Urutkan kembali setelah pemilihan acak.
        ;WITH Numbered AS
        (
            SELECT
                M.BatchID,
                M.OriginalTransactionID,
                M.ShopID,
                ROW_NUMBER() OVER (
                    ORDER BY R.TransactionDate,
                             R.TransactionID,
                             R.ShopID
                ) AS NewSequence
            FROM dbo.AdjustedReportTransactionMap M
            JOIN #Randomized R
              ON R.TransactionID = M.OriginalTransactionID
             AND R.ShopID = M.ShopID
            WHERE M.BatchID = @BatchID
              AND M.IsSelected = 1
        )
        UPDATE M
        SET
            M.DisplaySequence = N.NewSequence,
            M.DisplayTransactionID =
                'SIM-' + RIGHT(
                    '000000' + CONVERT(VARCHAR(12), N.NewSequence),
                    6
                )
        FROM dbo.AdjustedReportTransactionMap M
        JOIN Numbered N
          ON N.BatchID = M.BatchID
         AND N.OriginalTransactionID = M.OriginalTransactionID
         AND N.ShopID = M.ShopID;

        COMMIT TRANSACTION;

        SELECT
            @BatchID AS BatchID,
            @Count AS ActualTransactionCount,
            @SelectedCount AS SelectedTransactionCount,
            @Count - @SelectedCount AS ExcludedTransactionCount;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
