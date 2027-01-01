using System;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmInvoice : Form
    {
        public frmInvoice()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmInvoice_FormClosing);
        }

        #region Events
        private void frmInvoice_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Invoice);
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                BO.Invoice invoice = new Invoice();

                invoice.DeliveredSuits = Convert.ToInt32(deliveredSuitsTextBox.Text);
                invoice.DeliveryInFabricLength = Convert.ToDecimal(deliveryInFabricLengthTextBox.Text);
                invoice.FkOrderID = Convert.ToInt32(orderComboBox.SelectedValue);
                invoice.InvoiceAmount = Convert.ToDouble(invoiceAmountTextBox.Text);
                invoice.InvoiceDate = invoiceDateDateTimePicker.Value;
                invoice.InvoiceNumber = Convert.ToString(invoiceNumberTextBox.Text);

                using (TransactionScope tran = new TransactionScope())
                {
                    if (InvoiceBusiness.SaveInvoice(invoice))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            DataTable orderTable = OrderBusiness.GetOrder();
            DataRow row = orderTable.NewRow();
            row["PkOrderID"] = -1;
            row["OrderNumber"] = "[Select Order]";
            orderTable.Rows.InsertAt(row, 0);

            orderBindingSource.DataSource = orderTable;

            ClearFields(true);
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    invoiceBindingSource.DataSource = InvoiceBusiness.GetInvoice(null, null, invoiceNumberTextBox.Text);
            //    SetFieldsEnable(grid: true);
            //}
            //catch (Exception exp)
            //{
            //    MessageBox.Show(exp.Message);
            //}

            invoiceBindingSource.EndEdit();
            invoiceBindingSource.ResumeBinding();

            ClearFields();
            SetButtonsEnable(search: true, add: true, remove: true);

            try
            {
                DataTable table = InvoiceBusiness.GetInvoice(null, null, invoiceNumberTextBox.Text);

                if (table.Rows.Count > 0)
                {
                    try
                    { invoiceBindingSource.DataSource = null; }
                    catch
                    { }

                    invoiceBindingSource.DataSource = table;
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

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (invoiceBindingSource.Position > -1 && invoiceBindingSource.Current != null)
                {
                    invoiceBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)invoiceBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                        InvoiceBusiness.DeleteInvoice(int.Parse(row["PkInvoiceID"].ToString())))
                    {
                        invoiceBindingSource.RemoveCurrent();
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));

                        ClearFields(true);
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            invoiceBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, false);
            SetButtonsEnable(save: true, search: true);

            invoiceNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Invoice");
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                invoiceBindingSource.Position = grdSearch.SelectedRows[0].Index;

                if (invoiceBindingSource.Position >= 0)
                {
                    DataRowView selectedInvoice = invoiceBindingSource.Current as DataRowView;

                    orderComboBox.SelectedIndex = orderBindingSource.Find("PkOrderID", selectedInvoice["FkOrderID"]);
                }

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }
        #endregion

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
            // search fields
            if (isClearAll)
            {
                invoiceNumberTextBox.Text = string.Empty;
            }

            invoiceDateDateTimePicker.Text =
            deliveredSuitsTextBox.Text =
            deliveryInFabricLengthTextBox.Text =
            invoiceAmountTextBox.Text =
            string.Empty;

            orderComboBox.SelectedIndex = 0;
        }
        #endregion        
    }
}
