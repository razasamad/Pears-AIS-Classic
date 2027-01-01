using System;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmSalaryPaymentPolicy : Form
    {
        public frmSalaryPaymentPolicy()
        {
            InitializeComponent();
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            grdEmployeeSalary.EndEdit();

            using (TransactionScope tran = new TransactionScope())
            {
                try
                {
                    SalaryPolicy policy = new SalaryPolicy();

                    if (SalaryPaymentPolicyBusiness.SaveSalaryPaymentPolicy(policyNumberTextBox.Text, policy.SetSalaryPolicy(grdEmployeeSalary)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }

                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void frmPolicy_Load(object sender, EventArgs e)
        {
            employeeBindingSource.DataSource = EmployeeBusiness.GetEmployees(-1);
        }
    }
}
