using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmReceivingBalanceSheet : Form
    {
        public frmReceivingBalanceSheet()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmReceivingBalanceSheet_FormClosing);
        }

        void frmReceivingBalanceSheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ReceivePaymentBalanceSheet);
        }

        private void frmReceivingBalanceSheet_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            grdSearchResult.DataSource = ReceivePaymentBusiness.GetReceivePaymentBalanceSheet(invoiceTextBox.Text.Trim());

            if (grdSearchResult.Rows.Count > 0)
            {
                lblNoRecord.Visible = false;
            }
            else
            {
                lblNoRecord.Visible = true;
            }
        }
    }
}
