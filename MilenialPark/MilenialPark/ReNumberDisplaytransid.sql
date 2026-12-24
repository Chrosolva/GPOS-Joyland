
USE WHNPOS;
GO

CREATE OR ALTER PROCEDURE dbo.RenumberAdjustedDisplayTransactionIDs
    @BatchID UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.AdjustedReportBatch
        WHERE BatchID = @BatchID
    )
        THROW 51001, 'Batch tidak ditemukan.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        ;WITH Parsed AS
        (
            SELECT
                M.BatchID,
                M.OriginalTransactionID,
                M.ShopID,
                M.DisplaySequence,

                LEFT(
                    M.OriginalTransactionID,
                    LEN(M.OriginalTransactionID) -
                    CHARINDEX(
                        '-',
                        REVERSE(M.OriginalTransactionID)
                    ) + 1
                ) AS Prefix,

                RIGHT(
                    M.OriginalTransactionID,
                    CHARINDEX(
                        '-',
                        REVERSE(M.OriginalTransactionID)
                    ) - 1
                ) AS Suffix

            FROM dbo.AdjustedReportTransactionMap M
            WHERE M.BatchID = @BatchID
              AND M.IsSelected = 1
        ),
        Numbered AS
        (
            SELECT
                P.*,
                LEN(P.Suffix) AS SuffixWidth,
                TRY_CONVERT(BIGINT, P.Suffix) AS OriginalNumber,

                ROW_NUMBER() OVER (
                    PARTITION BY P.ShopID, P.Prefix
                    ORDER BY
                        P.DisplaySequence,
                        P.OriginalTransactionID
                ) AS NewSequence

            FROM Parsed P
        ),
        Calculated AS
        (
            SELECT
                N.*,

                MIN(N.OriginalNumber) OVER (
                    PARTITION BY N.ShopID, N.Prefix
                ) AS StartingNumber

            FROM Numbered N
        )
        SELECT
            C.BatchID,
            C.OriginalTransactionID,
            C.ShopID,
            C.DisplaySequence,
            C.Prefix,
            C.SuffixWidth,
            C.OriginalNumber,
            C.StartingNumber,
            C.NewSequence,

            C.StartingNumber + C.NewSequence - 1
                AS NewNumber

        INTO #Renumbered
        FROM Calculated C;

        -- Validasi suffix harus berupa angka.
        IF EXISTS (
            SELECT 1
            FROM #Renumbered
            WHERE OriginalNumber IS NULL
               OR SuffixWidth < 1
               OR StartingNumber IS NULL
        )
        BEGIN
            THROW 51002,
                'Ada nomor transaksi dengan suffix tidak valid.',
                1;
        END;

        -- Hindari pemotongan digit jika melebihi lebar.
        IF EXISTS (
            SELECT 1
            FROM #Renumbered
            WHERE LEN(CONVERT(VARCHAR(30), NewNumber))
                  > SuffixWidth
        )
        BEGIN
            THROW 51003,
                'Nomor simulasi melebihi lebar suffix.',
                1;
        END;

        UPDATE M
        SET M.DisplayTransactionID =
            R.Prefix +
            RIGHT(
                REPLICATE('0', R.SuffixWidth) +
                CONVERT(VARCHAR(30), R.NewNumber),
                R.SuffixWidth
            )
        FROM dbo.AdjustedReportTransactionMap M
        INNER JOIN #Renumbered R
            ON R.BatchID = M.BatchID
           AND R.OriginalTransactionID =
               M.OriginalTransactionID
           AND R.ShopID = M.ShopID
        WHERE M.BatchID = @BatchID
          AND M.IsSelected = 1;

        COMMIT TRANSACTION;

        SELECT
            M.DisplaySequence,
            M.OriginalTransactionID,
            M.DisplayTransactionID,
            M.ShopID
        FROM dbo.AdjustedReportTransactionMap M
        WHERE M.BatchID = @BatchID
          AND M.IsSelected = 1
        ORDER BY M.DisplaySequence;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO
