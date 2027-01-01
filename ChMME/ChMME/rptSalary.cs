using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class rptSalary : Form
    {
        public rptSalary()
        {
            InitializeComponent();

            this.tslblBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            this.toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            this.tsbtnSearch,
            this.tsbtnPrint});
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvExpense);
            rptvExpense.PrintDialog();
        }

        private void rptSalary_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.SalaryReport);
        }

        private void rptSalary_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            //dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = dtpkrFromDate.Text = DateTime.Now.ToString();
        }

        private List<ExpensePayment> ReportSource(bool GetEmployeeSalaryOnly = false)
        {
            List<ExpensePayment > list = null;

            DateTime fromDate = dtpkrFromDate.Value;
            DateTime toDate = dtpkrToDate.Value;

            // from day of From-Month
            fromDate = fromDate.AddDays(-fromDate.Day + 1);

            // to last day of To-Month
            toDate = toDate.AddMonths(1).AddDays(-toDate.Day);

            // get selected employee salary record
            //list = ExpensePaymentBusiness.GetEmployeeSalaryPrint(fromDate, toDate);

            return list;
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            // get employee
            ExpenseBindingSource.DataSource = ReportSource(true);

            rptvExpense.RefreshReport();
        }
    }
}
