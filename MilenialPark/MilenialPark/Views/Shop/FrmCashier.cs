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

namespace MilenialPark.Views.Shop
{
    public partial class FrmCashier : Form
    {
        public Mainform parentfrm;
        public ControllerShop controllerShop = new ControllerShop();
        public BindingSource bind = new BindingSource();
        public BindingSource bind2 = new BindingSource();
        public BindingSource bind3 = new BindingSource();
        public string filepath;

        public FrmCashier()
        {
            InitializeComponent();
        }

        public FrmCashier(Mainform parent)
        {
            parentfrm = parent;
            InitializeComponent();
        }

        private void FrmCashier_Load(object sender, EventArgs e)
        {
            ApplyGridStyle();
            hasShop();
        }

        private void ApplyGridStyle()
        {
            DataGridViewHelper.ApplyPOSStyle(
                dgvShopItem,
                true,
                true
            );

            DataGridViewHelper.ApplyPOSStyle(
                dgvShopItemTiket,
                true,
                true
            );

            DataGridViewHelper.ApplyPOSStyle(
                dgvActivity,
                true,
                true
            );


            // Service
            DataGridViewHelper.SizeCompact(
                dgvShopItem,
                80,
                180
            );

            // Package
            DataGridViewHelper.SizeCompact(
                dgvShopItemTiket,
                100,
                420
            );

            // Activity
            DataGridViewHelper.SizeCompact(
                dgvActivity,
                80,
                220
            );
        }

        public void hasShop()
        {
            if (ClsStaticVariable.CurrentShop == null)
            {
                ClsFungsi.Pesan(
                    "Universal Shop belum dimuat.",
                    "ERROR"
                );

                btnEdit.Enabled = false;
                btnCreateShopItem.Enabled = false;
                btnEditShopItem.Enabled = false;
                btnDelete.Enabled = false;

                return;
            }

            controllerShop.objShop =
                ClsStaticVariable.CurrentShop;

            Models.ClsShop shop =
                ClsStaticVariable.CurrentShop;

            parentfrm.lblShopID.Visible = true;
            parentfrm.lblShopName.Visible = true;
            parentfrm.lblMainProduct.Visible = true;
            parentfrm.lblAddress.Visible = true;

            parentfrm.lblShopID.Text =
                shop.ShopID;

            parentfrm.lblShopName.Text =
                shop.ShopName;

            parentfrm.lblMainProduct.Text =
                shop.MainProduct;

            parentfrm.lblAddress.Text =
                shop.Address;

            lblShopID2.Text =
                shop.ShopID;

            txtShopName.Text =
                shop.ShopName;

            txtMainProduct.Text =
                shop.MainProduct;

            txtAddress.Text =
                shop.Address;

            btnEdit.Enabled = true;
            btnCreateShopItem.Enabled = true;
            btnEditShopItem.Enabled = true;
            btnDelete.Enabled = true;

            getShop();
        }

        public void getShop()
        {
            bind.DataSource =
                controllerShop.getShopItem(
                    lblShopID2.Text
                );

            bind2.DataSource =
                controllerShop.getShopItemTiket(
                    lblShopID2.Text
                );

            bind3.DataSource =
                controllerShop.getShopItemActivity(
                    lblShopID2.Text
                );

            dgvShopItem.DataSource =
                bind;

            dgvShopItemTiket.DataSource =
                bind2;

            dgvActivity.DataSource =
                bind3;


            ApplyGridColumns();
        }

        private void ApplyGridColumns()
        {
            dgvShopItem.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvShopItemTiket.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvActivity.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;


            dgvShopItem.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvShopItemTiket.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvActivity.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;


            dgvShopItem.MultiSelect =
                false;

            dgvShopItemTiket.MultiSelect =
                false;

            dgvActivity.MultiSelect =
                false;


            dgvShopItem.ReadOnly =
                true;

            dgvShopItemTiket.ReadOnly =
                true;

            dgvActivity.ReadOnly =
                true;
        }

        private void btnCreateShopItem_Click(object sender, EventArgs e)
        {
            FrmNEShopItem frmNEShopItem = new FrmNEShopItem(lblShopID2.Text);
            frmNEShopItem.Tag = "ADD";
            frmNEShopItem.lblFormTitle.Text = "Add Shop Item";
            frmNEShopItem.btnAddorEdit.Image = Resource.tab;
            frmNEShopItem.btnAddorEdit.Text = "Create";

            FormBlank frmBlank = new FormBlank();
            frmBlank.Show();
            frmNEShopItem.ShowDialog();
            frmBlank.Close();
            getShop();
        }

