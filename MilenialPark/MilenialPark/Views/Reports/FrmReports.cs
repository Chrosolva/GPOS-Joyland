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

            crViewer.ShowParameterPanelButton = false;
            crViewer.ToolPanelView =
                CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

            crViewer.ReuseParameterValuesOnRefresh = true;

            crViewer.ShowParameterPanelButton = false;

            crViewer.ToolPanelView =
                CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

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




        private string GetReportCategory()
        {
            switch (cbxReportType.SelectedIndex)
            {
                case 0:
                case 1:
                case 4:
                case 6:
                    return "PENDAPATAN";

                case 2:
                case 3:
                case 5:
                case 7:
                    return "PENJUALAN";

                default:
                    throw new InvalidOperationException(
                        "Jenis laporan tidak valid."
                    );
            }
        }

        private void ValidateCurrentAdjustedBatch(
            Guid batchID,
            DateTime from,
            DateTime endExclusive)
        {
            DataTable batch =
                controllerReport.GetAdjustedBatchInfo(batchID);

            if (batch == null || batch.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Batch simulasi tidak ditemukan."
                );
            }

            DataRow row = batch.Rows[0];
            List<string> differences = new List<string>();

            DateTime batchFrom =
                Convert.ToDateTime(row["StartDate"]);

            DateTime batchEnd =
                Convert.ToDateTime(row["EndDate"]);

            if (batchFrom != from)
            {
                differences.Add(
                    "StartDate: " +
                    batchFrom.ToString("dd/MM/yyyy HH:mm:ss") +
                    " != " +
                    from.ToString("dd/MM/yyyy HH:mm:ss")
                );
            }

            if (batchEnd != endExclusive)
            {
                differences.Add(
                    "EndDate: " +
                    batchEnd.ToString("dd/MM/yyyy HH:mm:ss") +
                    " != " +
                    endExclusive.ToString("dd/MM/yyyy HH:mm:ss")
                );
            }

            decimal batchPercentage =
                Convert.ToDecimal(row["AdjustmentPercentage"]);

            if (batchPercentage != nudAdjustmentPercentage.Value)
            {
                differences.Add("AdjustmentPercentage berbeda.");
            }

            string batchCategory =
                Convert.ToString(row["ReportCategory"]) ?? "";

            if (!string.Equals(
                batchCategory.Trim(),
                GetReportCategory(),
                StringComparison.OrdinalIgnoreCase))
            {
                differences.Add("Kategori laporan berbeda.");
            }

            Action<string, string> checkFilter =
                (column, currentValue) =>
                {
                    string stored = row[column] == DBNull.Value
                ? "%%"
                : Convert.ToString(row[column]);

                    string current = string.IsNullOrWhiteSpace(currentValue)
                ? "%%"
                : currentValue;

                    if (!string.Equals(
                stored.Trim(),
                current.Trim(),
                StringComparison.OrdinalIgnoreCase))
                    {
                        differences.Add(
                    column + ": Generate=[" + stored +
                    "], Current=[" + current + "]"
                );
                    }
                };

            checkFilter("TransactionTypeFilter", TransactionTypeVal);
            checkFilter("PaymentTypeFilter", PaymentTypeVal);
            checkFilter("ShopIDFilter", ShopIDVal);
            checkFilter("UserIDFilter", UserIDVal);
            checkFilter("RemarksFilter", RemarksVal);

            if (differences.Count > 0)
            {
                throw new InvalidOperationException(
                    "Parameter berbeda sejak Generate:\n\n" +
                    string.Join("\n", differences) +
                    "\n\nSilakan Generate ulang."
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
            ReportDocument newReport = null;

            try
            {
                btnViewReport.Enabled = false;

                DateTime from = dtpFrom.Value.Date;
                DateTime endExclusive = dtpTo.Value.Date.AddDays(1);
                DateTime displayTo = endExclusive.AddSeconds(-1);

                if (from >= endExclusive)
                {
                    throw new InvalidOperationException(
                        "Periode laporan tidak valid."
                    );
                }

                setParameter();

                bool isAdjusted = chkAdjustedReport.Checked;

                if (isAdjusted)
                {
                    if (!currentAdjustedBatchId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Batch simulasi belum tersedia. " +
                            "Silakan Generate terlebih dahulu."
                        );
                    }

                    ValidateCurrentAdjustedBatch(
                        currentAdjustedBatchId.Value,
                        from,
                        endExclusive
                    );

                    LoadSelectedAdjustedReport(
                        currentAdjustedBatchId.Value
                    );
                }
                else
                {
                    // Query lama tetap menggunakan tanggal akhir inklusif.
                    LoadSelectedReport(from, displayTo);
                }

                if (ds == null ||
                    ds.Tables.Count == 0 ||
                    ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Tidak ada data pada periode yang dipilih.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                newReport = reportDoc;

                if (newReport == null)
                {
                    throw new InvalidOperationException(
                        "Template Crystal Reports belum tersedia."
                    );
                }



                // =====================================================
                // CRYSTAL REPORT VIEWER
                // =====================================================

                // Lepaskan report sebelumnya.
                crViewer.ReportSource = null;

                // Jangan meminta parameter ulang saat refresh.
                crViewer.ReuseParameterValuesOnRefresh = true;

                // Sembunyikan panel parameter.
                crViewer.ShowParameterPanelButton = false;
                crViewer.ToolPanelView =
                    CrystalDecisions.Windows.Forms.ToolPanelViewType.None;

                // Isi dataset yang sudah dibaca dari SQL.
                newReport.SetDataSource(ds);

                // Isi seluruh parameter sebelum memasang report.
                newReport.SetParameterValue("StartDate", from);
                newReport.SetParameterValue("EndDate", displayTo);

                // Title tetap asli, baik Actual maupun Adjusted.
                newReport.SetParameterValue(
                    "Title",
                    txtReportTitle.Text
                );

                // Tampilkan report.
                reportDoc = newReport;
                crViewer.ReportSource = reportDoc;

                // PENTING:
                // Jangan panggil crViewer.RefreshReport() di sini.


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
                string tipeUser =
                    ClsStaticVariable.controllerUser.objUser?.TipeUser ?? "";

                if (!tipeUser.Equals(
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnauthorizedAccessException(
                        "Hanya Admin yang dapat membuat batch simulasi."
                    );
                }

                if (!chkAdjustedReport.Checked)
                {
                    MessageBox.Show(
                        "Aktifkan mode simulasi terlebih dahulu.",
                        "Informasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                currentAdjustedBatchId = null;
                btnGenerate.Enabled = false;

                DateTime from = dtpFrom.Value.Date;
                DateTime endExclusive = dtpTo.Value.Date.AddDays(1);

                if (from >= endExclusive)
                {
                    throw new InvalidOperationException(
                        "Periode laporan tidak valid."
                    );
                }

                setParameter();

                string category = GetReportCategory();

                decimal percentage = nudAdjustmentPercentage.Value;

                string createdBy =
                    ClsStaticVariable.controllerUser.objUser.UserID;

                Guid batchID = controllerReport.GenerateAdjustedBatch(
                    from,
                    endExclusive,
                    percentage,
                    category,
                    TransactionTypeVal,
                    PaymentTypeVal,
                    ShopIDVal,
                    UserIDVal,
                    RemarksVal,
                    createdBy
                );

                DataTable batch =
                    controllerReport.GetAdjustedBatchInfo(batchID);

                if (batch == null || batch.Rows.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Batch berhasil diproses tetapi metadata tidak ditemukan."
                    );
                }

                currentAdjustedBatchId = batchID;

                DataRow result = batch.Rows[0];

                int actual = Convert.ToInt32(
                    result["ActualTransactionCount"]
                );

                int selected = Convert.ToInt32(
                    result["SelectedTransactionCount"]
                );

                MessageBox.Show(
                    "Generate simulasi berhasil.\n\n" +
                    "Transaksi Aktual : " + actual.ToString("N0") + "\n" +
                    "Terpilih         : " + selected.ToString("N0") + "\n" +
                    "Tidak Terpilih   : " + (actual - selected).ToString("N0") + "\n" +
                    "Persentase       : " + percentage.ToString("N2") + "%\n\n" +
                    "Batch ID:\n" + batchID,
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
            finally
            {
                btnGenerate.Enabled = true;
            }
        }


    }
}
