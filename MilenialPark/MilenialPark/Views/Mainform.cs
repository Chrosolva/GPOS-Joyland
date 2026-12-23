using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MilenialPark.Views;
using MilenialPark.Master;
using MilenialPark.UserControls;
using MilenialPark.Controller;
using MilenialPark;
using System.IO;

namespace MilenialPark.Views
{
    public partial class Mainform : Form
    {
        #region properties

        public FormLogin frmLogin;
        private Form currentChildForm;
        FrmGateControl frmGatectrl = new FrmGateControl();
        public ControllerShop controllerShop = new ControllerShop();
        private bool isApplicationExiting;

        #endregion

        #region function

        public void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                //open only a single form
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            MainPanel.Controls.Add(childForm);
            MainPanel.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitleChildForm.Text = childForm.Text;
        }

        #endregion

        public Mainform()
        {
            InitializeComponent();
        }

        public Mainform(FormLogin login)
        {
            InitializeComponent();

            frmLogin = login;

            if (frmLogin != null)
            {
                frmLogin.Hide();
            }

            try
            {
                LoadCurrentUser();
                LoadUniversalShop();
                setHakAkses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Main Form Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private void LoadCurrentUser()
        {
            if (ClsStaticVariable.controllerUser.objUser == null)
            {
                throw new InvalidOperationException(
                    "Data user login tidak tersedia."
                );
            }

            lblUserName.Text =
                ClsStaticVariable.controllerUser.objUser.UserName;

            BranchCode.Text =
                ClsStaticVariable.KodeBranch;
        }

        private void LoadUniversalShop()
        {
            string shopID = ClsStaticVariable.ShopID;

            if (string.IsNullOrWhiteSpace(shopID))
            {
                throw new InvalidOperationException(
                    "ShopID universal belum ditentukan di ClsStaticVariable."
                );
            }

            bool shopFound = controllerShop.getShop2(shopID);

            if (!shopFound || controllerShop.objShop == null)
            {
                throw new InvalidOperationException(
                    "Shop dengan ShopID '" + shopID + "' tidak ditemukan."
                );
            }

            if (!string.Equals(
                controllerShop.objShop.ShopStatus,
                "Active",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Shop '" + shopID + "' tidak aktif."
                );
            }

            ClsStaticVariable.CurrentShop = controllerShop.objShop;

            lblShopID.Text =
                ClsStaticVariable.CurrentShop.ShopID;

            lblShopName.Text =
                ClsStaticVariable.CurrentShop.ShopName;

            lblMainProduct.Text =
                ClsStaticVariable.CurrentShop.MainProduct;

            lblAddress.Text =
                ClsStaticVariable.CurrentShop.Address;
        }

        //SET HAK AKSES
        public void setHakAkses()
        {
            string TipeUser = ClsStaticVariable.controllerUser.objUser.TipeUser;
            if (TipeUser == "SuperAdmin" || TipeUser == "Admin")
            {
                foreach (Control x in sideMenuPanel.Controls)
                {
                    x.Visible = true;
                }
            }
            else
            {
                if (TipeUser == "Cashier")
                {
                    btnShop.Visible = false;
                    btnOrders.Visible = false;
                    btnHistory.Visible = true;
                    btnReports.Visible = true;
                }

                if (TipeUser == "Supervisor")
                {
                    btnCashier.Visible = true;
                    btnCards.Visible = true;
                    btnHistory.Visible = true;
                    btnReports.Visible = true;
                    btnOrders.Visible = false;
                }
                if (TipeUser == "Staf")
                {
                    btnHistory.Visible = false;
                    btnCards.Visible = true;
                    btnReports.Visible = true;
                    btnUserManagement.Visible = true;
                    btnCardManagement.Visible = true;
                    btnShop.Visible = false;
                    btnOrders.Visible = false;
                }

                btnOrders.Visible = false;
                btnOrderTiket.Visible = false;
                btnShop.Visible = false;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            isApplicationExiting = true;

            FrmBackUPDB frmBackUp = new FrmBackUPDB();
            frmBackUp.Show();
            frmBackUp.btnBackUp_Click(null, null);
            frmBackUp.Close();

            Application.Exit();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if(btnMaximize.Tag.ToString() =="Normal")
            {
                btnMaximize.Tag = "Maximized";
                WindowState = FormWindowState.Maximized;
                btnMaximize.IconChar = FontAwesome.Sharp.IconChar.WindowRestore;
            }
            else
            {
                btnMaximize.Tag = "Normal";
                WindowState = FormWindowState.Normal;
                btnMaximize.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btngear_Click(object sender, EventArgs e)
        {
            if (btngear.Tag.ToString() == "Show")
            {
                btngear.Tag = "Hide";
                //rightPanel.Visible = false;
                rightPanel.Width = 250;
                grpHeader.Width -= 240;
                MainPanel.Width -= 240;
                //guna2Transition1.ShowSync(rightPanel);
                //this.Width = 1371;
            }
            else if (btngear.Tag.ToString() == "Hide")
            {
                btngear.Tag = "Show";
                //rightPanel.Visible = false;
                rightPanel.Width = 10;
                grpHeader.Width += 240;
                MainPanel.Width += 240;
                //guna2Transition1.ShowSync(rightPanel);
                //this.Width = 1371;

            }
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
            DeleteOldBakFiles();
        }

        public static void DeleteOldBakFiles()
        {
            string backupPath = @"C:\WHNPOS\BackUp";

            if (!Directory.Exists(backupPath))
            {
                return;
            }

            DateTime cutoffDate =
                DateTime.Now.AddMonths(-1);

            foreach (
                string file
                in Directory.GetFiles(
                    backupPath,
                    "*.bak"
                ))
            {
                try
                {
                    FileInfo fileInfo =
                        new FileInfo(file);

                    if (fileInfo.LastWriteTime <
                        cutoffDate)
                    {
                        fileInfo.Delete();
                    }
                }
                catch (Exception)
                {
                    // Jangan hentikan aplikasi hanya karena
                    // satu file backup gagal dihapus.
                }
            }
        }

        private void btnLogOutG_Click(object sender, EventArgs e)
        {
            ClsStaticVariable.CurrentShop = null;
            Close();
        }

        private void Mainform_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isApplicationExiting)
            {
                return;
            }

            if (frmLogin == null || frmLogin.IsDisposed)
            {
                return;
            }

            frmLogin.txtUserID.Clear();
            frmLogin.txtpassword.Clear();
            frmLogin.Show();
            frmLogin.Activate();
            frmLogin.txtUserID.Focus();
        }

        private void btnShop_Click(object sender, EventArgs e)
        {
            Shop.FrmShopV2 frmShop = new Shop.FrmShopV2(this);
            frmShop.Text = "Shop";
            this.OpenChildForm(frmShop);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (ClsStaticVariable.CurrentShop == null)
            {
                ClsFungsi.Pesan(
                    "Data shop aktif belum tersedia.",
                    "INFO"
                );

                return;
            }

            Transaction.FrmOrder frmOrder =
                new Transaction.FrmOrder(
                    this,
                    ClsStaticVariable.CurrentShop
                );

            frmOrder.Text = "Order";
            OpenChildForm(frmOrder);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            Transaction.FrmTransactionHistory frmHistory = new Transaction.FrmTransactionHistory(this);
            frmHistory.Text = "Transaction History";
            this.OpenChildForm(frmHistory);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                //ResetHeader();
                //open only a single form
                lblTitleChildForm.Text = "Home";
                currentChildForm.Close();
            }
        }

        public void ResetHeader()
        {
            lblShopID.Visible = false;
            lblShopName.Visible = false;
            lblMainProduct.Visible = false;
            lblAddress.Visible = false;
        }

        private void btnCards_Click(object sender, EventArgs e)
        {
            //ResetHeader();
            Card.FrmCards frmCard = new Card.FrmCards(this);
            frmCard.Text = "Card";
            this.OpenChildForm(frmCard);
        }

        private void btnadminManagement_Click(object sender, EventArgs e)
        {
            Admin.FrmAdminForm frmAdmManagement = new Admin.FrmAdminForm(this);
            frmAdmManagement.Text = "Admin Menu";
            this.OpenChildForm(frmAdmManagement);
            btngear_Click(null, null);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            Reports.FrmReports frmReport = new Reports.FrmReports(this);
            frmReport.Text = "Reports";
            frmReport.Tag = ClsStaticVariable.controllerUser.objUser.TipeUser;
            this.OpenChildForm(frmReport);
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            Shop.FrmCashier frmCashier = new Shop.FrmCashier(this);
            frmCashier.Text = "Supervisor";
            this.OpenChildForm(frmCashier);
        }

        private void btnChangePasswordG_Click(object sender, EventArgs e)
        {
            FrmChangePassword frmChangePassword = new FrmChangePassword();
            FormBlank frmBlank = new FormBlank();
            frmBlank.Show();
            frmChangePassword.ShowDialog();
            frmBlank.Close();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            if(ClsStaticVariable.controllerUser.objUser.TipeUser == "Admin")
            {
                Admin.FrmUserManagement frmUserManagement = new Admin.FrmUserManagement(this);
                frmUserManagement.Text = "User Management";
                this.OpenChildForm(frmUserManagement);
            }
            else
            {
                ClsFungsi.Pesan("Maaf Anda Bukan Admin ");
            }
        }

        private void btnCardManagement_Click(object sender, EventArgs e)
        {
            Admin.FrmCardManagement frmCardManagement = new Admin.FrmCardManagement(this);
            frmCardManagement.Text = "Card Management";
            this.OpenChildForm(frmCardManagement);
        }

        private void btnBackUPDB_Click(object sender, EventArgs e)
        {
            FrmBackUPDB frmBackUp = new FrmBackUPDB();
            frmBackUp.ShowDialog();
        }

        private void btnOrderTiket_Click(object sender, EventArgs e)
        {
            Transaction.FrmOrderTiket frmOrderTiket = new Transaction.FrmOrderTiket(this);
            frmOrderTiket.Text = "Order Tiket";
            this.OpenChildForm(frmOrderTiket);
        }

        private void btnGate_Click(object sender, EventArgs e)
        {
            frmGatectrl.Show();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            Transaction.FrmMainOrder frmMainOrder = new Transaction.FrmMainOrder(this);
            frmMainOrder.Text = "Main Order";
            //frmMainOrder.Show();
            this.OpenChildForm(frmMainOrder);
        }

        // btn Branch 
        private void button1_Click(object sender, EventArgs e)
        {
            Branch.FrmCabang frmCabang = new Branch.FrmCabang(this);
            frmCabang.Text = "Branch / Cabang";
            //frmMainOrder.Show();
            this.OpenChildForm(frmCabang);
        }

        private void btnRFIDManagement_Click(object sender, EventArgs e)
        {
            Admin.FrmRFIDManagement frmRFID = new Admin.FrmRFIDManagement();
            frmRFID.Text = "RFID MANAGEMENT";
            //frmMainOrder.Show();
            this.OpenChildForm(frmRFID);
        }
    }
}
