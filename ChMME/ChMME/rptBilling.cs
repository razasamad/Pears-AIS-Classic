using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptBilling : Form
    {
        public rptBilling()
        {
            InitializeComponent();

            tslblBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            tslblReport,
            tsbtnBillCode,
            tstxtBillCode,
            tslblParty,
            tstxtParty,
            tslblFromDate,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            tslblToDate,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});
        }

        private void rptBilling_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dsBillingView.vwBilling' table. You can move, or remove it, as needed.
            vwBillingTableAdapter.Fill(dsBillingView.vwBilling);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();
        }

        private void rptBilling_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.BillingReport);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvBilling);
            rptvBilling.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvBilling.Reset();

            //set processing to local mode
            rptvBilling.ProcessingMode = ProcessingMode.Local;
            rptvBilling.LocalReport.DataSources.Clear();
            rptvBilling.LocalReport.ReportPath = null;
            rptvBilling.LocalReport.ReportEmbeddedResource = "ChMME.rptBilling.rdlc";

            rptvBilling.LocalReport.DataSources.Add(ReportSource());
            rptvBilling.RefreshReport();
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = BillingeBusiness.GetBillingPrint(dtpkrFromDate.Value, dtpkrToDate.Value, tstxtBillCode.Text, tstxtParty.Text);

            return new ReportDataSource("DataSet1", table);
        }
    }
}
