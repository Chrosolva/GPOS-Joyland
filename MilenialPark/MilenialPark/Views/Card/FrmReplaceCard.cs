using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MilenialPark.Models;
using MilenialPark.Master;
using MilenialPark.Controller;

namespace MilenialPark.Views.Card
{
    public partial class FrmReplaceCard : Form
    {
        private readonly ClsCard oldCard;

        public FrmReplaceCard(
            ClsCard card)
        {
            InitializeComponent();

            oldCard = card;
        }

        private void FrmReplaceCard_Load(
    object sender,
    EventArgs e)
        {
            if (oldCard == null)
            {
                ClsFungsi.Pesan(
                    "Data kartu lama tidak tersedia.",
                    "ERROR"
                );

                Close();
                return;
            }

            txtOldCardID.Text =
                oldCard.CardID;

            txtCustomerName.Text =
                oldCard.CustomerName;

            txtNoIdentitas.Text =
                oldCard.Noidentitas;

            txtBalance.Text =
                oldCard.Saldo.ToString("#,##0");

            cbxReason.Items.Clear();

            cbxReason.Items.Add("LOST");
            cbxReason.Items.Add("BROKEN");
            cbxReason.Items.Add("RFID UNREADABLE");
            cbxReason.Items.Add("DAMAGED");
            cbxReason.Items.Add("OTHER");

            cbxReason.SelectedIndex = 0;

            txtNewCardID.Focus();
        }

        private void txtNewCardID_KeyPress(
    object sender,
    KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNewCardID_KeyDown(
    object sender,
    KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;

            txtNewCardID.Text =
                ClsFungsi.NormalizeCardID(
                    txtNewCardID.Text
                );

            btnReplace.Focus();
        }

        private void btnReplace_Click(
    object sender,
    EventArgs e)
        {
            string newCardID =
                ClsFungsi.NormalizeCardID(
                    txtNewCardID.Text
                );

            if (string.IsNullOrWhiteSpace(
                newCardID))
            {
                ClsFungsi.Pesan(
                    "New Card ID belum diisi.",
                    "INFO"
                );

                return;
            }

            if (newCardID ==
                oldCard.CardID)
            {
                ClsFungsi.Pesan(
                    "New Card tidak boleh sama " +
                    "dengan Old Card.",
                    "ERROR"
                );

                return;
            }


            string reason =
                cbxReason.Text;

            if (!string.IsNullOrWhiteSpace(
                txtReasonDetail.Text))
            {
                reason +=
                    " - " +
                    txtReasonDetail.Text.Trim();
            }


            ControllerCard controllerCard =
                new ControllerCard();


            if (controllerCard.CheckCard(
                newCardID))
            {
                ClsFungsi.Pesan(
                    "New Card ID sudah terdaftar.",
                    "ERROR"
                );

                return;
            }


            using (
                FrmAdminPass frmAdmin =
                    new FrmAdminPass())
            {
                if (frmAdmin.ShowDialog(this) !=
                        DialogResult.OK ||
                    !frmAdmin.IsVerified)
                {
                    ClsFungsi.Pesan(
                        "Penggantian kartu dibatalkan. " +
                        "Otorisasi admin diperlukan.",
                        "INFO"
                    );

                    return;
                }


                DialogResult confirm =
                    MessageBox.Show(
                        "Ganti kartu?\n\n" +
                        "Old Card : " +
                        oldCard.CardID +
                        "\nNew Card : " +
                        newCardID +
                        "\nSaldo : Rp. " +
                        oldCard.Saldo.ToString("#,##0") +
                        "\n\nReason : " +
                        reason,
                        "Confirm Card Replacement",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                if (confirm !=
                    DialogResult.Yes)
                {
                    return;
                }


                string replacedBy =
                    ClsStaticVariable
                        .controllerUser
                        .objUser
                        .UserID;

                string approvedBy =
                    frmAdmin.VerifiedUserId;


                string result =
                    controllerCard.ReplaceCard(
                        oldCard.CardID,
                        newCardID,
                        reason,
                        replacedBy,
                        approvedBy
                    );


                if (ClsStaticVariable.sukses)
                {
                    ClsFungsi.Pesan(
                        result,
                        "INFO"
                    );

                    NewCardID =
                        newCardID;

                    DialogResult =
                        DialogResult.OK;

                    Close();
                }
                else
                {
                    ClsFungsi.Pesan(
                        result,
                        "ERROR"
                    );
                }
            }
        }

        public string NewCardID
        {
            get;
            private set;
        }
    }
}
