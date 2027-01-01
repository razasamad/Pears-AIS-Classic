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
using System.Windows.Forms;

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
        private void miEmployee_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmEmployee(), MdiInformer.Windows.Employee, this);
        }
        
        private void miProduction_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmProduction(), MdiInformer.Windows.Production, this);
        }
        
        private void miCostCalculation_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmCostCalculation(), MdiInformer.Windows.CostCalculation, this);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            new dlgAbout().ShowDialog();
        }

        private void mdiMain_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel.Text = "Login Time : " + DateTime.Now;
        }

        private void miOrder_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmOrder(), MdiInformer.Windows.Order, this);
        }

        private void miInvoice_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmInvoice(), MdiInformer.Windows.Invoice, this);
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

        private void miSalaryRpt_Click(object sender, EventArgs e)
        {
            //MdiInformer.OpenForm(new rptSalary(), MdiInformer.Windows.SalaryReport, this);
        }

        private void miProductionRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptProduction(), MdiInformer.Windows.ProductionReport, this);
        }

        private void miExpenseRpt_Click(object sender, EventArgs e)
        {
            //MdiInformer.OpenForm(new rptExpense(), MdiInformer.Windows.ExpenseReport, this);
        }

        private void miOrderRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptOrder(), MdiInformer.Windows.OrderReport, this);
        }

        private void miCostRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptCostCal(), MdiInformer.Windows.CostCalculationReport, this);
        }

        private void miInvoiceRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptInvoice(), MdiInformer.Windows.InvoiceReport, this);
        }

        private void miReceiveRpt_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}