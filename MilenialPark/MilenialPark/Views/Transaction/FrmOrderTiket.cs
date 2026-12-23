using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MilenialPark.Controller;
using MilenialPark.Master;
using MilenialPark.Views;
using QRCoder;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using MilenialPark.Reports;
using MilenialPark.Views.Reports;

namespace MilenialPark.Views.Transaction
{
    public partial class FrmOrderTiket : Form
    {
        public Mainform parentfrm;
        public ControllerShop controllerShop = new ControllerShop();
        public ControllerTransaction controllerTrans = new ControllerTransaction();
        public BindingSource bind = new BindingSource();
        public BindingSource bind2 = new BindingSource();
        public string filepath;
        public DataTable dt2 = new DataTable();
        DateTime from;
        DateTime to;
        string SearchCard = "";

        public DataSet ds = new DataSet();
        public DataSet dsQR = new DataSet();
        public ReportDocument reportQRDoc2 = new ReportDocument();
        public ControllerReport controllerReport = new ControllerReport();

        public ReportDocument reportDoc = new ReportDocument();
        public string substring3;

        public FrmOrderTiket()
        {
            InitializeComponent();
        }

        public FrmOrderTiket(Mainform parent)
        {
            parentfrm = parent;
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            FrmNEOrderTiket frmNEOrderTiket = new FrmNEOrderTiket(ClsStaticVariable.CurrentShop.ShopID);
            frmNEOrderTiket.Tag = "ADD";
            frmNEOrderTiket.lblFormTitle.Text = "Add Tiket Order";
            frmNEOrderTiket.btnAddorEdit.Image = Resource.tab;
            frmNEOrderTiket.btnAddorEdit.Text = "Create";

            //FormBlank frmBlank = new FormBlank();
            //frmBlank.Show();
            frmNEOrderTiket.ShowDialog();
            //frmBlank.Close();
            //getShop();

            btnFilter_Click(sender, e);
        }

        private void FrmOrderTiket_Load(
    object sender,
    EventArgs e)
        {
            if (ClsStaticVariable.CurrentShop == null)
            {
                ClsFungsi.Pesan(
                    "Universal Shop belum dimuat. " +
                    "Silakan login kembali.",
                    "ERROR"
                );

                BeginInvoke(new Action(Close));
                return;
            }

            DataGridViewHelper.ApplyPOSStyle(dgvTransTiket);
            DataGridViewHelper.ApplyPOSStyle(dgvTransactionDetail);
            DataGridViewHelper.SizeCompact(dgvTransTiket, 100, 420);
            DataGridViewHelper.SizeCompact(dgvTransactionDetail, 100, 420);

            dtpFrom.Value =
                DateTime.Today;

            dtpTo.Value =
                DateTime.Today;

            from = dtpFrom.Value;
            to = dtpTo.Value;

            cbxOption.SelectedIndex = 0;
            cbxTransType.SelectedIndex = 0;

            LoadShopFilter();

            LoadUserFilter();

            ApplyUserPermission();

            btnFilter_Click(null, null);
        }

        private void ApplyUserPermission()
        {
            bool isAdmin =
                ClsStaticVariable.controllerUser != null &&
                ClsStaticVariable.controllerUser.objUser != null &&
                string.Equals(
                    ClsStaticVariable
                        .controllerUser
                        .objUser
                        .TipeUser,
                    "Admin",
                    StringComparison.OrdinalIgnoreCase
                );

            btnEdit.Enabled = isAdmin;
        }

        private void LoadUserFilter()
        {
            cbxUserID.Items.Clear();

            cbxUserID.Items.Add("ALL");

            if (ClsStaticVariable.CurrentShop == null)
            {
                cbxUserID.SelectedIndex = 0;
                return;
            }

            DataTable dtUser =
                controllerTrans.GetTransactionUserList(
                    ClsStaticVariable.CurrentShop.ShopID
                );

            foreach (DataRow row in dtUser.Rows)
            {
                string userID =
                    row["UserID"] == DBNull.Value
                        ? ""
                        : row["UserID"].ToString().Trim();

                if (string.IsNullOrWhiteSpace(userID))
                {
                    continue;
                }

                cbxUserID.Items.Add(userID);
            }

            cbxUserID.SelectedIndex = 0;
        }

