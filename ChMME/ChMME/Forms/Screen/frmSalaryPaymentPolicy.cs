using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmSalaryPaymentPolicy : Form
    {
        public frmSalaryPaymentPolicy()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmSalaryPaymentPolicy_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Salary Payment Policy", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        void frmSalaryPaymentPolicy_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Policy);
        }

        protected override void AddRecord()
        {
            bool isPolicyUsing = SalaryPaymentPolicyBusiness.GetPolicyUsageBySalaryMonth(DateTime.Now);

            // if some policy already in use
            if (isPolicyUsing)
            {
                MessageBox.Show(HelperFunction.GetMessageById(504));
            }
            else
            {
                AddAllEmployeesForPolicy();

                helpHandler.ClearControls();

                policyNumberTextBox.Text = BaseBusiness.GenerateCode("PLN", "SalaryPaymentPolicy");
            }
        }

        protected override void SaveRecord()
        {
            salaryPolicyLineBindingSource.EndEdit();

            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    IEnumerable<SalaryPolicyLine> lines = salaryPolicyLineBindingSource.List as IEnumerable<SalaryPolicyLine>;

                    if (SalaryPaymentPolicyBusiness.SaveSalaryPaymentPolicy(policyNumberTextBox.Text, -1, SalaryPolicyLine.SetSalaryPolicy(lines)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }
            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SearchRecord()
        {
            salaryPolicyBindingSource.EndEdit();

            helpHandler.ClearControls();

            try
            {
                frmSearch searchWindow = new frmSearch(
                                                "Salary Payment Policy",
                                                SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicy(policyNumberTextBox.Text),
                                                SalaryPaymentPolicyBusiness.DeleteSalaryPaymentPolicy
                                                );
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    salaryPolicyLineBindingSource.DataSource = SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicyLine(searchWindow.SelectedKeyID);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SyncRecord()
        {
            AddNewEmployeesForPolicy();
        }

        #region Method
        private void AddAllEmployeesForPolicy()
        {
            salaryPolicyLineBindingSource.Clear();

            DataTable employee = EmployeeBusiness.GetEmployees(2);

            foreach (DataRow record in employee.Rows)
            {
                salaryPolicyLineBindingSource.Add(
                    new SalaryPolicyLine()
                    {
                        EmployeeID = Convert.ToInt32(record["PkEmployeeID"]),
                        EmployeeName = Convert.ToString(record["EmployeeName"]),
                        EmployeeSalary = 0
                    });
            }
        }

        private void AddNewEmployeesForPolicy()
        {
            DataTable employee = EmployeeBusiness.GetEmployees(2);
            string empName;
            int empID;

            foreach (DataRow emp in employee.Rows)
            {
                // add this employee
                empID = Convert.ToInt32(emp["PkEmployeeID"]);
                empName = Convert.ToString(emp["EmployeeName"]);

                BindingSource policy = salaryPolicyLineBindingSource;

                salaryPolicyLineBindingSource.Filter = "EmployeeName = '" + empName + "'";


                if (grdEmployeeSalary.Rows.Count == 0)
                {
                    salaryPolicyLineBindingSource.List.Add(
                        new SalaryPolicyLine() { EmployeeID = empID, EmployeeName = empName });
                }

                // find in the list
                //object policyLine = policy[policy.IndexOf(policy.Find("EmployeeID", empID))];

                // if not exists in the list then add
                //if (policyLine == null)
                //{
                //    salaryPolicyLineBindingSource.List.Add(
                //        new SalaryPolicyLine() { EmployeeID = empID, EmployeeName = empName });
                //}
            }
        }
        #endregion
    }
}
