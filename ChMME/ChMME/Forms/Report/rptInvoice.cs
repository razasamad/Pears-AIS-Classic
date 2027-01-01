using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptInvoice : Form
    {
        public rptInvoice()
        {
            InitializeComponent();

            tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});

            FormClosing += new FormClosingEventHandler(rptInvoice_FormClosing);
        }

        void rptInvoice_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceReport);
        }

        private void rptInvoice_Load(object sender, EventArgs e)
        {
            vwInvoicePrintTableAdapter.Fill(dsInvoiceReport.vwInvoicePrint);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {

            //reset the report viewer
            rptvProduction.Reset();

            //set processing to local mode
            rptvProduction.ProcessingMode = ProcessingMode.Local;
            rptvProduction.LocalReport.DataSources.Clear();
            rptvProduction.LocalReport.ReportPath = null;
            rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptInvoice.rdlc";

            rptvProduction.LocalReport.DataSources.Add(ReportSource());
            rptvProduction.RefreshReport();
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProduction);
            rptvProduction.PrintDialog();
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = InvoiceBusiness.GetInvoicePrint(dtpkrFromDate.Value, dtpkrToDate.Value, tstxtOrderNum.Text, tstxtParty.Text, tstxtInvoiceNum.Text);

            return new ReportDataSource("dsInvoiceReport", table);
        }
    }
}
