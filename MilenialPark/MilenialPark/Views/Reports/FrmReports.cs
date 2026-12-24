using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MilenialPark.Master;
using MilenialPark.UserControls;
using MilenialPark.Controller;
using MilenialPark.Views;
using MilenialPark.Models;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Windows.Forms;
using MilenialPark.Reports;

namespace MilenialPark.Views.Reports
{
    public partial class FrmReports : Form
    {
        #region properties

        public Mainform parentfrm;
        public ControllerTransaction controllerTran = new ControllerTransaction();
        public ControllerCard controllerCard = new ControllerCard();
        public ControllerShop controllerShop = new ControllerShop();
        public ControllerUser controllerUser = new ControllerUser();
        public DataTable dt = new DataTable();
        bool exist = false;
        bool close = false;
        public BindingSource bind = new BindingSource();
        public decimal finalbalance = 0;

        public ReportDocument reportDoc = new ReportDocument();
        public DataSet ds = new DataSet();
        public ControllerReport controllerReport = new ControllerReport();

        public string TransactionTypeVal = "%%";
        public string PaymentTypeVal = "%%";
        public string UserIDVal = "%%";
        public string RemarksVal = "%%";
        public string ShopIDVal = "%%";
        private Guid? currentAdjustedBatchId = null;

        #endregion
        public FrmReports()
        {
            InitializeComponent();
        }

        public FrmReports(Mainform main)
        {
            InitializeComponent();
            this.parentfrm = main;
            //dtpFrom.Value = DateTime.Now.AddMonths(-3);
            //dtpTo.Value = DateTime.Now;
            //txtShopID.Text = parentfrm.lblShopID.Text;

        }

        public void setcbxUser()
        {
            cbxUserID.Items.Clear();
            cbxUserID.Items.Add("ALL");

            dt = controllerUser.getListUser();
            cbxUserID.DisplayMember = "Text";
            cbxUserID.ValueMember = "Value";
            int selected = 0;
            if (dt.Rows.Count != 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    cbxUserID.Items.Add(new { Text = dt.Rows[i]["UserName"].ToString(), Value = dt.Rows[i]["UserID"].ToString() });
                }
            }
            cbxUserID.SelectedIndex = selected;


        }

        private void SetCbxShop()
        {
            cbxShopID.Items.Clear();
            cbxShopID.Items.Add("ALL");

            DataTable shopTable =
                controllerShop.getListShop();

            if (shopTable != null)
            {
                foreach (DataRow row in shopTable.Rows)
                {
                    cbxShopID.Items.Add(
                        new
                        {
                            Text =
                                Text =
                                        row["ShopName"].ToString() +
                                        " - " +
                                        row["ShopID"].ToString(),
                            Value =
                                row["ShopID"].ToString()
                        }
                    );
                }
            }

            cbxShopID.DisplayMember = "Text";
            cbxShopID.ValueMember = "Value";
            cbxShopID.SelectedIndex = 0;
        }

        private void FrmReports_Load(object sender, EventArgs e)
        {
            setcbxUser();
            SetCbxShop();
            cbxTransType.SelectedIndex = 0;
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            dtpTo.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59);
            cbxReportType.SelectedIndex = 0;