        private void btnEditShopItem_Click(object sender, EventArgs e)
        {
            if(dgvShopItem.Rows.Count != 0)
            {
                FrmNEShopItem frmNEShopItem = new FrmNEShopItem(lblShopID2.Text, dgvShopItem.CurrentRow.Cells["ItemID"].Value.ToString());
                frmNEShopItem.Tag = "EDIT";
                frmNEShopItem.lblFormTitle.Text = "Edit Supervisor";
                frmNEShopItem.btnAddorEdit.Image = Resource.edit;
                frmNEShopItem.btnAddorEdit.Text = "Edit";

                FormBlank frmBlank = new FormBlank();
                frmBlank.Show();
                frmNEShopItem.ShowDialog();
                frmBlank.Close();
                getShop();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtShopName.Text.Trim() == "")
            {
                ClsFungsi.Pesan("Nama Supervisor kosong!!!, mohon di isi terlebih dahulu", "INFO");
            }
            else
            {
                //set Shop
                controllerShop.setShop(lblShopID2.Text, txtShopName.Text, txtMainProduct.Text, txtAddress.Text, ClsStaticVariable.controllerUser.objUser.UserID);

                //Update Shop 
                ClsFungsi.Pesan(controllerShop.UpdateShop(controllerShop.objShop), "INFO");

                //check shop 
                hasShop();

            }
        }

        private void btnCreateShopItemTiket_Click(object sender, EventArgs e)
        {
            FrmNEShopItemTiket frmNEShopItemT = new FrmNEShopItemTiket(lblShopID2.Text);
            frmNEShopItemT.Tag = "ADD";
            frmNEShopItemT.lblFormTitle.Text = "Add Shop Item";
            frmNEShopItemT.btnAddorEdit.Image = Resource.tab;
            frmNEShopItemT.btnAddorEdit.Text = "Create";

            FormBlank frmBlank = new FormBlank();
            frmBlank.Show();
            frmNEShopItemT.ShowDialog();
            frmBlank.Close();
            getShop();
        }