        private void LoadShopFilter()
        {
            cbxShopID.Items.Clear();

            cbxShopID.Items.Add("ALL");

            DataTable dtShop =
                controllerTrans.GetTransactionShopList();

            foreach (DataRow row in dtShop.Rows)
            {
                string shopID =
                    row["ShopID"] == DBNull.Value
                        ? ""
                        : row["ShopID"].ToString().Trim();

                if (string.IsNullOrWhiteSpace(shopID))
                {
                    continue;
                }

                if (!cbxShopID.Items.Contains(shopID))
                {
                    cbxShopID.Items.Add(shopID);
                }
            }

            int joylandIndex =
                cbxShopID.Items.IndexOf("ALL");

            cbxShopID.SelectedIndex =
                joylandIndex >= 0
                    ? joylandIndex
                    : 0;
        }

        public void btnFilter_Click(
    object sender,
    EventArgs e)
        {
            if (ClsStaticVariable.CurrentShop == null)
            {
                ClsFungsi.Pesan(
                    "Universal Shop belum dimuat.",
                    "ERROR"
                );

                return;
            }

            string shopID =
    cbxShopID.SelectedItem == null
        ? "ALL"
        : cbxShopID.SelectedItem
            .ToString()
            .Trim();

            if (string.IsNullOrWhiteSpace(shopID))
            {
                shopID = "JOYLAND";
            }

            SearchCard =
                txtCardID.Text.Trim();

            string searchOption =
                GetSafeSearchOption(cbxOption.Text);

            string transactionType =
                cbxTransType.Text == "ALL"
                    ? "%"
                    : cbxTransType.Text;

            string selectedUserID =
                cbxUserID.SelectedItem == null
                    ? "ALL"
                    : cbxUserID.SelectedItem
                        .ToString()
                        .Trim();

            DateTime dateFrom =
                new DateTime(
                    dtpFrom.Value.Year,
                    dtpFrom.Value.Month,
                    dtpFrom.Value.Day,
                    0,
                    0,
                    0
                );

            DateTime dateTo =
                new DateTime(
                    dtpTo.Value.Year,
                    dtpTo.Value.Month,
                    dtpTo.Value.Day,
                    23,
                    59,
                    59
                );

            controllerTrans.dt =
                controllerTrans.getTransaction2(
                    shopID,
                    dateFrom,
                    dateTo,
                    SearchCard,
                    searchOption,
                    transactionType,
                    selectedUserID
                );

            bind.DataSource =
                controllerTrans.dt;

            dgvTransTiket.DataSource =
                bind;

            lblrow.Text =
                "Row Count : " +
                controllerTrans.dt.Rows.Count;

            if (controllerTrans.dt.Rows.Count > 0)
            {
                dgvTransTiket.ClearSelection();

                dgvTransTiket.CurrentCell =
                    dgvTransTiket.Rows[0]
                        .Cells["TransactionID"];

                dgvTransTiket.Rows[0].Selected =
                    true;

                LoadSelectedTransactionDetails();
            }
            else
            {
                dgvTransactionDetail.DataSource =
                    null;

                bind2.DataSource =
                    null;
            }
        }

        private string GetSafeSearchOption(
    string selectedOption)
        {
            switch (selectedOption)
            {
                case "TransactionID":
                    return "TransactionID";

                case "CardID":
                    return "CardID";

                case "Remarks":
                    return "Remarks";

                case "PaymentType":
                    return "PaymentType";

                default:
                    return "TransactionID";
            }
        }

