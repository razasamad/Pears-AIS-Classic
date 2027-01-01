using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptOrder : Form
    {
        public rptOrder()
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

            FormClosing += new FormClosingEventHandler(rptOrder_FormClosing);
        }
        
        private void rptOrder_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.OrderReport);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvOrder);
            rptvOrder.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvOrder.Reset();

            //set processing to local mode
            rptvOrder.ProcessingMode = ProcessingMode.Local;
            rptvOrder.LocalReport.DataSources.Clear();
            rptvOrder.LocalReport.ReportPath = null;
            rptvOrder.LocalReport.ReportEmbeddedResource = "ChMME.rptOrder.rdlc";

            rptvOrder.LocalReport.DataSources.Add(ReportSource());
            rptvOrder.RefreshReport();
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = OrderBusiness.GetOrderPrint(dtpkrFromDate.Value, dtpkrToDate.Value, tstxtBillCode.Text, tstxtParty.Text);

            return new ReportDataSource("dsOrderReport", table);
        }
        
        private void rptOrder_Load(object sender, EventArgs e)
        {
            vwOrderPrintTableAdapter.Fill(dsOrderReport.vwOrderPrint);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();
        }
    }
}