        private void btnEditShopItemTiket_Click(object sender, EventArgs e)
        {
            if(dgvShopItemTiket.Rows.Count !=0)
            {
                if(ClsStaticVariable.controllerUser.objUser.TipeUser == "Admin")
                {
                    FrmNEShopItemTiket frmNEShopItemT = new FrmNEShopItemTiket(lblShopID2.Text, dgvShopItemTiket.CurrentRow.Cells["ItemID"].Value.ToString());
                    frmNEShopItemT.Tag = "EDIT";
                    frmNEShopItemT.lblFormTitle.Text = "Edit Supervisor";
                    frmNEShopItemT.btnAddorEdit.Image = Resource.edit;
                    frmNEShopItemT.btnAddorEdit.Text = "Edit";

                    FormBlank frmBlank = new FormBlank();
                    frmBlank.Show();
                    frmNEShopItemT.ShowDialog();
                    frmBlank.Close();
                    getShop();
                }
                else
                {
                    MessageBox.Show("Maaf Anda Bukan Admin");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmNEShopItem frmNEShopItem = new FrmNEShopItem(lblShopID2.Text);
            frmNEShopItem.Tag = "ADD ACTIVITY";
            frmNEShopItem.lblFormTitle.Text = "Add Shop Item";
            frmNEShopItem.btnAddorEdit.Image = Resource.tab;
            frmNEShopItem.btnAddorEdit.Text = "Create";

            FormBlank frmBlank = new FormBlank();
            frmBlank.Show();
            frmNEShopItem.ShowDialog();
            frmBlank.Close();
            getShop();
        }

        private void btnEditActivity_Click(object sender, EventArgs e)
        {
            if (dgvActivity.Rows.Count != 0)
            {
                if (ClsStaticVariable.controllerUser.objUser.TipeUser == "Admin")
                {
                    FrmNEShopItem frmNEShopItem = new FrmNEShopItem(lblShopID2.Text, dgvActivity.CurrentRow.Cells["ItemID"].Value.ToString());
                    frmNEShopItem.Tag = "EDIT ACTIVITY";
                    frmNEShopItem.lblFormTitle.Text = "Edit Supervisor";
                    frmNEShopItem.btnAddorEdit.Image = Resource.edit;
                    frmNEShopItem.btnAddorEdit.Text = "Edit";

                    FormBlank frmBlank = new FormBlank();
                    frmBlank.Show();
                    frmNEShopItem.ShowDialog();
                    frmBlank.Close();
                    getShop();
                }
                else
                {
                    MessageBox.Show("Maaf Anda Bukan Admin");
                }
                
            }
        }

        private void btnDeleteActivity_Click(object sender, EventArgs e)
        {
            if (dgvActivity.Rows.Count > 0)
            {
                if (ClsStaticVariable.controllerUser.objUser.TipeUser == "Admin")
                {
                    DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data Item Ticket  " + dgvActivity.CurrentRow.Cells["ItemName"].Value.ToString() + " ? ", "Warning", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ClsFungsi.Pesan(controllerShop.DeleteShopActivity(dgvActivity.CurrentRow.Cells["ItemID"].Value.ToString()), "INFO");
                    }
                    else if (dialogResult == DialogResult.No) { }
                }
                else
                {
                    MessageBox.Show("Maaf Anda Bukan Admin");
                }

                getShop();
            }
            else
            {
                ClsFungsi.Pesan("Toko / Stand masih belum memiliki item");
            }
        }

        private void btnDeletePackage_Click(
    object sender,
    EventArgs e)
        {
            if (dgvShopItemTiket.Rows.Count <= 0 ||
                dgvShopItemTiket.CurrentRow == null)
            {
                ClsFungsi.Pesan(
                    "Belum ada data package.",
                    "INFO"
                );

                return;
            }

            if (ClsStaticVariable.controllerUser
                    .objUser.TipeUser != "Admin")
            {
                MessageBox.Show(
                    "Maaf Anda Bukan Admin"
                );

                return;
            }

            string itemID =
                dgvShopItemTiket.CurrentRow
                    .Cells["ItemID"]
                    .Value
                    .ToString();

            string itemName =
                dgvShopItemTiket.CurrentRow
                    .Cells["ItemName"]
                    .Value
                    .ToString();

            DialogResult result =
                MessageBox.Show(
                    "Apakah anda yakin ingin menghapus Package " +
                    itemName + " ?",
                    "Warning",
                    MessageBoxButtons.YesNo
                );

            if (result != DialogResult.Yes)
            {
                return;
            }

            ClsFungsi.Pesan(
                controllerShop.DeleteShopItemTiket(
                    itemID
                ),
                "INFO"
            );

            getShop();
        }



        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvShopItem.Rows.Count > 0)
            {

                DialogResult dialogResult = MessageBox.Show("Apakah anda yakin ingin menghapus data Item  " + dgvShopItem.CurrentRow.Cells["ItemName"].Value.ToString() + " ? ", "Warning", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    ClsFungsi.Pesan(controllerShop.DeleteShopItem(dgvShopItem.CurrentRow.Cells["ItemID"].Value.ToString()), "INFO");
                }
                else if (dialogResult == DialogResult.No) { }
                getShop();
            }
            else
            {
                ClsFungsi.Pesan("Toko / Stand masih belum memiliki item");
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            FrmChooseShop frmChooseShop = new FrmChooseShop();
            frmChooseShop.ShowDialog(); 

            if(ClsStaticVariable.ShopID.Trim().Length > 0)
            {
                controllerShop.getcashier2(ClsStaticVariable.ShopID);
                if (controllerShop.objShop.ShopName.Trim().Length > 0)
                {
                    parentfrm.lblShopID.Visible = true;
                    parentfrm.lblShopName.Visible = true;
                    parentfrm.lblMainProduct.Visible = true;
                    parentfrm.lblAddress.Visible = true;

                    parentfrm.lblShopID.Text = controllerShop.objShop.ShopID;
                    parentfrm.lblShopName.Text = controllerShop.objShop.ShopName;
                    parentfrm.lblMainProduct.Text = controllerShop.objShop.MainProduct;
                    parentfrm.lblAddress.Text = controllerShop.objShop.Address;
                    lblShopID2.Text = controllerShop.objShop.ShopID;
                    txtShopName.Text = controllerShop.objShop.ShopName;
                    txtMainProduct.Text = controllerShop.objShop.MainProduct;
                    txtAddress.Text = controllerShop.objShop.Address;
                    getShop();

                    btnCreateShopItem.Enabled = true;
                    btnEditShopItem.Enabled = true;
                    //btnImport.Enabled = true;
                    btnDelete.Enabled = true;
                }
            }
        }
    }
}
