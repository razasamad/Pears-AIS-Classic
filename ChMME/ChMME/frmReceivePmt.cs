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
        private ucSelectionGrid _ucParties;
        private ucSelectionGrid _ucInvoiceLines;
        private string _xmlReceivingLines;
        private string _xmlReceiving;
        private bool _isAllowedToSave = false;

        public frmReceivePmt()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmReceivePmt_FormClosing);
        }

        private void frmReceivePmt_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ReceivePayment);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {/*
            receivePaymentBindingSource.EndEdit();

            ClearFields();
            SetButtonsEnable(search: true, add: true, remove: true);

            try
            {
                DateTime baseDate = receivingDateDateTimePicker.Value;

                // get whole month invoice
                // but only if InvoiceNumber is not provided
                // this logic implements in DB
                DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
                DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

                string invoiceNum = (invoiceComboBox.SelectedIndex == 0) ? string.Empty : invoiceComboBox.SelectedText;

                DataTable table = ReceivePaymentBusiness.GetReceivePayment(fromDate, toDate, invoiceNum);

                if (table.Rows.Count > 0)
                {
                    try
                    { receivePaymentBindingSource.DataSource = null; }
                    catch
                    { }

                    receivePaymentBindingSource.DataSource = table;
                    SetFieldsEnable(grid: true);
                }
                else
                {
                    SetFieldsEnable();
                }
            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }*/
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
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

                    SetButtonsEnable(add: true, search: true);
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

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {/*
                if (receivePaymentBindingSource.Position > -1 && receivePaymentBindingSource.Current != null)
                {
                    receivePaymentBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)receivePaymentBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103),
                        HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes &&
                        ReceivePaymentBusiness.DeleteReceivePayment(int.Parse(row["PkReceivePaymentID"].ToString())))
                    {
                        invoiceBindingSource.RemoveCurrent();
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                    }

                    ClearFields(true);
                }*/
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            receivePaymentBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, false);
            SetButtonsEnable(save: true, search: true);

            btnGetInvoice.Enabled = false;
            receivingNumberTextBox.Text = BaseBusiness.GenerateCode("00", "ReceivePayment");
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void frmReceivePmt_Load(object sender, EventArgs e)
        {
            _ucParties = new ucSelectionGrid();
            pnlPartyNames.Controls.Add(_ucParties);
            _ucParties.Show();

            ClearFields(true);
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
            btnGetInvoice.Enabled = false;
        }

        #region Methods
        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void SetFieldsEnable(bool partyName = true, bool designName = true, bool fabricName = true, bool operatorCombo = true,
            bool helperCombo = true, bool designStitch = false, bool colorCode = false, bool description = false, bool previousStitch = false,
            bool headOff = false, bool numberOfRounds = false, bool sequence = false, bool zari = false, bool stitchYard = false,
            bool suits = false, bool totalYard = false, bool totalStitch = false, bool currentStitch = false, bool grid = false)
        {/*
            partyNameCombobox.Enabled = partyName;
            designNameTextBox.Enabled = designName;
            fabricNameTextBox.Enabled = fabricName;
            cboOperator.Enabled = operatorCombo;
            cboHelper.Enabled = helperCombo;
            designStitchTextBox.Enabled = designStitch;
            colorCodeTextBox.Enabled = colorCode;
            descriptionTextBox.Enabled = description;
            headOffTextBox.Enabled = headOff;
            numberOfRoundsTextBox.Enabled = numberOfRounds;
            sequenceTextBox.Enabled = sequence;
            zariTextBox.Enabled = zari;
            stitchYardTextBox.Enabled = stitchYard;
            suitsTextBox.Enabled = suits;
            totalYardTextBox.Enabled = totalYard;
            totalStitchTextBox.Enabled = totalStitch;
            currentStitchTextBox.Enabled = currentStitch;*/

            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {/*
            if (isClearAll)
                invoiceComboBox.SelectedIndex = 0;

            receivedAmountTextBox.Text = string.Empty;*/
        }
        #endregion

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
            _ucParties = new ucSelectionGrid();
            _ucParties.Size = new System.Drawing.Size(pnlPartyNames.Size.Width, pnlPartyNames.Size.Height);
            _ucParties.DataSource = ReceivePaymentBusiness.GetParty(partyNameTextbox.Text);
            pnlPartyNames.Controls.Clear();
            pnlPartyNames.Controls.Add(_ucParties);
            _ucParties.Grid.ClearSelection();
            _ucParties.Show();

            if (_ucParties.DataSource.Rows.Count > 0)
                btnGetInvoice.Enabled = true;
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
            _ucInvoiceLines = new ucSelectionGrid();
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
    }
}
