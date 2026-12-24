using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using MilenialPark.Models;
using MilenialPark.Master;


namespace MilenialPark.Controller
{
    public class ControllerReport
    {
        #region properties

        public ClsCard objCard = new ClsCard();
        public ClsTransaction objTrans = new ClsTransaction();
        public string query;
        public DataTable dt;
        public DataRow dr;
        public DataSet ds;
        public string CardID;

        #endregion

        #region Constructor

        public ControllerReport()
        {

        }

        #endregion

        #region function

        public DataTable getdivider()
        {
            query = "Select * from WHNPOS.dbo.Divider";
            return ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
        }

        public void SetDivider(decimal value, bool active)
        {
            query = $" Update WHNPOS.dbo.Divider set dividervalue = {ClsFungsi.C2Q(value)}, active = {ClsFungsi.C2Q(active)} ";
            ClsStaticVariable.objConnection.objSqlServerIUDClass.ExecuteNonQuery(query);
        }

        //DONE
        public DataSet LoadTenantDailyTransactionPerShopID(string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = $"  Select * from WHNPOS.dbo.DailyDetailTransaction ( {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, {ClsFungsi.C2Q(ShopID)}) " +
                    " Order By TransactionID desc, TransactionDate, NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblDailyTenantPerShopID = new DataTable();
            TblDailyTenantPerShopID = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblDailyTenantPerShopID.TableName = "DailyTenantPerShopID";
            ds.Tables.Add(TblDailyTenantPerShopID);
            return ds;
        }

        public DataSet LoadTenantDailyTransactionPerShopIDM(string ShopID, DateTime StartDate, DateTime EndDate, decimal dividervalue)
        {
            query = $"  Select * from WHNPOS.dbo.DailyDetailTransactionM ( {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, {ClsFungsi.C2Q(ShopID)}, {ClsFungsi.C2Q(dividervalue)}) " +
                    " Order By TransactionID desc, TransactionDate, NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblDailyTenantPerShopID = new DataTable();
            TblDailyTenantPerShopID = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblDailyTenantPerShopID.TableName = "DailyTenantPerShopID";
            ds.Tables.Add(TblDailyTenantPerShopID);
            return ds;
        }