        private void dgvTransTiket_SelectionChanged(
    object sender,
    EventArgs e)
        {
            if (dgvTransTiket.DataSource == null)
            {
                return;
            }

            LoadSelectedTransactionDetails();
        }

        private void btnPrintQR_Click(object sender, EventArgs e)
        {
            if (dgvTransTiket.Rows.Count > 0)
            {
                string tmp;
                string tmp2;
                List<string> listqrcode = new List<string>();
                List<string> listitemname = new List<string>();
                // get list ticket and 
                foreach (DataGridViewRow row in dgvTransactionDetail.Rows)
                {
                    if (row.Cells["category"].Value.ToString() != "ACTIVITY")
                    {
                        tmp = "(&" + row.Cells["TransactionID"].Value.ToString() + "&" + row.Cells["NoUrut"].Value.ToString() + ")";
                        tmp2 = row.Cells["ItemName"].Value.ToString();
                        listqrcode.Add(tmp);
                        listitemname.Add(tmp2);
                    }
                }
                //ClsFungsi.Pesan(listqrcode.ToString(), "INFO");
                // generate qrcode 
                List<byte[]> listQrCodes = new List<byte[]>();
                QRCodeGenerator qrGenerator = new QRCodeGenerator();

                foreach (String t in listqrcode)
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(t, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(5);

                    byte[] yourByteArray;
                    using (var mStream = new System.IO.MemoryStream())
                    {
                        qrCodeImage.Save(mStream, System.Drawing.Imaging.ImageFormat.Bmp);
                        yourByteArray = mStream.ToArray();
                        listQrCodes.Add(yourByteArray);
                    }
                }

                dsQR = controllerTrans.LoadListQRCodes(listQrCodes, listqrcode, listitemname);
                // Show or Print Tiket 

                reportQRDoc2 = new PrintQRCode();
                reportQRDoc2.SetDataSource(dsQR);

                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show("Data Ticket berhasil Diload !!! \n Lanjut Cetak Ticket ?", "Print Ticket ? ", buttons);
                if (result == DialogResult.Yes)
                {
                    if (listQrCodes.Count > 0)
                    {
                        PrintQRCode(reportQRDoc2);
                    }
                    else
                    {

                    }
                }
                else
                {

                }
                //// check transaction type 
                //if (dgvTransTiket.CurrentRow.Cells["TransactionType"].Value.ToString() == "ONE-TIME-TICKET")
                //{

                //}
                //else
                //{
                //    ClsFungsi.Pesan("Tidak bisa mencetak QRCode karena tiket tersebut bukan ONE TIME TICKET, silahkan gunakan kartu untuk masuk", "INFO");
                //}


            }
        }

        public void PrintQRCode(ReportDocument reportQRDoc)
        {

            if (reportQRDoc != null)
            {
                //Reports.FrmShowReport formListItem = new Reports.FrmShowReport(reportQRDoc);
                //formListItem.ShowDialog();
                reportQRDoc.PrintToPrinter(1, false, 0, 0);
            }
            else
            {
                MessageBox.Show("Tidak ada QRCode yang akan di cetak");
            }
        }

        private void btnExtendTicket_Click(object sender, EventArgs e)
        {
            if (dgvTransactionDetail.Rows.Count > 0 && dgvTransactionDetail.CurrentRow.Cells["OrderStatus"].Value.ToString() == "OVERTIME")
            {
                FrmChangeTicketStatus frmCTStatus = new FrmChangeTicketStatus(dgvTransactionDetail.CurrentRow.Cells["TransactionID"].Value.ToString(), Convert.ToInt32(dgvTransactionDetail.CurrentRow.Cells["NoUrut"].Value), ClsStaticVariable.CurrentShop.ShopID);
                frmCTStatus.ShowDialog();

                btnFilter_Click(null, null);
            }
            else
            {
                ClsFungsi.Pesan("Maaf tidak ada baris pada tabel detail tiket atau status tiket bukan OVERTIME", "INFO");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ClsStaticVariable.controllerUser.objUser.TipeUser == "Admin")
            {
                if (dgvTransTiket.Rows.Count != 0)
                {

                }
            }
            else
            {
                ClsFungsi.Pesan("Maaf Anda Bukan Admin !!!");
            }
        }