            SetupRoundingMode();
            SetupAdjustmentAccess();
        }

        private void SetupAdjustmentAccess()
        {
            string tipeUser =
                ClsStaticVariable.controllerUser.objUser?.TipeUser ?? "";

            bool isAdmin = tipeUser.Equals(
                "Admin",
                StringComparison.OrdinalIgnoreCase
            );

            if (isAdmin)
            {
                // Admin bebas memilih Actual / Adjusted.
                chkAdjustedReport.Checked = false;
                chkAdjustedReport.Enabled = true;
            }
            else
            {
                // User biasa:
                // 1 hari = Actual
                // > 1 hari = Adjusted
                ApplyRegularUserAdjustmentRule();

                chkAdjustedReport.Enabled = false;
            }

            UpdateAdjustmentControls();
        }

        private void ApplyRegularUserAdjustmentRule()
        {
            string tipeUser =
                ClsStaticVariable.controllerUser.objUser?.TipeUser ?? "";

            bool isAdmin = tipeUser.Equals(
                "Admin",
                StringComparison.OrdinalIgnoreCase
            );

            if (isAdmin)
                return;

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;
            DateTime today = DateTime.Today;

            bool todayOnly =
                fromDate == today &&
                toDate == today;

            chkAdjustedReport.Checked =
                !todayOnly;
        }

        private void SetupRoundingMode()
        {
            cbxRoundingMode.Items.Clear();

            cbxRoundingMode.Items.Add("No Rounding");
            cbxRoundingMode.Items.Add("Nearest");
            cbxRoundingMode.Items.Add("Round Down");
            cbxRoundingMode.Items.Add("Round Up");

            cbxRoundingMode.SelectedIndex = 1;
        }

        private ReportAdjustmentOptions GetAdjustmentOptions()
        {
            ReportAdjustmentOptions options =
                new ReportAdjustmentOptions();

            options.Enabled =
                chkAdjustedReport.Checked;

            options.Percentage =
                nudAdjustmentPercentage.Value;

            switch (cbxRoundingMode.SelectedIndex)
            {
                case 0:
                    options.RoundingMode =
                        ReportRoundingMode.None;
                    break;

                case 1:
                    options.RoundingMode =
                        ReportRoundingMode.Nearest;
                    break;

                case 2:
                    options.RoundingMode =
                        ReportRoundingMode.Down;
                    break;

                case 3:
                    options.RoundingMode =
                        ReportRoundingMode.Up;
                    break;

                default:
                    options.RoundingMode =
                        ReportRoundingMode.Nearest;
                    break;
            }

            return options;
        }


        public void setParameter()
        {
            // Transaction Type
            TransactionTypeVal =
                cbxTransType.SelectedIndex <= 0
                    ? "%%"
                    : cbxTransType.Text;


            // Payment Type
            PaymentTypeVal =
                cbxPaymentType.SelectedIndex <= 0
                    ? "%%"
                    : cbxPaymentType.Text;


            // Shop ID
            if (cbxShopID.SelectedIndex <= 0)
            {
                ShopIDVal = "%%";
            }
            else
            {
                ShopIDVal =
                    Convert.ToString(
                        (cbxShopID.SelectedItem as dynamic).Value
                    );
            }


            // User ID
            if (cbxUserID.SelectedIndex <= 0)
            {
                UserIDVal = "%%";
            }
            else
            {
                UserIDVal =
                    Convert.ToString(
                        (cbxUserID.SelectedItem as dynamic).Value
                    );
            }


            // Remarks
            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            {
                RemarksVal = "%%";
            }
            else
            {
                RemarksVal =
                    "%" +
                    txtRemarks.Text.Trim() +
                    "%";
            }
        }


        private void ValidateCurrentAdjustedBatch(
            Guid batchID,
            DateTime from,
            DateTime to)
        {
            DataTable batch =
                controllerReport.GetAdjustedBatchInfo(batchID);

            if (batch == null || batch.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Batch Adjusted Report tidak ditemukan."
                );
            }

            DataRow row = batch.Rows[0];

            string category =
                cbxReportType.SelectedIndex % 2 == 0
                    ? "PENDAPATAN"
                    : "PENJUALAN";

            // Khusus index 0,2,4,5,6,7:
            // tentukan kategori eksplisit.
            switch (cbxReportType.SelectedIndex)
            {
                case 0:
                case 1:
                case 4:
                case 6:
                    category = "PENDAPATAN";
                    break;

                case 2:
                case 3:
                case 5:
                case 7:
                    category = "PENJUALAN";
                    break;
            }

            bool samePeriod =
                Convert.ToDateTime(row["StartDate"]) == from &&
                Convert.ToDateTime(row["EndDate"]).Date == to.Date;

            bool samePercentage =
                Convert.ToDecimal(row["AdjustmentPercentage"]) ==
                nudAdjustmentPercentage.Value;

            bool sameCategory =
                string.Equals(
                    Convert.ToString(row["ReportCategory"]),
                    category,
                    StringComparison.OrdinalIgnoreCase
                );

            Func<string, string, bool> sameFilter = (column, value) =>
                string.Equals(
                    Convert.ToString(row[column]) ?? "",
                    value ?? "",
                    StringComparison.OrdinalIgnoreCase
                );

            bool sameFilters =
                sameFilter("TransactionTypeFilter", TransactionTypeVal) &&
                sameFilter("PaymentTypeFilter", PaymentTypeVal) &&
                sameFilter("ShopIDFilter", ShopIDVal) &&
                sameFilter("UserIDFilter", UserIDVal) &&
                sameFilter("RemarksFilter", RemarksVal);

            if (!samePeriod ||
                !samePercentage ||
                !sameCategory ||
                !sameFilters)
            {
                throw new InvalidOperationException(
                    "Parameter laporan sudah berubah sejak Generate.\n\n" +
                    "Silakan jalankan Generate ulang."
                );
            }
        }


        private void LoadSelectedAdjustedReport(Guid batchID)
        {
            int reportType = cbxReportType.SelectedIndex;

            // Ambil dataset berdasarkan jenis laporan.
            ds = controllerReport.LoadAdjustedReport(
                batchID,
                reportType
            );

            // Crystal Reports menggunakan template yang sama,
            // tetapi datanya berasal dari transaksi terpilih.
            switch (reportType)
            {
                // DETAIL PENDAPATAN / PENJUALAN
                case 0:
                case 2:
                    reportDoc =
                        new MilenialPark.Reports
                            .PrintLaporanDetailPenjualan();
                    break;

                // GROUP PENDAPATAN / PENJUALAN
                case 1:
                case 3:
                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanPenjualan();
                    break;

                // SUMMARY PENDAPATAN / PENJUALAN
                case 4:
                case 5:
                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanSummaryPenjualan();
                    break;

                // SHIFT SUMMARY PENDAPATAN / PENJUALAN
                case 6:
                case 7:
                    reportDoc =
                        new MilenialPark.Reports
                            .PrintShiftSummary();
                    break;

                default:
                    throw new InvalidOperationException(
                        "Jenis laporan tidak dikenali."
                    );
            }
        }



        private void btnViewReport_Click(object sender, EventArgs e)
        {
            try
            {
                btnViewReport.Enabled = false;

                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date
                    .AddDays(1)
                    .AddSeconds(-1);

                if (from > to)
                {
                    throw new InvalidOperationException(
                        "Tanggal awal tidak boleh melebihi tanggal akhir."
                    );
                }

                if (cbxReportType.SelectedIndex < 0)
                {
                    throw new InvalidOperationException(
                        "Silakan pilih jenis laporan."
                    );
                }

                setParameter();

                bool isAdjusted = chkAdjustedReport.Checked;

                if (isAdjusted)
                {
                    if (!currentAdjustedBatchId.HasValue)
                    {
                        MessageBox.Show(
                            "Belum ada batch Adjusted Report.\n\n" +
                            "Silakan klik Generate terlebih dahulu.",
                            "Adjusted Report",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        return;
                    }

                    Guid batchID = currentAdjustedBatchId.Value;

                    // Validasi bahwa batch sesuai filter saat ini.
                    ValidateCurrentAdjustedBatch(batchID, from, to);

                    // Mengambil data berdasarkan transaksi terpilih.
                    LoadSelectedAdjustedReport(batchID);
                }
                else
                {
                    // Mode real: seluruh query lama dipertahankan.
                    LoadSelectedReport(from, to);
                }

                if (ds == null || ds.Tables.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Dataset laporan tidak ditemukan."
                    );
                }

                if (reportDoc == null)
                {
                    throw new InvalidOperationException(
                        "Template Crystal Reports tidak ditemukan."
                    );
                }

                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Tidak ada data untuk laporan yang dipilih.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                // Gunakan report yang baru diload.
                reportDoc.SetDataSource(ds);

                reportDoc.SetParameterValue("StartDate", from);
                reportDoc.SetParameterValue("EndDate", to);

                string reportTitle = txtReportTitle.Text;

                if (isAdjusted)
                {
                    reportTitle =
                        "[SIMULASI / ADJUSTED - BUKAN DATA AKTUAL] " +
                        reportTitle +
                        " | Batch: " +
                        currentAdjustedBatchId.Value.ToString();
                }

                reportDoc.SetParameterValue("Title", reportTitle);

                crViewer.ReportSource = null;
                crViewer.ReportSource = reportDoc;
                crViewer.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan laporan.\n\n" + ex.Message,
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnViewReport.Enabled = true;
            }
        }


        private void LoadSelectedReport(
    DateTime from,
    DateTime to)
        {
            switch (cbxReportType.SelectedIndex)
            {
                // =====================================================
                // DETAIL PENDAPATAN
                // =====================================================
                case 0:

                    ds = controllerReport.LoadPendapatan(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .PrintLaporanDetailPenjualan();

                    break;


                // =====================================================
                // PENDAPATAN GROUP
                // =====================================================
                case 1:

                    ds = controllerReport.LoadPendapatanGroup(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanPenjualan();

                    break;


                // =====================================================
                // DETAIL PENJUALAN
                // =====================================================
                case 2:

                    ds = controllerReport.LoadPenjualan(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .PrintLaporanDetailPenjualan();

                    break;


                // =====================================================
                // PENJUALAN GROUP
                // =====================================================
                case 3:

                    ds = controllerReport.LoadPenjualanGroup(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanPenjualan();

                    break;


                // =====================================================
                // SUMMARY PENDAPATAN
                // =====================================================
                case 4:

                    ds = controllerReport.LoadPendapatanSummary(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanSummaryPenjualan();

                    break;


                // =====================================================
                // SUMMARY PENJUALAN
                // =====================================================
                case 5:

                    ds = controllerReport.LoadPenjualanSummary(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .LaporanSummaryPenjualan();

                    break;


                // =====================================================
                // SHIFT SUMMARY PENDAPATAN
                // =====================================================
                case 6:

                    ds = controllerReport.LoadPendapatanSummary(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .PrintShiftSummary();

                    break;


                // =====================================================
                // SHIFT SUMMARY PENJUALAN
                // =====================================================
                case 7:

                    ds = controllerReport.LoadPenjualanSummary(
                        from,
                        to,
                        TransactionTypeVal,
                        PaymentTypeVal,
                        ShopIDVal,
                        UserIDVal,
                        RemarksVal
                    );

                    reportDoc =
                        new MilenialPark.Reports
                            .PrintShiftSummary();

                    break;


                default:

                    throw new InvalidOperationException(
                        "Please select a report type."
                    );
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cbxReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxReportType.Text.Contains("Penjualan"))    
            {
                cbxPaymentType.Items.Clear();
                cbxPaymentType.Items.Add("ALL");
                cbxPaymentType.Items.Add("CASH");
                cbxPaymentType.Items.Add("DEBIT");
                cbxPaymentType.Items.Add("CARD");
                cbxPaymentType.Items.Add("MASTER_CARD");
                cbxPaymentType.SelectedIndex = 0;
            }
            else if(cbxReportType.Text.Contains("Pendapatan"))
            {
                cbxPaymentType.Items.Clear();
                cbxPaymentType.Items.Add("ALL");
                cbxPaymentType.Items.Add("CASH");
                cbxPaymentType.Items.Add("DEBIT");
                cbxPaymentType.Items.Add("MASTER_CARD");
                cbxPaymentType.SelectedIndex = 0;
            }

            txtReportTitle.Text = cbxReportType.Text;
        }

        private void chkAdjustedReport_CheckedChanged(object sender, EventArgs e)
        {
            UpdateAdjustmentControls();
        }

        private void UpdateAdjustmentControls()
        {
            string tipeUser =
                ClsStaticVariable.controllerUser.objUser?.TipeUser ?? "";

            bool isAdmin = tipeUser.Equals(
                "Admin",
                StringComparison.OrdinalIgnoreCase
            );

            bool adjustmentEnabled = chkAdjustedReport.Checked;

            // Hanya admin yang boleh mengubah setting.
            nudAdjustmentPercentage.Enabled =
                isAdmin && adjustmentEnabled;

            cbxRoundingMode.Enabled =
                isAdmin && adjustmentEnabled;
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            ApplyRegularUserAdjustmentRule();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            ApplyRegularUserAdjustmentRule();
        }


        private void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!chkAdjustedReport.Checked)
                {
                    MessageBox.Show(
                        "Centang Adjusted Report terlebih dahulu.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date
                    .AddDays(1).AddTicks(-1);

                setParameter();

                decimal percentage = nudAdjustmentPercentage.Value;

                string category =
                    cbxReportType.Text.ToUpperInvariant().Contains("PENDAPATAN")
                    ? "PENDAPATAN"
                    : "PENJUALAN";

                string userID =
                    ClsStaticVariable.controllerUser.objUser.UserID;

                Guid batchId = controllerReport.GenerateAdjustedBatch(
                    from,
                    to,
                    percentage,
                    category,
                    TransactionTypeVal,
                    PaymentTypeVal,
                    ShopIDVal,
                    UserIDVal,
                    RemarksVal,
                    userID
                );

                currentAdjustedBatchId = batchId;

                MessageBox.Show(
                    "Batch simulasi berhasil dibuat.\n\n" +
                    "Batch ID: " + batchId + "\n\n" +
                    "Klik View Report untuk menampilkan hasil.",
                    "Generate Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Generate Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

    }
}