        public DataSet LoadCashierDailyTopUpTransactionPerShopID(string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = "  Select TR.TransactionID, TR.TransactionDate, TR.TotalAmount , TR.PaymentType, TR.CardID, C.CustomerName, TR.ShopID, SH.ShopName, " +
                    " TR.Remarks , TR.Subtotal, TR.PPN, TR.InitialBalance, TR.FinalBalance, " +
                    " TRD.NoUrut, TRD.ItemID, TRD.ItemName, TRD.Price, TRD.Qty from WHNPOS.dbo.Transaksi as TR left join WHNPOS.dbo.TransaksiDetail as TRD " +
                    " on TR.TransactionID = TRD.TransactionID left join WHNPOS.dbo.TblCard as C on TR.CardID = C.CardID " +
                    " left join WHNPOS.dbo.Shop as SH on TR.ShopID = SH.ShopID " +
                    $" where TR.ShopID = {ClsFungsi.C2Q(ShopID)} and TR.TransactionID like 'TRK%' " +
                    $" and TR.TransactionDate >= {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    $" and TR.TransactionDate <= {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    " Order By TR.TransactionID desc, TR.TransactionDate, TRD.NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblDailyTenantPerShopID = new DataTable();
            TblDailyTenantPerShopID = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblDailyTenantPerShopID.TableName = "DailyTenantPerShopID";
            ds.Tables.Add(TblDailyTenantPerShopID);
            return ds;
        }

        //DONE
        public DataSet LoadAllDailyTransactionTenant(DateTime StartDate, DateTime EndDate)
        {
            query = $" Select * from WHNPOS.dbo.GetALLTenantDailyTransaction({ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} ) where TransactionID like 'TRD%'  Order By TransactionID desc, TransactionDate, NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblDailyTenantPerShopID = new DataTable();
            TblDailyTenantPerShopID = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblDailyTenantPerShopID.TableName = "DailyTenantPerShopID";
            ds.Tables.Add(TblDailyTenantPerShopID);
            return ds;
        }

        // DONE
        public DataSet LoadAllMonthlyTransactionTenant(DateTime StartDate, DateTime EndDate)
        {
            query = $" Select Bulan, ShopID, ShopName, SUM(Qty) as ItemTerjual, Sum(SubTotal + PPNValue) as TotalPenjualan " +
                    $" from WHNPOS.dbo.GetTenantMonthlyTransactionALL('TRD%', {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}) Group By Bulan, ShopID, ShopName ";
            DataSet ds = new DataSet();
            DataTable TblGetMonthlyTenantTransactionALL = new DataTable();
            TblGetMonthlyTenantTransactionALL = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetMonthlyTenantTransactionALL.TableName = "GetMonthlyTenantTransactionALL";
            ds.Tables.Add(TblGetMonthlyTenantTransactionALL);
            return ds;
        }

        public DataSet LoadCashierDailyRefundTransactionPerShopID(string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = "  Select TR.TransactionID, TR.TransactionDate, TR.TotalAmount , TR.PaymentType, TR.CardID, C.CustomerName, TR.ShopID, SH.ShopName, " +
                    " TR.Remarks , TR.Subtotal, TR.PPN, TR.InitialBalance, TR.FinalBalance, " +
                    " TRD.NoUrut, TRD.ItemID, TRD.ItemName, TRD.Price, TRD.Qty from WHNPOS.dbo.Transaksi as TR left join WHNPOS.dbo.TransaksiDetail as TRD " +
                    " on TR.TransactionID = TRD.TransactionID left join WHNPOS.dbo.TblCard as C on TR.CardID = C.CardID " +
                    " left join WHNPOS.dbo.Shop as SH on TR.ShopID = SH.ShopID " +
                    $" where TR.ShopID = {ClsFungsi.C2Q(ShopID)} and TR.TransactionID like 'TRR%' " +
                    $" and TR.TransactionDate >= {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    $" and TR.TransactionDate <= {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    " Order By TR.TransactionID desc, TR.TransactionDate, TRD.NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblDailyTenantPerShopID = new DataTable();
            TblDailyTenantPerShopID = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblDailyTenantPerShopID.TableName = "DailyTenantPerShopID";
            ds.Tables.Add(TblDailyTenantPerShopID);
            return ds;
        }

        //DONE
        public DataSet LoadTenantMonthLyTransactionPerShopID(string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = $" Select Bulan, ShopID, ShopName, PPN, ItemName, Price, Sum(Qty) as Qty from WHNPOS.dbo.GetTenantMonthlyTransaction( {ClsFungsi.C2Q(ShopID)} , {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} ) Group By ItemName, Bulan, ShopID, ShopName, PPN, Price Order By ItemName";
            DataSet ds = new DataSet();
            DataTable TblGetTenantMonthlyTransaction = new DataTable();
            TblGetTenantMonthlyTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTenantMonthlyTransaction.TableName = "GetTenantMonthlyTransaction";
            ds.Tables.Add(TblGetTenantMonthlyTransaction);
            return ds;
        }

        public DataSet LoadTenantMonthLyTransactionPerShopIDM(string ShopID, DateTime StartDate, DateTime EndDate, decimal divider)
        {
            query = $" Select Bulan, ShopID, ShopName, PPN, ItemName, Price, Sum(Qty) as Qty from WHNPOS.dbo.GetTenantMonthlyTransactionM( {ClsFungsi.C2Q(ShopID)} , {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, {ClsFungsi.C2Q(divider)} ) Group By ItemName, Bulan, ShopID, ShopName, PPN, Price Order By ItemName";
            DataSet ds = new DataSet();
            DataTable TblGetTenantMonthlyTransaction = new DataTable();
            TblGetTenantMonthlyTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTenantMonthlyTransaction.TableName = "GetTenantMonthlyTransaction";
            ds.Tables.Add(TblGetTenantMonthlyTransaction);
            return ds;
        }

        //DONE
        public DataSet LoadYearlyTransactionPerTenant(string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = $"Select * from WHNPOS.dbo.GetTenantsYearlyTransaction('TRD%', {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}) where ShopID = {ClsFungsi.C2Q(ShopID)} ";
            DataSet ds = new DataSet();
            DataTable TblGetTenantsYearlyTransaction = new DataTable();
            TblGetTenantsYearlyTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTenantsYearlyTransaction.TableName = "GetTenantsYearlyTransaction";
            ds.Tables.Add(TblGetTenantsYearlyTransaction);
            return ds;
        }

        public DataSet LoadYearlyTransactionPerTenantM(string ShopID, DateTime StartDate, DateTime EndDate, decimal divider)
        {
            query = $"Select * from WHNPOS.dbo.GetTenantsYearlyTransactionM('TRD%', {ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, {ClsFungsi.C2Q(divider)}) where ShopID = {ClsFungsi.C2Q(ShopID)} ";
            DataSet ds = new DataSet();
            DataTable TblGetTenantsYearlyTransaction = new DataTable();
            TblGetTenantsYearlyTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTenantsYearlyTransaction.TableName = "GetTenantsYearlyTransaction";
            ds.Tables.Add(TblGetTenantsYearlyTransaction);
            return ds;
        }

        //DONE
        public DataSet LoadCardTransactionAll(DateTime StartDate, DateTime EndDate)
        {
            query = $"   Select * from WHNPOS.dbo.GetCardTransactionAll({ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} ) Order By  TransactionDate desc, CardID, TransactionID ";
            DataSet ds = new DataSet();
            DataTable TblGetCardTransactionAll = new DataTable();
            TblGetCardTransactionAll = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetCardTransactionAll.TableName = "GetCardTransactionAll";
            ds.Tables.Add(TblGetCardTransactionAll);
            return ds;
        }

        //DONE
        public DataSet LoadCardTransactionPerCardID(DateTime StartDate, DateTime EndDate, string CardID)
        {
            query = $"   Select * from WHNPOS.dbo.GetCardTransactionPerCardID({ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, {ClsFungsi.C2Q(CardID)} ) Order By  TransactionDate desc, CardID, TransactionID ";
            DataSet ds = new DataSet();
            DataTable TblGetCardTransactionAll = new DataTable();
            TblGetCardTransactionAll = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetCardTransactionAll.TableName = "GetCardTransactionAll";
            ds.Tables.Add(TblGetCardTransactionAll);
            return ds;
        }

        public DataSet LoadTransactionReceipt(string TransactionID, string ShopID, DateTime StartDate, DateTime EndDate)
        {
            query = $" Select * from WHNPOS.dbo.GetTransaction({ClsFungsi.C2Q(TransactionID)},{ClsFungsi.C2Q(ShopID)},{ClsFungsi.C2QTime(Convert.ToDateTime(StartDate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} )   Order By TransactionID desc, TransactionDate, NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblGetTransaction = new DataTable();
            TblGetTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTransaction.TableName = "GetTransaction";
            ds.Tables.Add(TblGetTransaction);
            return ds;
        }


        public DataSet LoadTransactionReceipt2(
            string TransactionID,
            string ShopID,
            DateTime StartDate,
            DateTime EndDate)
        {
            string sub3 = TransactionID.Length >= 3
                ? TransactionID.Substring(0, 3).ToUpperInvariant()
                : "";

            bool isTicket = sub3 == "TRT" || sub3 == "EX-";

            string id = ClsFungsi.C2Q(TransactionID);
            string shop = ClsFungsi.C2Q(ShopID);
            string start = ClsFungsi.C2QTime(StartDate);
            string end = ClsFungsi.C2QTime(EndDate);

            if (isTicket)
            {
                // Ambil header dari fungsi tiket.
                // Gabungkan detail tiket dan detail ordinary.
                query = $@"
WITH TicketData AS
(
    SELECT *
    FROM WHNPOS.dbo.GetTransactionTicket(
        {id}, {shop}, {start}, {end}
    )
),
ReceiptHeader AS
(
    SELECT TOP (1)
        TransactionID,
        TransactionDate,
        TotalAmount,
        PaymentType,
        CardID,
        CustomerName,
        ShopID,
        Remarks,
        Subtotal,
        PPN,
        InitialBalance,
        FinalBalance
    FROM TicketData
),
AllItems AS
(
    SELECT
        ItemID,
        ItemName,
        Price,
        Qty
    FROM TicketData
    WHERE ItemID IS NOT NULL

    UNION ALL

    SELECT
        ItemID,
        ItemName,
        Price,
        Qty
    FROM WHNPOS.dbo.TransaksiDetail
    WHERE TransactionID = {id}
),
GroupedItems AS
(
    SELECT
        ItemID,
        ItemName,
        Price,
        SUM(Qty) AS Qty
    FROM AllItems
    GROUP BY
        ItemID,
        ItemName,
        Price
)
SELECT
    H.TransactionID,
    H.TransactionDate,
    H.TotalAmount,
    H.PaymentType,
    H.CardID,
    H.CustomerName,
    H.ShopID,
    H.Remarks,
    H.Subtotal,
    H.PPN,
    H.InitialBalance,
    H.FinalBalance,
    D.ItemID,
    D.ItemName,
    ISNULL(D.Price, 0) AS Price,
    ISNULL(D.Qty, 0) AS Qty
FROM ReceiptHeader H
LEFT JOIN GroupedItems D ON 1 = 1
ORDER BY D.ItemName";
            }
            else
            {
                // Transaksi selain tiket tetap menggunakan
                // mekanisme sebelumnya.
                query = $@"
SELECT
    TransactionID,
    TransactionDate,
    TotalAmount,
    PaymentType,
    CardID,
    CustomerName,
    ShopID,
    Remarks,
    Subtotal,
    PPN,
    InitialBalance,
    FinalBalance,
    ItemID,
    ItemName,
    Price,
    SUM(Qty) AS Qty
FROM WHNPOS.dbo.GetTransaction(
    {id}, {shop}, {start}, {end}
)
GROUP BY
    TransactionID,
    TransactionDate,
    TotalAmount,
    PaymentType,
    CardID,
    CustomerName,
    ShopID,
    Remarks,
    Subtotal,
    PPN,
    InitialBalance,
    FinalBalance,
    ItemID,
    ItemName,
    Price";
            }

            DataTable result =
                ClsStaticVariable.objConnection
                    .objsqlconnection.Filldatatable(query);

            result.TableName = "GetTransaction";

            DataSet resultDataSet = new DataSet();
            resultDataSet.Tables.Add(result);

            return resultDataSet;
        }


        public DataSet LoadTransactionReceipt2(string TransactionID)
        {
            query = $" Select * from WHNPOS.dbo.GetTransactionWTHDate({ClsFungsi.C2Q(TransactionID)}) " +
                    $"    Order By TransactionID desc, TransactionDate, NoUrut ";
            DataSet ds = new DataSet();
            DataTable TblGetTransaction = new DataTable();
            TblGetTransaction = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetTransaction.TableName = "GetTransaction";
            ds.Tables.Add(TblGetTransaction);
            return ds;
        }

        //DONE
        public DataSet LoadSummaryHarianAllTenant(DateTime Startdate, DateTime EndDate)
        {
            query = $" Select NoUrut, ShopID, ShopName, CardID, CustomerName, SUM(JumlahItemTerjual) as JumlahItemTerjual, SUM(Penjualan) as Penjualan from WHNPOS.dbo.GetSummaryPenjualan({ClsFungsi.C2QTime(Convert.ToDateTime(Startdate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , {ClsFungsi.C2Q("TRD%")}, {ClsFungsi.C2Q("TRC%")}) group by NoUrut, ShopID, ShopName, CardID, CustomerName";
            DataSet ds = new DataSet();
            DataTable TbGetSummaryPenjualan = new DataTable();
            TbGetSummaryPenjualan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TbGetSummaryPenjualan.TableName = "GetSummaryPenjualan";
            ds.Tables.Add(TbGetSummaryPenjualan);
            return ds;
        }

        public DataSet LoadSummaryHarianPerTenant(DateTime Startdate, DateTime EndDate, string ShopID)
        {
            query = $" Select NoUrut, ShopID, ShopName, CardID, CustomerName, SUM(JumlahItemTerjual) as JumlahItemTerjual, SUM(Penjualan) as Penjualan from WHNPOS.dbo.GetSummaryPenjualan({ClsFungsi.C2QTime(Convert.ToDateTime(Startdate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , {ClsFungsi.C2Q("TRD%")}, {ClsFungsi.C2Q("TRC%")}) where ShopID = {ClsFungsi.C2Q(ShopID)} group by NoUrut, ShopID, ShopName, CardID, CustomerName";
            DataSet ds = new DataSet();
            DataTable TbGetSummaryPenjualan = new DataTable();
            TbGetSummaryPenjualan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TbGetSummaryPenjualan.TableName = "GetSummaryPenjualan";
            ds.Tables.Add(TbGetSummaryPenjualan);
            return ds;
        }

        public DataSet LoadSummaryHarianAllCashier(DateTime Startdate, DateTime EndDate)
        {
            query = $"  Select NoUrut, ShopID, ShopName, CardID, CustomerName, SUM(JumlahItemTerjual) as JumlahItemTerjual, SUM(Penjualan) as Penjualan from WHNPOS.dbo.GetSummaryPenjualan({ClsFungsi.C2QTime(Convert.ToDateTime(Startdate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , {ClsFungsi.C2Q("TRK%")}, {ClsFungsi.C2Q("TRK%")}) group by NoUrut, ShopID, ShopName, CardID, CustomerName";
            DataSet ds = new DataSet();
            DataTable TbGetSummaryPenjualan = new DataTable();
            TbGetSummaryPenjualan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TbGetSummaryPenjualan.TableName = "GetSummaryPenjualan";
            ds.Tables.Add(TbGetSummaryPenjualan);
            return ds;
        }

        public DataSet LoadSummaryHarianRefundAllCashier(DateTime Startdate, DateTime EndDate)
        {
            query = $" Select NoUrut, ShopID, ShopName, CardID, CustomerName, SUM(JumlahItemTerjual) as JumlahItemTerjual, SUM(Penjualan) as Penjualan from WHNPOS.dbo.GetSummaryPenjualan({ClsFungsi.C2QTime(Convert.ToDateTime(Startdate.ToString("dd/M/yyyy HH:mm:ss tt")))}, " +
                    $" {ClsFungsi.C2QTime(Convert.ToDateTime(EndDate.ToString("dd/M/yyyy HH:mm:ss tt")))} , {ClsFungsi.C2Q("TRR%")}, {ClsFungsi.C2Q("TRR%")}) group by NoUrut, ShopID, ShopName, CardID, CustomerName";
            DataSet ds = new DataSet();
            DataTable TbGetSummaryPenjualan = new DataTable();
            TbGetSummaryPenjualan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TbGetSummaryPenjualan.TableName = "GetSummaryPenjualan";
            ds.Tables.Add(TbGetSummaryPenjualan);
            return ds;
        }

        public DataSet LoadSummaryKartuAllCustomerBulanan(DateTime StartDate, DateTime EndDate)
        {
            query = $" select * from WHNPOS.dbo.GetSummaryKartuBulanan({ClsFungsi.C2QTime(StartDate)}, " +
                    $" {ClsFungsi.C2QTime(EndDate)})";
            DataSet ds = new DataSet();
            DataTable TblGetSummarykartuBulanan = new DataTable();
            TblGetSummarykartuBulanan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetSummarykartuBulanan.TableName = "GetSummaryKartuBulanan";
            ds.Tables.Add(TblGetSummarykartuBulanan);
            return ds;
        }

        public DataSet LoadSummaryKartuAllCustomerTahunan(DateTime StartDate, DateTime EndDate)
        {
            query = $" select * from WHNPOS.dbo.GetSummaryKartuTahunan({ClsFungsi.C2QTime(StartDate)}, " +
                    $" {ClsFungsi.C2QTime(EndDate)})";
            DataSet ds = new DataSet();
            DataTable TblGetSummarykartuTahunan = new DataTable();
            TblGetSummarykartuTahunan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblGetSummarykartuTahunan.TableName = "GetSummaryKartuTahunan";
            ds.Tables.Add(TblGetSummarykartuTahunan);
            return ds;
        }

        public DataSet LoadSummaryBulanan(DateTime StartDate, DateTime EndDate)
        {
            query = $" select * from WHNPOS.dbo.GetSummaryBulanan({ClsFungsi.C2QTime(StartDate)}, " +
                    $" {ClsFungsi.C2QTime(EndDate)})";
            DataSet ds = new DataSet();
            DataTable TblSummaryBulanan = new DataTable();
            TblSummaryBulanan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblSummaryBulanan.TableName = "GetSummaryBulanan";
            ds.Tables.Add(TblSummaryBulanan);
            return ds;
        }

        public DataSet LoadSummaryTahunan(DateTime StartDate, DateTime EndDate)
        {
            query = $" select * from WHNPOS.dbo.GetSummaryTahunan({ClsFungsi.C2QTime(StartDate)}, " +
                    $" {ClsFungsi.C2QTime(EndDate)})";
            DataSet ds = new DataSet();
            DataTable TblSummaryTahunan = new DataTable();
            TblSummaryTahunan = ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
            TblSummaryTahunan.TableName = "GetSummaryTahunan";
            ds.Tables.Add(TblSummaryTahunan);
            return ds;
        }

        public DataSet LoadPenjualan(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT * " +
                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                "AND ISNULL(TransactionType, '') <> 'TOP-UP' " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +
                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "ORDER BY TransactionDate, TransactionID, NoUrut";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetUnionTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public DataSet LoadPendapatan(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT * " +
                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +

                "AND ISNULL(PaymentType, '') <> 'CARD' " +

                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "ORDER BY TransactionDate, TransactionID, NoUrut";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetUnionTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public DataSet LoadPendapatanGroup(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT " +
                "TransactionID, " +
                "PaymentType, " +
                "CardID, " +
                "UserID, " +
                "CustomerName, " +
                "TransactionType, " +
                "ItemName, " +
                "Price, " +
                "SUM(Qty) AS Jumlah, " +
                "SUM(Price * Qty) AS Subtotal, " +
                "Remarks " +

                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +

                "AND ISNULL(PaymentType, '') <> 'CARD' " +

                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "GROUP BY " +
                "TransactionID, " +
                "PaymentType, " +
                "CardID, " +
                "UserID, " +
                "CustomerName, " +
                "TransactionType, " +
                "ItemName, " +
                "Price, " +
                "Remarks " +

                "ORDER BY TransactionID, ItemName";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetGroupTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public DataSet LoadPenjualanGroup(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT " +
                "TransactionID, " +
                "PaymentType, " +
                "CardID, " +
                "UserID, " +
                "CustomerName, " +
                "TransactionType, " +
                "ItemName, " +
                "Price, " +
                "SUM(Qty) AS Jumlah, " +
                "SUM(Price * Qty) AS Subtotal, " +
                "Remarks " +

                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                "AND ISNULL(TransactionType, '') <> 'TOP-UP' " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +
                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "GROUP BY " +
                "TransactionID, " +
                "PaymentType, " +
                "CardID, " +
                "UserID, " +
                "CustomerName, " +
                "TransactionType, " +
                "ItemName, " +
                "Price, " +
                "Remarks " +

                "ORDER BY TransactionID, ItemName";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetGroupTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public DataSet LoadPenjualanSummary(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName, " +
                "Price, " +
                "SUM(Qty) AS Jumlah, " +
                "SUM(Price * Qty) AS Subtotal " +

                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                "AND ISNULL(TransactionType, '') <> 'TOP-UP' " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +
                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "GROUP BY " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName, " +
                "Price " +

                "ORDER BY " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetSummaryTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public DataSet LoadPendapatanSummary(
    DateTime start,
    DateTime end,
    string transactionType,
    string paymentType,
    string shopID,
    string userID,
    string remarks)
        {
            query =
                "SELECT " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName, " +
                "Price, " +
                "SUM(Qty) AS Jumlah, " +
                "SUM(Price * Qty) AS Subtotal " +

                "FROM WHNPOS.dbo.GetUnionTransaction() " +

                $"WHERE TransactionDate >= {ClsFungsi.C2QTime(start)} " +
                $"AND TransactionDate <= {ClsFungsi.C2QTime(end)} " +

                $"AND ISNULL(TransactionType, '') LIKE {ClsFungsi.C2Q(transactionType)} " +

                "AND ISNULL(PaymentType, '') <> 'CARD' " +

                $"AND ISNULL(PaymentType, '') LIKE {ClsFungsi.C2Q(paymentType)} " +
                $"AND ISNULL(ShopID, '') LIKE {ClsFungsi.C2Q(shopID)} " +
                $"AND ISNULL(UserID, '') LIKE {ClsFungsi.C2Q(userID)} " +
                $"AND ISNULL(Remarks, '') LIKE {ClsFungsi.C2Q(remarks)} " +

                "GROUP BY " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName, " +
                "Price " +

                "ORDER BY " +
                "TransactionType, " +
                "PaymentType, " +
                "UserID, " +
                "ItemName";

            DataTable table =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            table.TableName = "GetSummaryTransaction";

            DataSet result = new DataSet();
            result.Tables.Add(table);

            return result;
        }

        public void ApplyReportAdjustment(
    DataSet dataSet,
    ReportAdjustmentOptions options)
        {
            if (dataSet == null ||
                options == null ||
                !options.Enabled ||
                options.Percentage <= 0M)
            {
                return;
            }

            if (options.Percentage > 100M)
            {
                throw new ArgumentOutOfRangeException(
                    "Percentage",
                    "Adjustment percentage cannot exceed 100%."
                );
            }

            foreach (DataTable table in dataSet.Tables)
            {
                ApplyAdjustmentToTable(
                    table,
                    options
                );
            }
        }


        private void ApplyAdjustmentToTable(
            DataTable table,
            ReportAdjustmentOptions options)
        {
            if (table == null)
                return;

            // Supports detail reports (Qty) and
            // grouped/summary reports (Jumlah).
            string qtyColumn = null;

            if (table.Columns.Contains("Qty"))
                qtyColumn = "Qty";
            else if (table.Columns.Contains("Jumlah"))
                qtyColumn = "Jumlah";

            if (qtyColumn == null)
                return;

            decimal multiplier =
                1M - (options.Percentage / 100M);

            // Preserve original values.
            EnsureOriginalColumn(
                table,
                qtyColumn,
                "ActualQty"
            );

            EnsureOriginalColumn(
                table,
                "Price",
                "ActualPrice"
            );

            EnsureOriginalColumn(
                table,
                "Subtotal",
                "ActualSubtotal"
            );

            foreach (DataRow row in table.Rows)
            {
                if (row[qtyColumn] == DBNull.Value)
                    continue;

                decimal originalQty =
                    Convert.ToDecimal(row[qtyColumn]);

                decimal adjustedQty = RoundValue(
                    originalQty * multiplier,
                    options.RoundingMode
                );

                // Adjust quantity only.
                row[qtyColumn] = adjustedQty;

                // Price is NEVER modified.
                // Recalculate subtotal from original price.
                if (table.Columns.Contains("Price") &&
                    table.Columns.Contains("Subtotal") &&
                    row["Price"] != DBNull.Value)
                {
                    decimal originalPrice =
                        Convert.ToDecimal(row["Price"]);

                    row["Subtotal"] =
                        adjustedQty * originalPrice;
                }
            }
        }


        private void EnsureOriginalColumn(
    DataTable table,
    string sourceColumn,
    string originalColumn)
        {
            if (!table.Columns.Contains(sourceColumn))
                return;

            if (!table.Columns.Contains(originalColumn))
            {
                table.Columns.Add(
                    originalColumn,
                    typeof(decimal)
                );
            }

            foreach (DataRow row in table.Rows)
            {
                if (row[sourceColumn] == DBNull.Value)
                    continue;

                row[originalColumn] =
                    Convert.ToDecimal(
                        row[sourceColumn]
                    );
            }
        }

        private void AdjustColumn(
    DataTable table,
    string columnName,
    ReportAdjustmentOptions options)
        {
            if (!table.Columns.Contains(columnName))
                return;

            decimal multiplier =
                1M - (options.Percentage / 100M);

            foreach (DataRow row in table.Rows)
            {
                if (row[columnName] == DBNull.Value)
                    continue;

                decimal originalValue =
                    Convert.ToDecimal(
                        row[columnName]
                    );

                decimal adjustedValue =
                    originalValue * multiplier;

                row[columnName] =
                    RoundValue(
                        adjustedValue,
                        options.RoundingMode
                    );
            }
        }

        private decimal RoundValue(
    decimal value,
    ReportRoundingMode roundingMode)
        {
            switch (roundingMode)
            {
                case ReportRoundingMode.Down:
                    return Math.Floor(value);

                case ReportRoundingMode.Up:
                    return Math.Ceiling(value);

                case ReportRoundingMode.Nearest:
                    return Math.Round(
                        value,
                        0,
                        MidpointRounding.AwayFromZero
                    );

                case ReportRoundingMode.None:
                default:
                    return value;
            }
        }



        public Guid GenerateAdjustedBatch(
            DateTime start,
            DateTime end,
            decimal percentage,
            string category,
            string transactionType,
            string paymentType,
            string shopID,
            string userID,
            string remarks,
            string createdBy)
        {
            string connectionString =
                ClsStaticVariable.objConnection.connectionstring;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string WHNPOS belum tersedia."
                );
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(
                "dbo.GenerateAdjustedReportBatch", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;

                cmd.Parameters.Add(
                    "@StartDate", SqlDbType.DateTime2
                ).Value = start;

                cmd.Parameters.Add(
                    "@EndDate", SqlDbType.DateTime2
                ).Value = end;

                SqlParameter percentParam = cmd.Parameters.Add(
                    "@Percentage", SqlDbType.Decimal
                );

                percentParam.Precision = 5;
                percentParam.Scale = 2;
                percentParam.Value = percentage;

                cmd.Parameters.Add(
                    "@ReportCategory", SqlDbType.VarChar, 20
                ).Value = category;

                cmd.Parameters.Add(
                    "@TransactionType", SqlDbType.NVarChar, 100
                ).Value = transactionType ?? "%%";

                cmd.Parameters.Add(
                    "@PaymentType", SqlDbType.NVarChar, 100
                ).Value = paymentType ?? "%%";

                cmd.Parameters.Add(
                    "@ShopID", SqlDbType.NVarChar, 100
                ).Value = shopID ?? "%%";

                cmd.Parameters.Add(
                    "@UserID", SqlDbType.NVarChar, 100
                ).Value = userID ?? "%%";

                cmd.Parameters.Add(
                    "@Remarks", SqlDbType.NVarChar, 500
                ).Value = remarks ?? "%%";

                cmd.Parameters.Add(
                    "@CreatedBy", SqlDbType.NVarChar, 100
                ).Value = createdBy ?? "";

                DataTable result = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(result);
                }

                if (result.Rows.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Stored procedure tidak mengembalikan Batch ID."
                    );
                }

                if (!result.Columns.Contains("BatchID"))
                {
                    throw new InvalidOperationException(
                        "Kolom BatchID tidak ditemukan pada hasil Generate."
                    );
                }

                return Guid.Parse(
                    result.Rows[0]["BatchID"].ToString()
                );
            }
        }



        public DataTable GetAdjustedBatchInfo(Guid batchID)
        {
            string sql = @"
        SELECT
            BatchID,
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
        FROM WHNPOS.dbo.AdjustedReportBatch
        WHERE BatchID = @BatchID";

            string connectionString =
                ClsStaticVariable.objConnection.connectionstring;

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@BatchID",
                    SqlDbType.UniqueIdentifier
                ).Value = batchID;

                DataTable result = new DataTable();

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    adapter.Fill(result);
                }

                return result;
            }
        }



        public DataSet LoadAdjustedReport(
            Guid batchID,
            int reportType)
        {
            if (reportType < 0 || reportType > 7)
            {
                throw new ArgumentOutOfRangeException(
                    "reportType",
                    "Jenis laporan tidak valid."
                );
            }

            string id = ClsFungsi.C2Q(batchID.ToString());

            string expectedCategory =
                (reportType == 0 ||
                 reportType == 1 ||
                 reportType == 4 ||
                 reportType == 6)
                ? "PENDAPATAN"
                : "PENJUALAN";

            // Filter kategori adalah pertahanan tambahan:
            // batch Pendapatan tidak boleh dipakai oleh Penjualan.
            string category = ClsFungsi.C2Q(expectedCategory);

            string source = $@"
        FROM WHNPOS.dbo.GetUnionTransaction() X
        INNER JOIN WHNPOS.dbo.AdjustedReportTransactionMap M
            ON M.OriginalTransactionID = X.TransactionID
           AND M.ShopID = X.ShopID
        INNER JOIN WHNPOS.dbo.AdjustedReportBatch B
            ON B.BatchID = M.BatchID
        WHERE M.BatchID = {id}
          AND M.IsSelected = 1
          AND B.ReportCategory = {category}
          AND X.TransactionDate >= B.StartDate
          AND X.TransactionDate <= B.EndDate
          AND ISNULL(X.TransactionType, '') LIKE
              B.TransactionTypeFilter
          AND ISNULL(X.PaymentType, '') LIKE
              B.PaymentTypeFilter
          AND ISNULL(X.ShopID, '') LIKE
              B.ShopIDFilter
          AND ISNULL(X.UserID, '') LIKE
              B.UserIDFilter
          AND ISNULL(X.Remarks, '') LIKE
              B.RemarksFilter";

            string datasetName;

            // DETAIL
            if (reportType == 0 || reportType == 2)
            {
                query = $@"
                    SELECT
                        X.*,
                        M.DisplayTransactionID AS DisplayTransactionID
                    {source}
                    ORDER BY
                        M.DisplaySequence,
                        X.TransactionDate,
                        X.NoUrut";

                datasetName = "GetUnionTransaction";
            }
            // GROUP
            else if (reportType == 1 || reportType == 3)
            {
                query = $@"
            SELECT
                 X.TransactionID,
                MAX(M.DisplayTransactionID) AS DisplayTransactionID,
                X.PaymentType,
                X.CardID,
                X.UserID,
                X.CustomerName,
                X.TransactionType,
                X.ItemName,
                X.Price,
                SUM(X.Qty) AS Jumlah,
                SUM(X.Price * X.Qty) AS Subtotal,
                X.Remarks
            {source}
            GROUP BY
                X.TransactionID,
                X.PaymentType,
                X.CardID,
                X.UserID,
                X.CustomerName,
                X.TransactionType,
                X.ItemName,
                X.Price,
                X.Remarks
            ORDER BY
                MIN(M.DisplaySequence),
                X.TransactionID,
                X.ItemName";

                datasetName = "GetGroupTransaction";
            }
            // SUMMARY DAN SHIFT SUMMARY
            else
            {
                query = $@"
            SELECT
                X.TransactionType,
                X.PaymentType,
                X.UserID,
                X.ItemName,
                X.Price,
                SUM(X.Qty) AS Jumlah,
                SUM(X.Price * X.Qty) AS Subtotal
            {source}
            GROUP BY
                X.TransactionType,
                X.PaymentType,
                X.UserID,
                X.ItemName,
                X.Price
            ORDER BY
                X.TransactionType,
                X.PaymentType,
                X.UserID,
                X.ItemName";

                datasetName = "GetSummaryTransaction";
            }


            DataTable result =
                ClsStaticVariable.objConnection
                    .objsqlconnection
                    .Filldatatable(query);

            // Untuk laporan Detail dan Group,
            // gunakan nomor simulasi pada dataset Crystal Reports.
            if (result.Columns.Contains("DisplayTransactionID") &&
                result.Columns.Contains("TransactionID"))
            {
                foreach (DataRow row in result.Rows)
                {
                    if (row["DisplayTransactionID"] != DBNull.Value)
                    {
                        row["TransactionID"] =
                            Convert.ToString(row["DisplayTransactionID"]);
                    }
                }

                // Kolom tambahan tidak diperlukan di template .rpt.
                result.Columns.Remove("DisplayTransactionID");
            }

            result.TableName = datasetName;

            DataSet reportData = new DataSet();
            reportData.Tables.Add(result);

            return reportData;

        }


        #endregion
    }
}
