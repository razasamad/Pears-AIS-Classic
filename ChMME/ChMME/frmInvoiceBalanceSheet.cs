using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmInvoiceBalanceSheet : Form
    {
        public frmInvoiceBalanceSheet()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmInvoiceBalanceSheet_FormClosing);
        }

        void frmInvoiceBalanceSheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceBalanceSheet);
        }

        private void frmInvoiceBalanceSheet_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            grdSearchResult.DataSource = InvoiceBusiness.GetInvoiceBalanceSheet(orderTextBox.Text.Trim());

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
