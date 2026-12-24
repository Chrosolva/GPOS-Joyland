
USE WHNPOS;
GO

CREATE OR ALTER PROCEDURE dbo.GenerateAdjustedReportBatch
    @StartDate DATETIME2(0),
    @EndDate DATETIME2(0),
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

    IF @StartDate >= @EndDate
        THROW 50001, 'Periode tidak valid.', 1;

    IF @Percentage IS NULL
       OR @Percentage NOT BETWEEN 0 AND 100
        THROW 50002, 'Percentage harus 0-100.', 1;

    IF @ReportCategory IS NULL
       OR @ReportCategory NOT IN ('PENDAPATAN', 'PENJUALAN')
        THROW 50003, 'Kategori laporan tidak valid.', 1;

    SET @TransactionType = ISNULL(@TransactionType, '%%');
    SET @PaymentType = ISNULL(@PaymentType, '%%');
    SET @ShopID = ISNULL(@ShopID, '%%');
    SET @UserID = ISNULL(@UserID, '%%');
    SET @Remarks = ISNULL(@Remarks, '%%');

    DECLARE @BatchID UNIQUEIDENTIFIER = NEWID();
    DECLARE @ActualCount INT = 0;
    DECLARE @ExcludedCount INT = 0;
    DECLARE @SelectedCount INT = 0;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- 1. Kumpulkan transaksi unik.
        -- EndDate bersifat eksklusif.
        SELECT
            X.TransactionID,
            X.ShopID,
            MIN(X.TransactionDate) AS TransactionDate
        INTO #Candidates
        FROM dbo.GetUnionTransaction() X
        WHERE X.TransactionDate >= @StartDate
          AND X.TransactionDate < @EndDate

          AND ISNULL(X.TransactionType, '')
              LIKE @TransactionType

          AND ISNULL(X.PaymentType, '')
              LIKE @PaymentType

          AND ISNULL(X.ShopID, '')
              LIKE @ShopID

          AND ISNULL(X.UserID, '')
              LIKE @UserID

          AND ISNULL(X.Remarks, '')
              LIKE @Remarks

          AND (
                (
                    @ReportCategory = 'PENJUALAN'
                    AND ISNULL(X.TransactionType, '') <> 'TOP-UP'
                )
                OR
                (
                    @ReportCategory = 'PENDAPATAN'
                    AND ISNULL(X.PaymentType, '') <> 'CARD'
                )
          )

          AND X.TransactionID IS NOT NULL
          AND X.ShopID IS NOT NULL

        GROUP BY
            X.TransactionID,
            X.ShopID;

        CREATE UNIQUE CLUSTERED INDEX IX_Candidate
        ON #Candidates(TransactionID, ShopID);

        -- 2. Hitung transaksi untuk simulasi.
        SELECT @ActualCount = COUNT(*)
        FROM #Candidates;

        SET @ExcludedCount = CONVERT(
            INT,
            ROUND(
                @ActualCount * @Percentage / 100.0,
                0
            )
        );

        SET @SelectedCount = @ActualCount - @ExcludedCount;

        -- 3. Randomisasi satu kali per batch.
        SELECT
            C.TransactionID,
            C.ShopID,
            C.TransactionDate,
            ROW_NUMBER() OVER (
                ORDER BY NEWID()
            ) AS RandomSequence
        INTO #Randomized
        FROM #Candidates C;

        -- 4. Simpan metadata batch.
        INSERT INTO dbo.AdjustedReportBatch
        (
            BatchID,
            CreatedBy,
            StartDate,
            EndDate,
            AdjustmentPercentage,
            ReportCategory,
            TransactionTypeFilter,
            PaymentTypeFilter,
            ShopIDFilter,
            UserIDFilter,
            RemarksFilter,
            ActualTransactionCount,
            SelectedTransactionCount
        )
        VALUES
        (
            @BatchID,
            @CreatedBy,
            @StartDate,
            @EndDate,
            @Percentage,
            @ReportCategory,
            @TransactionType,
            @PaymentType,
            @ShopID,
            @UserID,
            @Remarks,
            @ActualCount,
            @SelectedCount
        );

        -- 5. Simpan hasil pemilihan dan pengecualian.
        INSERT INTO dbo.AdjustedReportTransactionMap
        (
            BatchID,
            OriginalTransactionID,
            ShopID,
            IsSelected
        )
        SELECT
            @BatchID,
            R.TransactionID,
            R.ShopID,
            CASE
                WHEN R.RandomSequence <= @SelectedCount
                    THEN 1
                ELSE 0
            END
        FROM #Randomized R;

        -- 6. Beri nomor urut tampilan simulasi.
        -- ID transaksi asli tidak berubah.
        ;WITH SortedSelection AS
        (
            SELECT
                R.TransactionID,
                R.ShopID,
                ROW_NUMBER() OVER (
                    ORDER BY
                        R.TransactionDate,
                        R.TransactionID,
                        R.ShopID
                ) AS DisplaySequence
            FROM #Randomized R
            WHERE R.RandomSequence <= @SelectedCount
        )
        UPDATE M
        SET
            M.DisplaySequence = S.DisplaySequence,
            M.DisplayTransactionID =
                CONCAT(
                    'SIM-',
                    RIGHT(
                        '0000000000' +
                        CAST(S.DisplaySequence AS VARCHAR(20)),
                        10
                    )
                )
        FROM dbo.AdjustedReportTransactionMap M
        INNER JOIN SortedSelection S
            ON S.TransactionID = M.OriginalTransactionID
           AND S.ShopID = M.ShopID
        WHERE M.BatchID = @BatchID
          AND M.IsSelected = 1;

        -- 7. Pastikan jumlah sesuai.
        IF (
            SELECT COUNT(*)
            FROM dbo.AdjustedReportTransactionMap
            WHERE BatchID = @BatchID
              AND IsSelected = 1
        ) <> @SelectedCount
        BEGIN
            THROW 50004,
                'Jumlah transaksi simulasi tidak sesuai.',
                1;
        END;

        COMMIT TRANSACTION;

        -- 8. Kembalikan ringkasan Generate.
        SELECT
            @BatchID AS BatchID,
            @ActualCount AS ActualTransactionCount,
            @SelectedCount AS SelectedTransactionCount,
            @ExcludedCount AS ExcludedTransactionCount,
            @Percentage AS AdjustmentPercentage,
            @StartDate AS StartDate,
            @EndDate AS EndDate;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
