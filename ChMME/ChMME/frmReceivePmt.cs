using System;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmReceivePmt : Form
    {
        public frmReceivePmt()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmReceivePmt_FormClosing);
        }

        void frmReceivePmt_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ReceivePayment);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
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
            { MessageBox.Show(exp.Message); }
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    if (ReceivePaymentBusiness.SaveReceivePayment(
                            receivingDateDateTimePicker.Value,
                            Convert.ToInt32(invoiceComboBox.SelectedValue),
                            HelperFunction.GetUpto2Decimals(Convert.ToDouble(receivedAmountTextBox.Text))))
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

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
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
                }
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
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void frmReceivePmt_Load(object sender, EventArgs e)
        {
            DataTable invoiceTable = InvoiceBusiness.GetInvoice(null, null);
            DataRow row = invoiceTable.NewRow();
            row["PkInvoiceID"] = -1;
            row["InvoiceNumber"] = "[Select Invoice]";
            invoiceTable.Rows.InsertAt(row, 0);

            invoiceBindingSource.DataSource = invoiceTable;

            ClearFields(true);
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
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
        {
            if (isClearAll)
                invoiceComboBox.SelectedIndex = 0;

            receivedAmountTextBox.Text = string.Empty;
        }
        #endregion

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                invoiceComboBox.SelectedIndex = invoiceComboBox.Items.IndexOf((receivePaymentBindingSource.Current as DataRowView)["InvoiceNumber"]);

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }
    }
}