        private void btnPrintStruk_Click(object sender, EventArgs e)
        {
            if (dgvTransTiket.Rows.Count != 0)
            {
                //ClsTransaction objtrans = trans;

                DateTime from = dtpFrom.Value;
                DateTime to = dtpTo.Value;
                ds = controllerReport.LoadTransactionReceipt2(dgvTransTiket.CurrentRow.Cells["TransactionID"].Value.ToString(), ClsStaticVariable.CurrentShop.ShopID, new DateTime(from.Year, from.Month, from.Day, 0, 0, 0), new DateTime(to.Year, to.Month, to.Day, 23, 59, 59));
                string sub3 = dgvTransTiket.CurrentRow.Cells["TransactionID"].Value.ToString().Substring(0, 3);
                if (sub3 == "TRK" || sub3 == "TRR")
                {
                    reportDoc = new MilenialPark.Reports.PrintTopUpReceipt();
                }
                else
                {
                    reportDoc = new MilenialPark.Reports.PrintTransactionReceipt();
                }
                reportDoc.SetDataSource(ds);

                //FrmShowReport frmShowReport = new FrmShowReport(reportDoc);
                //FormBlank frmBlank = new FormBlank();
                //frmBlank.Show();
                //frmShowReport.ShowDialog();
                //frmBlank.Close();

                reportDoc.PrintToPrinter(1, false, 0, 0);
            }
        }

        private void txtCardID_KeyUp(
    object sender,
    KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;

            if (cbxOption.Text == "CardID")
            {
                txtCardID.Text =
                    ClsFungsi.NormalizeCardID(
                        txtCardID.Text
                    );
            }

            btnFilter_Click(null, null);
        }

