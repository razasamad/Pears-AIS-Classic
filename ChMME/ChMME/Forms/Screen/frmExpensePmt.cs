using System;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmExpensePmt : Form
    {
        const string PKExpenseID = "PkExpensePaymentID";

        public frmExpensePmt()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmExpensePmt_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Expense Payment", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        void frmExpensePmt_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ExpensePayment);
        }

        protected override void SaveRecord()
        {
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    if (ExpensePaymentBusiness.SaveExpense(expensePaymentDateDateTimePicker.Value, expensePaymentNameTextBox.Text, Convert.ToDouble(expensePaidAmountTextBox.Text)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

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
            helpHandler.ClearControls();

            try
            {
                DateTime baseDate = expensePaymentDateDateTimePicker.Value;

                DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
                DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

                frmSearch searchWindow = new frmSearch("Expense Payment", ExpensePaymentBusiness.GetExpense(fromDate, toDate), BusinessGenerics.enmDBTable.ExpensePayment);
                searchWindow.ShowDialog();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void AddRecord()
        {
            helpHandler.ClearControls();
        }

        #region Events
        private void frmExpense_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            HelperFunction.SetSearchControlColor(expensePaymentDateDateTimePicker);
            helpHandler.ClearControls();
            expensePaymentDateDateTimePicker.Focus();
        }
        #endregion
    }
}
