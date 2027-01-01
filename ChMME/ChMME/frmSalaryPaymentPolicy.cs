using System;
using System.Collections.Generic;
using System.Data;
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

            FormClosing += new FormClosingEventHandler(frmSalaryPaymentPolicy_FormClosing);
        }

        void frmSalaryPaymentPolicy_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Policy);
        }

        #region Events
        private void tsbtnSave_Click(object sender, EventArgs e)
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

                SetButtonsEnable(add: true, search: true);
            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmPolicy_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;

            employeeBindingSource.DataSource = EmployeeBusiness.GetEmployees(2);
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            int? policyId = SalaryPaymentPolicyBusiness.GetPolicyUsageBySalaryMonth(DateTime.Now);

            // if some policy already in use
            if (policyId.HasValue)
            {
                MessageBox.Show("Cannot Allow to create new policy");
            }
            else
            {
                AddAllEmployeesForPolicy();

                ClearFields(true);
                SetFieldsEnable(isReadonly: false, policyGrid: true);
                SetButtonsEnable(save: true, search: true);

                policyNumberTextBox.Text = BaseBusiness.GenerateCode("PLN", "SalaryPaymentPolicy");
            }
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (salaryPolicyBindingSource.Position > -1 && salaryPolicyBindingSource.Current != null)
                {
                    salaryPolicyBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)salaryPolicyBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes &&
                        SalaryPaymentPolicyBusiness.DeleteSalaryPaymentPolicy(int.Parse(row["PkSalaryPaymentPolicyID"].ToString())))
                    {
                        salaryPolicyBindingSource.RemoveCurrent();
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                    }

                    ClearFields(true);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            salaryPolicyBindingSource.EndEdit();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);
            SetFieldsEnable();

            try
            {
                DataTable table = SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicy(policyNumberTextBox.Text);

                if (table.Rows.Count > 0)
                {
                    try
                    { salaryPolicyBindingSource.DataSource = null; }
                    catch
                    { }

                    salaryPolicyBindingSource.DataSource = table;

                    SetFieldsEnable(searchGrid: true);
                }
                else
                {
                    SetFieldsEnable();
                }
            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void tsbtnSync_Click(object sender, EventArgs e)
        {
            AddNewEmployeesForPolicy();
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                salaryPolicyBindingSource.Position = grdSearch.SelectedRows[0].Index;

                try
                {
                    salaryPolicyLineBindingSource.DataSource =
                        SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicyLine(Convert.ToInt32((salaryPolicyBindingSource.Current as DataRowView)["PkSalaryPaymentPolicyID"]));

                    SetFieldsEnable(policyGrid: true, searchGrid: true);
                }
                catch { }
            }
        }
        #endregion

        #region Method
        private string SetFilter()
        {
            string filter = "";

            return (filter.ToString() != string.Empty) ? filter.ToString() : null;
        }

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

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

        private void SetFieldsEnable(
            bool isReadonly = true,
            bool policyGrid = false,
            bool searchGrid = false)
        {
            gbSearchResult.Visible = searchGrid;
            grdEmployeeSalary.Visible = policyGrid;

            // if in Add Mode, means Non-Readonly Grid
            // if in View Mode, means Readonly Grid
            grdEmployeeSalary.ReadOnly = isReadonly;
        }

        private void ClearFields(bool isClearAll = false)
        {
            policyNumberTextBox.Text =
            string.Empty;
        }
        #endregion

        private void grdEmployeeSalary_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
    }
}
