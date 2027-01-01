using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptReceivingBalance : Form
    {
        public rptReceivingBalance()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(rptReceivingBalance_FormClosing);
        }

        void rptReceivingBalance_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ReceivingBalanceReport);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProduction);
            rptvProduction.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvProduction.Reset();

            //set processing to local mode
            rptvProduction.ProcessingMode = ProcessingMode.Local;
            rptvProduction.LocalReport.DataSources.Clear();
            rptvProduction.LocalReport.ReportPath = null;
            rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptReceivingBalance.rdlc";

            rptvProduction.LocalReport.DataSources.Add(ReportSource());
            rptvProduction.RefreshReport();
        }

        private void rptReceivingBalance_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = ReceivePaymentBusiness.GetReceivePaymentBalanceSheet(tstxtInvoiceNum.Text);
            ReceivingBalanceSheetPrintBindingSource.DataSource = table;

            return new ReportDataSource("objReceivingBalance", table);
        }
    }
}
