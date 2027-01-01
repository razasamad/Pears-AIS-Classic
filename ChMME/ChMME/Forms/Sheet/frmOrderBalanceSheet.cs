using System;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmOrderBalanceSheet : Form
    {
        #region Members
        private ucSelectionGrid _ucPartyNames;
        private ucSelectionGrid _ucPartyDesigns;
        #endregion

        public frmOrderBalanceSheet()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmOrderBalanceSheet_FormClosing);
        }

        #region Events
        private void frmOrderBalanceSheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceBalanceSheet);
        }

        private void frmOrderBalanceSheet_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;

            GetPartyName();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (_ucPartyDesigns == null || _ucPartyDesigns.SelectedKeyID <= 0)
            {
                MessageBox.Show("First, select Design from Designs' table.");
                return;
            }

            grdSearchResult.DataSource = OrderBusiness.GetOrderBalanceSheet(_ucPartyDesigns.SelectedKeyID);
            //grdSearchResult.AutoResizeColumns();
            grdSearchResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (grdSearchResult.Rows.Count > 0)
            {
                lblNoRecord.Visible = false;
            }
            else
            {
                lblNoRecord.Visible = true;
            }
        }
        #endregion

        #region Methods
        private void GetPartyName()
        {
            _ucPartyNames = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.PartyNames]);
            _ucPartyNames.DataSource = ReceivePaymentBusiness.GetParty(string.Empty);
            _ucPartyNames.ParentMethodCall += new CallBackEvent(GetDesignNames);
            _ucPartyNames.LoadIntoParent(pnlPartyNames);
        }

        private void GetDesignNames()
        {
            _ucPartyDesigns = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.PartyDesigns]);
            _ucPartyDesigns.DataSource =
                BusinessControls.GetPartyDesign(_ucPartyNames.Grid.SelectedRows[0].Cells[Conventions.DBColumns[Conventions.enmDBColumns.PartyName]].Value.ToString());
            _ucPartyDesigns.LoadIntoParent(pnlDesigns);
        }
        #endregion
    }
}
