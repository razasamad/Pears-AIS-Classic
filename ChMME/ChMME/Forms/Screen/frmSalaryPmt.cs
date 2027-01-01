using System;
using System.Data;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmSalaryPmt : Form
    {
        public frmSalaryPmt()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmSalary_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Salary Payment", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        protected override void AddRecord()
        {
            helpHandler.ClearControls();
        }

        protected override void SaveRecord()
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

        protected override void SearchRecord()
        {
            try
            {
                DateTime baseDate = salaryPaymentDateDateTimePicker.Value;

                DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
                DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

                frmSearch searchWindow = new frmSearch(
                                                "Salary Payment",
                                                SalaryPaymentBusiness.GetSalaryPayment(fromDate, toDate, Convert.ToInt32(employeeNameComboBox.SelectedValue)),
                                                SalaryPaymentBusiness.DeleteSalaryPayment
                                                );
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    salaryPaymentBindingSource.DataSource = searchWindow.DataSource;
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmSalary_Load(object sender, EventArgs e)
        {
            HelperFunction.SetSearchControlColor(employeeNameComboBox, salaryOfMonthDateTimePicker);
            helpHandler.ClearControls();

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


            salaryPaymentDateDateTimePicker.Focus();
            WindowState = FormWindowState.Maximized;
        }

        private void frmSalary_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.SalaryPayment);
        }
    }
}
