using System;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmPaidSalaryBalanceSheet : Form
    {
        private bool RegisteredAsBS = false;

        internal frmPaidSalaryBalanceSheet(MdiInformer.Windows RegisteredAs)
        {
            InitializeComponent();

            if (RegisteredAs == MdiInformer.Windows.PaidSalaryBalanceSheet)
            {
                tslblFormName.Text = "Paid Salary Balance Sheet";
                RegisteredAsBS = true;
                FormClosing += new FormClosingEventHandler(frmPaidSalaryBalanceSheet_FormClosing);
            }
            else
            {
                tslblFormName.Text = "Monthly Salary Sheet";
                RegisteredAsBS = false;
                FormClosing += new FormClosingEventHandler(frmMonthlySalarySheet_FormClosing);
            }
        }

        void frmMonthlySalarySheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.MonthlySalarySheet);
        }

        void frmPaidSalaryBalanceSheet_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.PaidSalaryBalanceSheet);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (RegisteredAsBS)
                grdSearchResult.DataSource = SalaryPaymentBusiness.GetPaidSalaryBalanceSheet(salaryMonthDateTimePicker.Value);
            else
                grdSearchResult.DataSource = SalaryPaymentBusiness.GetMonthlySalarySheet(salaryMonthDateTimePicker.Value);


            if (grdSearchResult.Rows.Count > 0)
            {
                if (grdSearchResult.Columns.Contains("EmpID"))
                    grdSearchResult.Columns["EmpID"].Visible = false;

                lblNoRecord.Visible = false;
            }
            else
            {
                lblNoRecord.Visible = true;
            }
        }

        private void frmSalaryBalanceSheet_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }
    }
}
