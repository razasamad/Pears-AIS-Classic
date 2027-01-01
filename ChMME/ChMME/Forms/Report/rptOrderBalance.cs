using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.UserControls;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptOrderBalance : Form
    {
        private int _SelectedDesignID = -1;
        private const string _NoDesign = "[No Design is Selected]";

        public rptOrderBalance()
        {
            InitializeComponent();

            //FormClosing += new FormClosingEventHandler(rptInvoiceBalance_FormClosing);
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(rptOrderBalance_FormClosing);
        }

        void rptOrderBalance_FormClosing(object sender, System.Windows.Forms.FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceBalanceReport);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            if (_SelectedDesignID > 0)
            {
                HelperFunction.SetReportPrint(rptvOrderBalance, ReportSource(), "rptOrderBalanceSheet");
            }
            else
            {
                MessageBox.Show("First, select any Party Design from Party Design window");
            }
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvOrderBalance);
            rptvOrderBalance.PrintDialog();
        }

        private void rptInvoiceBalance_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = OrderBusiness.GetOrderBalanceSheet(_SelectedDesignID);

            return new ReportDataSource("dsOrderBalSheet", table);
        }

        private void tstbtnPartyDesign_Click(object sender, EventArgs e)
        {
            try
            {
                frmSearch searchWindow = new frmSearch(
                                                  "Party Design"
                                                , BusinessControls.GetPartyDesign(string.Empty));
                searchWindow.ShowDialog();

                if (searchWindow.SelectedKeyID > 0)
                {
                    _SelectedDesignID = searchWindow.SelectedKeyID;

                    DataRow selectedRow = BusinessControls.GetPartyDesign(string.Empty, _SelectedDesignID).Rows[0];

                    tslblSelectedPartyDesign.Text =
                        string.Format(
                        "{0}, {1} {2}, Rs: {3} /=",
                        selectedRow["Party"].ToString(),
                        selectedRow["Design #"].ToString(),
                        selectedRow["D-Name"].ToString(),
                        selectedRow["Rate"].ToString()
                        );
                }
                else
                {
                    _SelectedDesignID = -1;
                    tslblSelectedPartyDesign.Text = _NoDesign;
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
