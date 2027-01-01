/* Modification History
 ***********************************************************
 *  Created By  :   Raza us Samad
 *  Created On  :   Dec 24, 2011
 *  Module      :   Multiple Document Intereface
 *  Description :   -
 ***********************************************************
 *
 ***********************************************************
 */
using System;
using ChMME.Forms.Screen;
using System.Windows.Forms;
using ChMME.Forms.Report;

namespace ChMME
{
    public partial class mdiMain : Form
    {
        #region Constructor
        public mdiMain()
        {
            InitializeComponent();
        }
        #endregion

        #region Events
        #region Core Functional
        private void miEmployee_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmEmployee(), MdiInformer.Windows.Employee, this);
        }

        private void miPurchasePrice_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmPurchasePrice(), MdiInformer.Windows.PurchasePrice, this);
        }

        private void miProduction_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmProduction(), MdiInformer.Windows.Production, this);
        }

        private void miCostCalculation_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmCostCalculation(), MdiInformer.Windows.CostCalculation, this);
        }

        private void miOrder_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmOrder(), MdiInformer.Windows.Order, this);
        }

        private void miInvoice_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmInvoice(), MdiInformer.Windows.InvoiceBill, this);
        }

        private void miPolicy_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmSalaryPaymentPolicy(), MdiInformer.Windows.Policy, this);
        }

        private void miExpensePmt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmExpensePmt(), MdiInformer.Windows.ExpensePayment, this);
        }

        private void miSalaryPmt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmSalaryPmt(), MdiInformer.Windows.SalaryPayment, this);
        }

        private void miReceivePmt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmReceivePmt(), MdiInformer.Windows.ReceivePayment, this);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            new dlgAbout().ShowDialog();
        }

        private void mdiMain_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel.Text = "Login Time : " + DateTime.Now;
        }

        private void miCloseAllOpen_Click(object sender, EventArgs e)
        {
            foreach (MdiInformer.Windows item in Enum.GetValues(typeof(MdiInformer.Windows)))
            {
                if (MdiInformer.IsOpen(item))
                    MdiInformer.CloseWindow(item);
            }

            foreach (Form frm in MdiChildren)
            {
                frm.Close();
            }

        }
        #endregion

        #region Sheets
        private void miInvoiceBalSheet_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmOrderBalanceSheet(), MdiInformer.Windows.InvoiceBalanceSheet, this);
        }

        private void miSalarySheet_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmPaidSalaryBalanceSheet(MdiInformer.Windows.MonthlySalarySheet), MdiInformer.Windows.MonthlySalarySheet, this);
        }

        private void miPaidSalaryBalSheet_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmPaidSalaryBalanceSheet(MdiInformer.Windows.PaidSalaryBalanceSheet), MdiInformer.Windows.PaidSalaryBalanceSheet, this);
        }
        #endregion

        #region Reports
        private void miOrderRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptOrder(), MdiInformer.Windows.OrderReport, this);
        }

        private void miProductionRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptProduction(), MdiInformer.Windows.ProductionReport, this);
        }

        private void miCostRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptCostCal(), MdiInformer.Windows.CostCalculationReport, this);
        }

        private void miExpenseRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptExpense(), MdiInformer.Windows.InvoiceReport, this);
        }

        private void miInvoiceRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptInvoiceBill(), MdiInformer.Windows.InvoiceReport, this);
        }

        private void miEarnedProBalRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptProductionEarn(), MdiInformer.Windows.ReceivingBalanceReport, this);
        }

        private void miPaidSalBalRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptPaidSalaryBalanceSheet(MdiInformer.Windows.PaidSalaryBalanceReport), MdiInformer.Windows.PaidSalaryBalanceReport, this);
        }

        private void miMonthlySalRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptPaidSalaryBalanceSheet(MdiInformer.Windows.MonthlySalaryReport), MdiInformer.Windows.MonthlySalaryReport, this);
        }

        private void miInvoiceBalRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptOrderBalance(), MdiInformer.Windows.InvoiceBalanceReport, this);
        }
        #endregion
        #endregion
    }
}