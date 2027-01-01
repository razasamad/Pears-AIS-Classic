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
        frmSearch searchWindow;

        public frmSalaryPaymentPolicy()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmSalaryPaymentPolicy_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Salary Payment Policy", AddRecord, SaveRecord, SearchRecord, pnlTopControls, SyncRecord);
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

                    if (SalaryPaymentPolicyBusiness.SaveSalaryPaymentPolicy(policyNumberTextBox.Text, searchWindow.SelectedKeyID, SalaryPolicyLine.SetSalaryPolicy(lines)))
                    {
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                    }

                    tran.Complete();
                }
            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                _ucControlStrip.AllowToMaintainControlStatus();
            }
        }

        protected override void SearchRecord()
        {
            salaryPolicyBindingSource.EndEdit();

            helpHandler.ClearControls();

            try
            {
                searchWindow = new frmSearch(
                                                "Salary Payment Policy",
                                                SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicy(policyNumberTextBox.Text),
                                                SalaryPaymentPolicyBusiness.DeleteSalaryPaymentPolicy
                                                );
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    _ucControlStrip.SetToUpdateMode(true);

                    string policyNumber = string.Empty;

                    salaryPolicyLineBindingSource.DataSource = SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicyLine(searchWindow.SelectedKeyID, out policyNumber);

                    policyNumberTextBox.Text = policyNumber;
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

        private void frmSalaryPaymentPolicy_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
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
            bool isNewEmployee;

            foreach (DataRow emp in employee.Rows)
            {
                isNewEmployee = false;

                // add this employee
                empID = Convert.ToInt32(emp["PkEmployeeID"]);
                empName = Convert.ToString(emp["EmployeeName"]);

                foreach (SalaryPolicyLine line in salaryPolicyLineBindingSource.List)
                {
                    if (line.EmployeeID == empID)
                    {
                        isNewEmployee = false;
                        break;
                    }
                    else
                    {
                        isNewEmployee = true;
                    }
                }

                if (isNewEmployee)
                {
                    salaryPolicyLineBindingSource.Add(
                                  new SalaryPolicyLine() { EmployeeID = empID, EmployeeName = empName, EmployeeSalary = 0 });
                }
            }
        }
        #endregion
    }
}
