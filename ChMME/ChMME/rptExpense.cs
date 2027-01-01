using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class rptExpense : Form
    {
        private ArrayList employeeList = new ArrayList();

        public rptExpense()
        {
            InitializeComponent();
        }

        private void rptExpense_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            //dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = dtpkrFromDate.Text = DateTime.Now.ToString();

            FillExpense();
        }

        private void rptExpense_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ExpenseReport);
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvExpense);
            rptvExpense.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {/*
            // get employee
            if (tscboExpense.SelectedIndex >= 2)
            {
                ExpenseBindingSource.DataSource = ReportSource(true);
            }
            // get expense
            else
            {
                ExpenseBindingSource.DataSource = ReportSource();
            }

            rptvExpense.RefreshReport();*/
        }

        private List<Expense> ReportSource(bool GetEmployeeSalaryOnly = false)
        {
            List<Expense> list = null;
            DateTime fromDate = dtpkrFromDate.Value.AddDays(-dtpkrFromDate.Value.Day + 1);

            DateTime tmpMonth = dtpkrToDate.Value.AddMonths(1);
            tmpMonth = tmpMonth.AddDays(-tmpMonth.Day);

            DateTime toDate = tmpMonth;

            // get selected employee salary record
            if (GetEmployeeSalaryOnly)
            {
                int expense = -1;

                // if get all employee salary is selected
                // then return all employee salary
                if (tscboExpense.SelectedIndex > 2)
                    expense = int.Parse(employeeList[tscboExpense.SelectedIndex - 3].ToString());

                list = ExpenseBusiness.GetEmployeeSalaryPrint(fromDate, toDate, expense);
            }
            else
            {
                list = ExpenseBusiness.GetAllExpensePrint(fromDate, toDate, tscboExpense.SelectedIndex == 1);
            }

            return list;
        }

        private void FillExpense()
        {
            //DataTable table = EmployeeBusiness.GetEmployees();

            tscboExpense.Items.Add("All Expenses");
            tscboExpense.Items.Add("All Fix Expenses");
            tscboExpense.Items.Add("All Employee Salary");

            //foreach (DataRow row in table.Rows)
            //{
            //    tscboExpense.Items.Add(row["EmployeeName"].ToString());
            //    employeeList.Add(row["pkEmployeeId"].ToString());
            //}

            tscboExpense.SelectedIndex = 0;
        }
    }
}
