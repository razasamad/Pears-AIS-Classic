using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptInvoiceBill : Form
    {
        DataTable table;
        ReportParameter[] param;

        public rptInvoiceBill()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(rptInvoice_FormClosing);
        }

        void rptInvoice_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceReport);
        }

        private void rptInvoice_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            HelperFunction.SetReportPrint(rptvProduction, ReportSource(), "rptInvoiceBill", param);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProduction);
            rptvProduction.PrintDialog();
        }

        private ReportDataSource ReportSource()
        {
            table = InvoiceBusiness.GetInvoicePrint(tstxtInvoiceNum.Text);

            if (table.Rows.Count > 0)
                param = new ReportParameter[]{
                new ReportParameter("rPartyName", table.Rows[0]["PartyName"].ToString()),
                new ReportParameter("rPartyID", table.Rows[0]["Party #"].ToString()),
                new ReportParameter("rInvoiceDate", table.Rows[0]["InvoiceDate"].ToString()),
                new ReportParameter("rInvoiceNumber", table.Rows[0]["InvoiceNumber"].ToString()),
                new ReportParameter("rDesignName", table.Rows[0]["DesignName"].ToString()),
                new ReportParameter("rDesignNumber", table.Rows[0]["DesignNumber"].ToString()),
            };

            return new ReportDataSource("dsInvoiceBillReport", table);
        }
    }
}
