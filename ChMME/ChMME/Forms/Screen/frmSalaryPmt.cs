using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using System.Transactions;

namespace ChMME
{
    public partial class frmSalaryPmt : Form
    {
        private int selectedValue;

        public frmSalaryPmt()
        {
            InitializeComponent();
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SalaryPayment payment = new SalaryPayment()
                {
                    FkEmployeeID = Convert.ToInt32(employeeNameComboBox.SelectedValue),
                    FkSalaryPaymentPolicyID = Convert.ToInt32((salaryPolicyBindingSource.Current as DataRowView)["PkSalaryPaymentPolicyID"]),
                    PaidSalaryAmount = HelperFunction.GetUpto2Decimals(Convert.ToDouble(paidSalaryAmountTextBox.Text)),
                    SalaryOfMonth = salaryOfMonthDateTimePicker.Value,
                    SalaryPaymentDate = salaryPaymentDateDateTimePicker.Value
                };

                using (TransactionScope tran = new TransactionScope())
                {
                    if (SalaryPaymentBusiness.SaveSalaryPayment(payment))
                    {
                        tran.Complete();
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmSalary_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);

            try
            {
                DataTable employees = EmployeeBusiness.GetEmployees(employeeType: -1);
                DataRow row = employees.NewRow();
                row["PkEmployeeID"] = -1;
                row["EmployeeName"] = "[Select Employee]";
                employees.Rows.InsertAt(row, 0);

                employeeBindingSource.DataSource = employees;

                salaryPolicyBindingSource.DataSource = SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicy(onlyActive: true);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            ClearFields(true);
            salaryPaymentDateDateTimePicker.Focus();
            WindowState = FormWindowState.Maximized;
        }

        private void ClearFields(bool isClearAll = false)
        {
            if (isClearAll)
            {
            }
        }

        private void SetFieldsEnable(bool grid = false)
        {
            gbSearchResult.Visible = grid;
        }

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void frmSalary_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.SalaryPayment);
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes &&
                        SalaryPaymentBusiness.DeleteSalaryPayment(selectedValue))
                    {
                        tran.Complete();

                        selectedValue = 0;
                        grdSearch.Rows.RemoveAt(grdSearch.SelectedRows[0].Index);
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime baseDate = salaryPaymentDateDateTimePicker.Value;

                DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
                DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

                salaryPaymentBindingSource.DataSource =
                    SalaryPaymentBusiness.GetSalaryPayment(fromDate, toDate, Convert.ToInt32(employeeNameComboBox.SelectedValue));

                if (grdSearch.Rows.Count > 0)
                {
                    //grdSearch.Columns["PkSalaryID"].Visible = false;
                    SetFieldsEnable(grid: true);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                //selectedValue = Convert.ToInt32(grdSearch["PkSalaryID", e.RowIndex].Value);
                salaryPaymentBindingSource.Position = grdSearch.SelectedRows[0].Index;
                selectedValue = Convert.ToInt32((salaryPaymentBindingSource.Current as DataRowView).Row["PkSalaryPaymentID"]);

                SetFieldsEnable(grid: true);

                SetButtonsEnable(add: true, remove: true, save: false, search: true);
            }
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields(true);
            SetFieldsEnable(grid: true);
            SetButtonsEnable(save: true, search: true);
        }
    }
}
