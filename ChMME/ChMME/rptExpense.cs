using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptExpense : Form
    {
        public rptExpense()
        {
            InitializeComponent();

            tslblBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            tslblReport,
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});
        }

        private void rptExpense_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();
        }

        private void rptExpense_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ExpenseReport);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvExpense);
            rptvExpense.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvExpense.Reset();

            //set processing to local mode
            rptvExpense.ProcessingMode = ProcessingMode.Local;
            rptvExpense.LocalReport.DataSources.Clear();
            rptvExpense.LocalReport.ReportPath = null;
            rptvExpense.LocalReport.ReportEmbeddedResource = "ChMME.rptExpense.rdlc";

            rptvExpense.LocalReport.DataSources.Add(ReportSource());
            rptvExpense.RefreshReport();
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = ExpensePaymentBusiness.GetExpense(dtpkrFromDate.Value, dtpkrToDate.Value);

            return new ReportDataSource("objExpensePayment", table);
        }
    }
}
