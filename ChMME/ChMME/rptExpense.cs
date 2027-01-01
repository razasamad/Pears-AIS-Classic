using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class rptExpense : Form
    {
        private ArrayList employeeList = new ArrayList();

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
            //dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = dtpkrFromDate.Text = DateTime.Now.ToString();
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
            ExpenseBindingSource.DataSource = ReportSource();
            rptvExpense.RefreshReport();
        }

        private List<ExpensePayment> ReportSource()
        {
            List<ExpensePayment> list = null;

            DateTime fromDate = dtpkrFromDate.Value;
            DateTime toDate = dtpkrToDate.Value;

            // from day of From-Month
            fromDate = fromDate.AddDays(-fromDate.Day + 1);

            // to last day of To-Month
            toDate = toDate.AddMonths(1).AddDays(-toDate.Day);


            list = ExpensePaymentBusiness.GetAllExpensePrint(fromDate, toDate);

            return list;
        }
    }
}