        private void cbxTransType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadSelectedTransactionDetails()
        {
            dgvTransactionDetail.DataSource = null;
            bind2.DataSource = null;
            dt2.Clear();

            if (dgvTransTiket.CurrentRow == null ||
                dgvTransTiket.CurrentRow.IsNewRow)
            {
                return;
            }

            object transactionValue =
                dgvTransTiket.CurrentRow
                    .Cells["TransactionID"]
                    .Value;

            if (transactionValue == null ||
                transactionValue == DBNull.Value)
            {
                return;
            }

            string transactionID =
                transactionValue
                    .ToString()
                    .Trim();

            if (string.IsNullOrWhiteSpace(transactionID))
            {
                return;
            }


            // ============================================
            // Kalau TRV, ambil detail dari transaksi original
            // ============================================
            string detailTransactionID =
                transactionID;

            if (transactionID.StartsWith(
                    "TRV.",
                    StringComparison.OrdinalIgnoreCase))
            {
                string originalTransactionID =
                    controllerTrans
                        .GetOriginalTransactionIDFromVoid(
                            transactionID
                        );

                if (!string.IsNullOrWhiteSpace(
                        originalTransactionID))
                {
                    detailTransactionID =
                        originalTransactionID;
                }
            }


            dt2 =
                controllerTrans.GetCombinedTransactionDetails(
                    detailTransactionID
                );

            bind2.DataSource = dt2;
            dgvTransactionDetail.DataSource = bind2;

            lblDetailRow.Text =
                "Detail Count : " +
                dt2.Rows.Count;
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (dgvTransTiket.Rows.Count > 0)
            {

                string tmp;
                string tmp2;
                List<string> listqrcode = new List<string>();
                List<string> listitemname = new List<string>();
                // get list ticket and 
                foreach (DataGridViewRow row in dgvTransactionDetail.Rows)
                {
                    if (row.Cells["category"].Value.ToString() != "ACTIVITY")
                    {
                        tmp = "(&" + row.Cells["TransactionID"].Value.ToString() + "&" + row.Cells["NoUrut"].Value.ToString() + ")";
                        tmp2 = row.Cells["ItemName"].Value.ToString();
                        listqrcode.Add(tmp);
                        listitemname.Add(tmp2);
                    }
                }
                //ClsFungsi.Pesan(listqrcode.ToString(), "INFO");
                // generate qrcode 
                List<byte[]> listQrCodes = new List<byte[]>();
                QRCodeGenerator qrGenerator = new QRCodeGenerator();

                foreach (String t in listqrcode)
                {
                    QRCodeData qrCodeData = qrGenerator.CreateQrCode(t, QRCodeGenerator.ECCLevel.Q);
                    QRCode qrCode = new QRCode(qrCodeData);
                    Bitmap qrCodeImage = qrCode.GetGraphic(5);

                    byte[] yourByteArray;
                    using (var mStream = new System.IO.MemoryStream())
                    {
                        qrCodeImage.Save(mStream, System.Drawing.Imaging.ImageFormat.Bmp);
                        yourByteArray = mStream.ToArray();
                        listQrCodes.Add(yourByteArray);
                    }
                }

                dsQR = controllerTrans.LoadListQRCodes(listQrCodes, listqrcode, listitemname);
                // Show or Print Tiket 

                reportQRDoc2 = new PrintQRCode();
                reportQRDoc2.SetDataSource(dsQR);

                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result = MessageBox.Show("Data Ticket berhasil Diload !!! \n Lanjut Cetak Ticket ?", "Print Ticket ? ", buttons);
                if (result == DialogResult.Yes)
                {
                    Reports.FrmShowReport formListItem = new Reports.FrmShowReport(reportQRDoc2);
                    formListItem.ShowDialog();
                }
                else
                {

                }
                //// check transaction type 
                //if (dgvTransTiket.CurrentRow.Cells["TransactionType"].Value.ToString() == "ONE-TIME-TICKET")
                //{

                //}
                //else
                //{
                //    ClsFungsi.Pesan("Tidak bisa mencetak QRCode karena tiket tersebut bukan ONE TIME TICKET, silahkan gunakan kartu untuk masuk", "INFO");
                //}


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmScanQRCODE frmScan = new FrmScanQRCODE();
            frmScan.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // ============================================
            // 1. Pastikan ada transaksi yang dipilih
            // ============================================
            if (dgvTransTiket.CurrentRow == null ||
                dgvTransTiket.CurrentRow.IsNewRow)
            {
                ClsFungsi.Pesan(
                    "Silakan pilih transaksi yang akan di-VOID.",
                    "INFO"
                );

                return;
            }

            object transactionValue =
                dgvTransTiket.CurrentRow
                    .Cells["TransactionID"]
                    .Value;

            if (transactionValue == null ||
                transactionValue == DBNull.Value)
            {
                ClsFungsi.Pesan(
                    "Transaction ID tidak ditemukan.",
                    "ERROR"
                );

                return;
            }

            string transactionID =
                transactionValue
                    .ToString()
                    .Trim();

            if (string.IsNullOrWhiteSpace(transactionID))
            {
                ClsFungsi.Pesan(
                    "Transaction ID tidak valid.",
                    "ERROR"
                );

                return;
            }

            if (transactionID.StartsWith(
        "TRV.",
        StringComparison.OrdinalIgnoreCase))
            {
                ClsFungsi.Pesan(
                    "Transaksi VOID tidak dapat di-VOID kembali.",
                    "INFO"
                );

                return;
            }


            // ============================================
            // 2. PRECHECK TRANSACTION
            // ============================================
            DataTable dtVoid =
                controllerTrans.GetVoidPrecheck(
                    transactionID
                );

            if (dtVoid == null ||
                dtVoid.Rows.Count == 0)
            {
                ClsFungsi.Pesan(
                    "Transaksi tidak ditemukan.",
                    "ERROR"
                );

                return;
            }

            DataRow row =
                dtVoid.Rows[0];


            // ============================================
            // 3. Sudah pernah di-VOID?
            // ============================================
            int existingVoidID =
                row["ExistingVoidID"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(
                        row["ExistingVoidID"]
                      );

            if (existingVoidID > 0)
            {
                ClsFungsi.Pesan(
                    "Transaksi ini sudah pernah di-VOID.",
                    "INFO"
                );

                return;
            }


            // ============================================
            // 4. Ticket sudah digunakan?
            // ============================================
            int usedTicketCount =
                row["UsedTicketCount"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(
                        row["UsedTicketCount"]
                      );

            if (usedTicketCount > 0)
            {
                ClsFungsi.Pesan(
                    "VOID tidak dapat dilakukan karena " +
                    "ticket pada transaksi ini sudah digunakan.",
                    "INFO"
                );

                return;
            }


            // ============================================
            // 5. Konfirmasi sebelum meminta Admin
            // ============================================
            DialogResult confirm =
                MessageBox.Show(
                    "Apakah Anda yakin ingin melakukan VOID?\n\n" +
                    "Transaction ID : " + transactionID,
                    "Konfirmasi VOID",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

            if (confirm != DialogResult.Yes)
            {
                return;
            }


            // ============================================
            // 6. ADMIN AUTHORIZATION
            // ============================================
            using (FrmAdminPass frmAdmin =
                   new FrmAdminPass(transactionID))
            {
                if (frmAdmin.ShowDialog()
                    != DialogResult.OK)
                {
                    return;
                }

                if (!frmAdmin.IsVerified)
                {
                    return;
                }

                string adminUserID =
                     frmAdmin.VerifiedUserId;

                string voidReason =
                    frmAdmin.VoidReason;


                // ========================================
                // 7. ACTUAL VOID DATABASE TRANSACTION
                // ========================================
                try
                {
                    string voidByUserID = "";

                    if (ClsStaticVariable.controllerUser != null &&
                        ClsStaticVariable.controllerUser.objUser != null)
                    {
                        voidByUserID =
                            ClsStaticVariable
                                .controllerUser
                                .objUser
                                .UserID;    
                    }

                    if (string.IsNullOrWhiteSpace(voidByUserID))
                    {
                        ClsFungsi.Pesan(
                            "User yang sedang login tidak ditemukan.",
                            "ERROR"
                        );

                        return;
                    }


                    string reversalTransactionID =
                        controllerTrans.VoidTicketTransaction(
                            transactionID,
                            voidByUserID,
                            adminUserID,
                            voidReason
                        );


                    // ========================================
                    // 8. SUCCESS
                    // ========================================
                    MessageBox.Show(
                        "TRANSAKSI BERHASIL DI-VOID.\n\n" +
                        "Original : " +
                            transactionID + "\n" +
                        "Reversal : " +
                            reversalTransactionID + "\n" +
                        "Void By  : " +
                            voidByUserID + "\n" +
                        "Approved : " +
                            adminUserID + "\n" +
                        "Reason   : " +
                            voidReason,
                        "VOID BERHASIL",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );


                    // ========================================
                    // 9. REFRESH GRID
                    // ========================================
                    btnFilter_Click(
                        null,
                        null
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "VOID TRANSACTION GAGAL.\n\n" +
                        ex.Message,
                        "VOID GAGAL",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void cbxUserID_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {
            if (IsHandleCreated &&
                cbxUserID.SelectedIndex >= 0)
            {
                btnFilter_Click(
                    null,
                    null
                );
            }
        }

        private void cbxShopID_SelectedIndexChanged(
    object sender,
    EventArgs e)
        {
            //if (IsHandleCreated &&
            //    cbxShopID.SelectedIndex >= 0)
            //{
            //    btnFilter_Click(
            //        null,
            //        null
            //    );
            //}
        }
    }
}
