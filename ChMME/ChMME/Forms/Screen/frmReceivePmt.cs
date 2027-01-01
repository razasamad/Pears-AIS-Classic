using System;
using System.Collections.Generic;
using System.Data;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmReceivePmt : Form
    {
        #region Members
        private ucSelectionGrid _ucParties;
        private ucSelectionGrid _ucInvoiceLines;
        private string _xmlReceivingLines;
        private string _xmlReceiving;
        private bool _isAllowedToSave = false;
        #endregion

        public frmReceivePmt()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmReceivePmt_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Receive Payment", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
            helpHandler.RegisterControls(pnlBody);
        }

        private void frmReceivePmt_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ReceivePayment);
        }

        protected override void AddRecord()
        {
            receivePaymentBindingSource.SuspendBinding();
            helpHandler.ClearControls();

            btnGetInvoice.Enabled = false;
            receivingNumberTextBox.Text = BaseBusiness.GenerateCode("00", "ReceivePayment");
        }

        protected override void SaveRecord()
        {
            if (_isAllowedToSave)
            {
                try
                {
                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (ReceivePaymentBusiness.SaveReceivePayment(_xmlReceiving, _xmlReceivingLines))
                        {
                            MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                        }

                        tran.Complete();
                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                MessageBox.Show("Not allowed to save this record.");
            }
        }

        protected override void SearchRecord()
        {
            receivePaymentBindingSource.EndEdit();
            receivePaymentBindingSource.ResumeBinding();

            helpHandler.ClearControls();

            DateTime baseDate = receivingDateDateTimePicker.Value;

            // get whole month invoice
            // but only if InvoiceNumber is not provided
            // this logic implements in DB
            DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
            DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

            try
            {
                frmSearch searchWindow = new frmSearch("Receive Payment", ReceivePaymentBusiness.GetReceivePayment(fromDate, toDate, receivingNumberTextBox.Text, _ucParties.SelectedKeyID),
                    ReceivePaymentBusiness.DeleteReceivePayment);

                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    receivePaymentBindingSource.DataSource = searchWindow.DataSource;
                    receivePaymentBindingSource.Position = searchWindow.SearchGrid.Grid.SelectedRows[0].Index;
                    DataRowView selectedInvoice = receivePaymentBindingSource.Current as DataRowView;
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        #region Events
        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            helpHandler.ClearControls();
        }

        private void frmReceivePmt_Load(object sender, EventArgs e)
        {
            helpHandler.ClearControls();
            WindowState = FormWindowState.Maximized;
            btnGetInvoice.Enabled = false;
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {/*
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                invoiceComboBox.SelectedIndex = invoiceComboBox.Items.IndexOf((receivePaymentBindingSource.Current as DataRowView)["InvoiceNumber"]);

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }*/
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            _ucParties = new ucSelectionGrid("Party");
            _ucParties.DataSource = ReceivePaymentBusiness.GetParty(partyNameTextbox.Text);
            _ucParties.LoadIntoParent(pnlPartyNames);

            if (_ucParties.DataSource.Rows.Count > 0)
            {
                btnGetInvoice.Enabled = true;
            }
        }

        private void modeOfPaymentComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (modeOfPaymentComboBox.SelectedIndex > 0)
            {
                //receivedAmountTextBox.Enabled = false;
                checkNumberTextBox.Enabled =
                bankNameTextBox.Enabled = true;
            }
            else
            {
                //receivedAmountTextBox.Enabled = true;
                checkNumberTextBox.Enabled =
                bankNameTextBox.Enabled = false;
            }
        }

        private void btnGetInvoice_Click(object sender, EventArgs e)
        {
            if (_ucParties.SelectedKeyID <= 0)
            {
                MessageBox.Show("First, select Invoice from Invoice table.");
                return;
            }

            _ucInvoiceLines = new ucSelectionGrid("Invoice Lines");
            _ucInvoiceLines.DataSource = ReceivePaymentBusiness.GetReceivePaymentLines(_ucParties.SelectedKeyID);
            pnlInvoiceLines.Controls.Clear();
            pnlInvoiceLines.Controls.Add(_ucInvoiceLines);
            _ucInvoiceLines.Size = new System.Drawing.Size(pnlInvoiceLines.Size.Width, pnlPartyNames.Size.Height);
            _ucInvoiceLines.Grid.ClearSelection();
            _ucInvoiceLines.Show();
        }

        private void btnPaid_Click(object sender, EventArgs e)
        {
            btnGetInvoice_Click(sender, e);

            DataTable invoices = new DataTable();
            string[] colNames = { "New Balance", "Paid Amount" };
            DataColumn colNewBalance = new DataColumn(colNames[0], typeof(double));
            DataColumn colPaidAmount = new DataColumn(colNames[1], typeof(double));
            List<object[]> receivingList = new List<object[]>();

            double receivingAmount = HelperFunction.GetUpto2Decimals(receivedAmountTextBox.Text);
            double runningReceiving = 0;
            double paidAmount = 0;
            double invoiceAmount = 0;
            double oldBalance = 0;
            double newBalanceAmount = 0;

            double totalInvoiceAmount = 0;

            invoices = _ucInvoiceLines.DataSource;
            runningReceiving = receivingAmount;

            invoices.Columns.Add(colPaidAmount);
            invoices.Columns.Add(colNewBalance);

            foreach (DataRow row in invoices.Rows)
            {
                invoiceAmount = Convert.ToDouble(row["Invoice Amount"]);
                totalInvoiceAmount += oldBalance = Convert.ToDouble(row["Invoice Balance"]);

                newBalanceAmount = oldBalance - HelperFunction.GetUpto2Decimals(runningReceiving);
                newBalanceAmount = (newBalanceAmount <= 0) ? 0 : HelperFunction.GetUpto2Decimals(newBalanceAmount);
                paidAmount = HelperFunction.GetUpto2Decimals(oldBalance - newBalanceAmount);

                row[colNames[0]] = newBalanceAmount;
                row[colNames[1]] = paidAmount;

                runningReceiving -= invoiceAmount;

                receivingList.Add(new object[] { row["PkPartyDesignID"], paidAmount });

                if (runningReceiving <= 0)
                    break;
            }

            _ucInvoiceLines.Grid.AutoResizeColumns();

            // if receiving amount is exceeding
            // then donot allow to save payment
            if (totalInvoiceAmount < receivingAmount)
            {
                _isAllowedToSave = false;
                MessageBox.Show("Receiving amount is exceeding by total amount.");
            }
            else
            {
                _isAllowedToSave = true;
                _ucInvoiceLines.DataSource = invoices;
                ///_ucInvoiceLines.Refresh();
                _ucInvoiceLines.Size = new System.Drawing.Size(pnlInvoiceLines.Size.Width, pnlPartyNames.Size.Height);


                // generate XML for TotalReceiving
                _xmlReceiving =
                        ReceivePayment.GetXmlPayment(receivingAmount, receivingDateDateTimePicker.Value, checkNumberTextBox.Text,
                                                    bankNameTextBox.Text, modeOfPaymentComboBox.SelectedIndex, receivingNumberTextBox.Text);

                // generate XML for ReceivingLines
                _xmlReceivingLines =
                        ReceivePayment.GetXmlPaymentLines(receivingList);
            }
        }
        #endregion
    }
}
