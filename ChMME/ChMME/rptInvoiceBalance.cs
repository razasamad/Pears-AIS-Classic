using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptInvoiceBalance : Form
    {
        public rptInvoiceBalance()
        {
            InitializeComponent();

            //FormClosing += new FormClosingEventHandler(rptInvoiceBalance_FormClosing);
        }

        void rptInvoiceBalance_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceBalanceReport);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvInvoiceBalance.Reset();

            //set processing to local mode
            rptvInvoiceBalance.ProcessingMode = ProcessingMode.Local;
            rptvInvoiceBalance.LocalReport.DataSources.Clear();
            rptvInvoiceBalance.LocalReport.ReportPath = null;
            rptvInvoiceBalance.LocalReport.ReportEmbeddedResource = "ChMME.rptInvoiceBalanceSheet.rdlc";

            rptvInvoiceBalance.LocalReport.DataSources.Add(ReportSource());
            rptvInvoiceBalance.RefreshReport();
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvInvoiceBalance);
            rptvInvoiceBalance.PrintDialog();
        }

        private void rptInvoiceBalance_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = InvoiceBusiness.GetInvoiceBalanceSheet(tstxtOrderNum.Text);
            InvoiceBalanceSheetPrintBindingSource.DataSource = table;

            return new ReportDataSource("objInvoiceBalanceSheet", table);
        }
    }
}
