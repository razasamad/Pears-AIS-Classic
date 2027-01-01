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

        private void miExpense_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmExpense(), MdiInformer.Windows.Expense, this);
        }

        private void miSalary_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmSalary(), MdiInformer.Windows.Salary, this);
        }

        private void miSalaryRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptSalary(), MdiInformer.Windows.SalaryReport, this);
        }

        private void miProduction_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmProduction(), MdiInformer.Windows.Production, this);
        }

        private void miBilling_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmBilling(), MdiInformer.Windows.Billing, this);
        }

        private void miBillingRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptBilling(), MdiInformer.Windows.BillingReport, this);
        }

        private void miProductionRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptProduction(), MdiInformer.Windows.ProductionReport, this);
        }

        private void miExpenseRpt_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new rptExpense(), MdiInformer.Windows.ExpenseReport, this);
        }

        private void miCostCalculation_Click(object sender, EventArgs e)
        {
            MdiInformer.OpenForm(new frmCostCalculation(), MdiInformer.Windows.CostCalculation, this);
        }

        private void mnuAbout_Click(object sender, EventArgs e)
        {
            new dlgAbout().ShowDialog();
        }
        #endregion

        private void mdiMain_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel.Text = "Login Time : " + DateTime.Now;
        }
    }
}