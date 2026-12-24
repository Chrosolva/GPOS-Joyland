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
    public class ControllerCard
    {
        #region properties

        public ClsCard objCard = new ClsCard();
        public ClsTransaction objTrans = new ClsTransaction();
        public string query;
        public DataTable dt;
        public DataRow dr;
        public string CardID;

        #endregion
        #region constructor

        public ControllerCard()
        {

        }

        #endregion

        #region function

        public DataTable getCardList()
        {
            query = "Select * from WHNPOS.dbo.TblCard";
            return ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
        }

        public DataTable getCardListActive()
        {
            query = "Select * from WHNPOS.dbo.TblCard where Active = 1";
            return ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
        }

        public bool CheckCard(string cardID)
        {
            if (string.IsNullOrWhiteSpace(cardID))
            {
                return false;
            }

            query =
                "Select top 1 CardID " +
                "from WHNPOS.dbo.TblCard " +
                "where CardID = " +
                ClsFungsi.C2Q(cardID);

            dt = ClsStaticVariable.objConnection
                .objsqlconnection
                .Filldatatable(query);

            return dt.Rows.Count > 0;
        }

        public bool CheckCard2(string cardID)
        {
            if (string.IsNullOrWhiteSpace(cardID))
            {
                return false;
            }

            query =
                "Select top 1 CardID " +
                "from WHNPOS.dbo.TblCard " +
                "where CardID = " +
                ClsFungsi.C2Q(cardID) +
                " and Active = 1";

            dt = ClsStaticVariable.objConnection
                .objsqlconnection
                .Filldatatable(query);

            return dt.Rows.Count > 0;
        }

        public DataTable getCardTransactHistory(string CardID, DateTime from , DateTime to)
        {
            query = "Select TR.TransactionID, TR.TransactionDate , TR.TotalAmount, TR.PaymentType, TR.CardID, C.CustomerName, " +
                    " TR.ShopID, SH.ShopName, SH.UserID , TR.Remarks, TR.Subtotal, TR.PPN, TR.InitialBalance, TR.FinalBalance, TR.TransactionStatus from " +
                    " WHNPOS.dbo.Transaksi as TR left join WHNPOS.dbo.TblCard as C on TR.CardID = C.CardID left join WHNPOS.dbo.Shop as SH on TR.ShopID = SH.ShopID " +
                    $" where TR.CardID = {ClsFungsi.C2Q(CardID)} and TR.TransactionDate >= {ClsFungsi.C2QTime(Convert.ToDateTime(from.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    $" and TR.TransactionDate <= {ClsFungsi.C2QTime(Convert.ToDateTime(to.ToString("dd/M/yyyy HH:mm:ss tt")))} " +
                    " Order By TR.TransactionDate desc ";
            return ClsStaticVariable.objConnection.objsqlconnection.Filldatatable(query);
        }

        public DataTable getCardTransactHistoryWithShopID(
    string shopID,
    string cardID,
    DateTime from,
    DateTime to)
        {
            query =
    "Select " +
    "ISNULL(TR.TransactionID, '') as TransactionID, " +
    "ISNULL(TR.TransactionDate, GETDATE()) as TransactionDate, " +
    "ISNULL(TR.TotalAmount, 0) as TotalAmount, " +
    "ISNULL(TR.PaymentType, '') as PaymentType, " +
    "ISNULL(TR.CardID, '') as CardID, " +
    "ISNULL(C.CustomerName, '') as CustomerName, " +
    "ISNULL(TR.ShopID, '') as ShopID, " +
    "ISNULL(SH.ShopName, '') as ShopName, " +
    "ISNULL(SH.UserID, '') as UserID, " +
    "ISNULL(TR.Remarks, '') as Remarks, " +
    "ISNULL(TR.Subtotal, 0) as Subtotal, " +
    "ISNULL(TR.PPN, 0) as PPN, " +
    "ISNULL(TR.InitialBalance, 0) as InitialBalance, " +
    "ISNULL(TR.FinalBalance, 0) as FinalBalance, " +
    "ISNULL(TR.TransactionStatus, '') as TransactionStatus " +
    "from WHNPOS.dbo.Transaksi TR " +
    "left join WHNPOS.dbo.TblCard C " +
    "on TR.CardID = C.CardID " +
    "left join WHNPOS.dbo.Shop SH " +
    "on TR.ShopID = SH.ShopID " +
    "where TR.ShopID = " +
    ClsFungsi.C2Q(shopID) + " " +
    "and TR.CardID = " +
    ClsFungsi.C2Q(cardID) + " " +
    "and TR.TransactionDate >= " +
    ClsFungsi.C2QTime(from) + " " +
    "and TR.TransactionDate <= " +
    ClsFungsi.C2QTime(to) + " " +
    "order by TR.TransactionDate desc";

            return ClsStaticVariable.objConnection
                .objsqlconnection
                .Filldatatable(query);
        }

        public void InsertCard(ClsCard card)
        {
            query = "Insert Into WHNPOS.dbo.TblCard " +
                    " (CardID, CustomerName, NoIdentitas, Saldo, Active) " +
                    " values " +
                    $" ({ClsFungsi.C2Q(card.CardID)}, {ClsFungsi.C2Q(card.CustomerName)}, {ClsFungsi.C2Q(card.Noidentitas)}, {ClsFungsi.C2Q(card.Saldo)}, {ClsFungsi.C2Q(card.Active)}); ";
            ClsStaticVariable.objConnection.objSqlServerIUDClass.ExecuteNonQuery(query);
        }

        public void UpdateCard(ClsCard card)
        {
            query = "Update WHNPOS.dbo.TblCard " + 
                    $" set CustomerName = {ClsFungsi.C2Q(card.CustomerName)}, NoIdentitas = {ClsFungsi.C2Q(card.Noidentitas)}, Saldo = {ClsFungsi.C2Q(card.Saldo)}, Active = {ClsFungsi.C2Q(card.Active)} " + 
                    $" where CardID = {ClsFungsi.C2Q(card.CardID)}";
            ClsStaticVariable.objConnection.objSqlServerIUDClass.ExecuteNonQuery(query);
        }

        public void DeleteCard(string CardID)
        {
            query = "Delete WHNPOS.dbo.TblCard where CardID = " + ClsFungsi.C2Q(CardID);
            ClsStaticVariable.objConnection.objSqlServerIUDClass.ExecuteNonQuery(query);
        }

        public DataTable GetCardByID(
    string cardID)
        {
            query =
                "SELECT " +
                "CardID, " +
                "CustomerName, " +
                "NoIdentitas, " +
                "Saldo, " +
                "Active " +
                "FROM WHNPOS.dbo.TblCard " +
                "WHERE CardID = " +
                ClsFungsi.C2Q(cardID);

            return ClsStaticVariable.objConnection
                .objsqlconnection
                .Filldatatable(query);
        }

        public DataTable GetCardReplacementHistory(
    string cardID)
        {
            query =
                "SELECT * " +
                "FROM WHNPOS.dbo.CardReplacementHistory " +
                "WHERE OldCardID = " +
                ClsFungsi.C2Q(cardID) +
                " OR NewCardID = " +
                ClsFungsi.C2Q(cardID) +
                " ORDER BY ReplacementDate DESC";

            return ClsStaticVariable.objConnection
                .objsqlconnection
                .Filldatatable(query);
        }

        public string ReplaceCard(
    string oldCardID,
    string newCardID,
    string reason,
    string replacedByUserID,
    string approvedByUserID)
        {
            ClsStaticVariable.sukses = false;

            oldCardID = (oldCardID ?? "").Trim();
            newCardID = (newCardID ?? "").Trim();
            reason = (reason ?? "").Trim();

            if (oldCardID.Length == 0)
            {
                return "Old Card ID belum diisi.";
            }

            if (newCardID.Length == 0)
            {
                return "New Card ID belum diisi.";
            }

            if (oldCardID == newCardID)
            {
                return
                    "New Card ID tidak boleh sama dengan Old Card ID.";
            }

            if (reason.Length == 0)
            {
                return
                    "Alasan penggantian kartu wajib diisi.";
            }


            // ====================================
            // GET OLD CARD
            // ====================================

            DataTable oldCardTable =
                GetCardByID(oldCardID);

            if (oldCardTable.Rows.Count == 0)
            {
                return "Kartu lama tidak ditemukan.";
            }

            DataRow oldRow =
                oldCardTable.Rows[0];

            bool oldActive =
                oldRow["Active"] != DBNull.Value &&
                Convert.ToBoolean(oldRow["Active"]);

            if (!oldActive)
            {
                return "Kartu lama sudah tidak aktif.";
            }


            // ====================================
            // CHECK NEW CARD
            // ====================================

            if (CheckCard(newCardID))
            {
                return
                    "New Card ID sudah terdaftar. " +
                    "Gunakan kartu baru yang belum pernah terdaftar.";
            }


            string customerName =
                oldRow["CustomerName"] == DBNull.Value
                    ? ""
                    : oldRow["CustomerName"].ToString();

            string noIdentitas =
                oldRow["NoIdentitas"] == DBNull.Value
                    ? ""
                    : oldRow["NoIdentitas"].ToString();

            decimal oldBalance =
                oldRow["Saldo"] == DBNull.Value
                    ? 0
                    : Convert.ToDecimal(
                        oldRow["Saldo"]
                    );


            string logMessage =
                "CARD REPLACEMENT. " +
                "OldCardID=" + oldCardID +
                ", NewCardID=" + newCardID +
                ", CustomerName=" + customerName +
                ", Balance=" + oldBalance +
                ", Reason=" + reason +
                ", ReplacedBy=" + replacedByUserID +
                ", ApprovedBy=" + approvedByUserID;


            SqlConnection conn =
                ClsStaticVariable.objConnection.con;

            SqlTransaction trans = null;

            bool openedHere = false;

            try
            {
                if (conn.State !=
                    ConnectionState.Open)
                {
                    conn.Open();
                    openedHere = true;
                }

                trans =
                    conn.BeginTransaction(
                        IsolationLevel.Serializable
                    );


                // ====================================
                // RECHECK OLD CARD WITH LOCK
                // ====================================

                string sqlOldCard =
                    "SELECT COUNT(*) " +
                    "FROM WHNPOS.dbo.TblCard " +
                    "WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE CardID = @OldCardID " +
                    "AND Active = 1";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlOldCard,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@OldCardID",
                        oldCardID
                    );

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        );

                    if (count == 0)
                    {
                        throw new Exception(
                            "Kartu lama sudah tidak aktif " +
                            "atau tidak ditemukan."
                        );
                    }
                }


                // ====================================
                // RECHECK NEW CARD
                // ====================================

                string sqlNewCard =
                    "SELECT COUNT(*) " +
                    "FROM WHNPOS.dbo.TblCard " +
                    "WITH (UPDLOCK, HOLDLOCK) " +
                    "WHERE CardID = @NewCardID";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlNewCard,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@NewCardID",
                        newCardID
                    );

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar()
                        );

                    if (count > 0)
                    {
                        throw new Exception(
                            "New Card ID sudah terdaftar."
                        );
                    }
                }


                // ====================================
                // INSERT NEW CARD
                // ====================================

                string sqlInsertCard =
                    "INSERT INTO WHNPOS.dbo.TblCard " +
                    "(" +
                    "CardID, " +
                    "CustomerName, " +
                    "NoIdentitas, " +
                    "Saldo, " +
                    "Active" +
                    ") VALUES (" +
                    "@NewCardID, " +
                    "@CustomerName, " +
                    "@NoIdentitas, " +
                    "@Saldo, " +
                    "1" +
                    ")";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlInsertCard,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@NewCardID",
                        newCardID
                    );

                    cmd.Parameters.AddWithValue(
                        "@CustomerName",
                        customerName
                    );

                    cmd.Parameters.AddWithValue(
                        "@NoIdentitas",
                        noIdentitas
                    );

                    cmd.Parameters.AddWithValue(
                        "@Saldo",
                        oldBalance
                    );

                    cmd.ExecuteNonQuery();
                }


                // ====================================
                // MOVE TRANSACTION HISTORY
                // ====================================

                int movedTransactions = 0;

                string sqlMoveHistory =
                    "UPDATE WHNPOS.dbo.Transaksi " +
                    "SET CardID = @NewCardID " +
                    "WHERE CardID = @OldCardID";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlMoveHistory,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@NewCardID",
                        newCardID
                    );

                    cmd.Parameters.AddWithValue(
                        "@OldCardID",
                        oldCardID
                    );

                    movedTransactions =
                        cmd.ExecuteNonQuery();
                }


                // ====================================
                // DISABLE OLD CARD
                // ====================================

                string sqlDisableOldCard =
                    "UPDATE WHNPOS.dbo.TblCard " +
                    "SET " +
                    "Saldo = 0, " +
                    "Active = 0 " +
                    "WHERE CardID = @OldCardID";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlDisableOldCard,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@OldCardID",
                        oldCardID
                    );

                    cmd.ExecuteNonQuery();
                }


                // ====================================
                // INSERT REPLACEMENT HISTORY
                // ====================================

                string sqlHistory =
                    "INSERT INTO " +
                    "WHNPOS.dbo.CardReplacementHistory " +
                    "(" +
                    "OldCardID, " +
                    "NewCardID, " +
                    "CustomerName, " +
                    "NoIdentitas, " +
                    "TransferredBalance, " +
                    "ReplacementReason, " +
                    "ReplacedByUserID, " +
                    "ApprovedByUserID, " +
                    "ReplacementDate" +
                    ") VALUES (" +
                    "@OldCardID, " +
                    "@NewCardID, " +
                    "@CustomerName, " +
                    "@NoIdentitas, " +
                    "@Balance, " +
                    "@Reason, " +
                    "@ReplacedBy, " +
                    "@ApprovedBy, " +
                    "GETDATE()" +
                    ")";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlHistory,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@OldCardID",
                        oldCardID
                    );

                    cmd.Parameters.AddWithValue(
                        "@NewCardID",
                        newCardID
                    );

                    cmd.Parameters.AddWithValue(
                        "@CustomerName",
                        customerName
                    );

                    cmd.Parameters.AddWithValue(
                        "@NoIdentitas",
                        noIdentitas
                    );

                    cmd.Parameters.AddWithValue(
                        "@Balance",
                        oldBalance
                    );

                    cmd.Parameters.AddWithValue(
                        "@Reason",
                        reason
                    );

                    cmd.Parameters.AddWithValue(
                        "@ReplacedBy",
                        replacedByUserID
                    );

                    cmd.Parameters.AddWithValue(
                        "@ApprovedBy",
                        approvedByUserID
                    );

                    cmd.ExecuteNonQuery();
                }


                // ====================================
                // INSERT DATA LOG
                // ====================================

                string finalLog =
                    logMessage +
                    ", TransactionsMoved=" +
                    movedTransactions;

                string sqlLog =
                    "INSERT INTO WHNPOS.dbo.DataLog " +
                    "(" +
                    "TransactionID, " +
                    "LogMessage, " +
                    "LogType" +
                    ") VALUES (" +
                    "@TransactionID, " +
                    "@LogMessage, " +
                    "@LogType" +
                    ")";

                using (
                    SqlCommand cmd =
                        new SqlCommand(
                            sqlLog,
                            conn,
                            trans
                        ))
                {
                    cmd.Parameters.AddWithValue(
                        "@TransactionID",
                        "CARD-" + oldCardID
                    );

                    cmd.Parameters.AddWithValue(
                        "@LogMessage",
                        finalLog
                    );

                    cmd.Parameters.AddWithValue(
                        "@LogType",
                        "CARD-REPLACEMENT"
                    );

                    cmd.ExecuteNonQuery();
                }


                // ====================================
                // COMMIT
                // ====================================

                trans.Commit();

                ClsStaticVariable.sukses =
                    true;

                return
                    "Penggantian kartu berhasil.\n\n" +
                    "Old Card : " +
                    oldCardID +
                    "\nNew Card : " +
                    newCardID +
                    "\nSaldo Dipindahkan : Rp. " +
                    oldBalance.ToString("#,##0") +
                    "\nHistory Dipindahkan : " +
                    movedTransactions +
                    " transaksi";
            }
            catch (Exception ex)
            {
                ClsStaticVariable.sukses =
                    false;

                if (trans != null)
                {
                    try
                    {
                        trans.Rollback();
                    }
                    catch
                    {
                    }
                }

                return
                    "Penggantian kartu gagal. " +
                    ex.Message;
            }
            finally
            {
                if (trans != null)
                {
                    trans.Dispose();
                }

                if (openedHere &&
                    conn.State ==
                    ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        #endregion
    }
}
