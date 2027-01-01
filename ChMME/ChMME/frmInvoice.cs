using System;
using System.Data;
using System.Drawing;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmInvoice : Form
    {
        ucSelectionGrid _ucOrderStitch;
        ucSelectionGrid _ucPartyDesign;

        bool _isAllowedToSave = false;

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
            if (_isAllowedToSave)
            {
                try
                {
                    string xml = Invoice.GetXmlInvoice(invoiceNumberTextBox.Text, invoiceDateDateTimePicker.Value, invoiceAmountTextBox.Text, _ucPartyDesign.SelectedKeyID,
                        backDeliveredYardsTextBox.Text, backDeliveredCostTextBox.Text, damanDeliveredCostTextBox.Text, damanDeliveredYardsTextBox.Text,
                        dopattaDeliveredCostTextBox.Text, dopattaDeliveredYardsTextBox.Text, frontDeliveredCostTextBox.Text, frontDeliveredYardsTextBox.Text,
                        galaDeliveredCostTextBox.Text, galaDeliveredYardsTextBox.Text, _ucOrderStitch.SelectedKeyID);

                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (InvoiceBusiness.SaveInvoice(xml))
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
            else
            {
                MessageBox.Show("Not allowed to save this record");
            }
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            _ucPartyDesign = new ucSelectionGrid(ucSelectionGrid.ControlType.PartyDesign);
            pnlInvoiceItem.Controls.Add(_ucPartyDesign);
            _ucPartyDesign.Show();

            ClearFields(true);
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);

            btnPick.Enabled = false;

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

            btnPick.Enabled = false;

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

                    //orderComboBox.SelectedIndex = orderBindingSource.Find("PkOrderID", selectedInvoice["FkOrderID"]);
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
            invoiceAmountTextBox.Text =
            string.Empty;
        }
        #endregion

        private void btnGet_Click(object sender, EventArgs e)
        {
            pnlOrderStitch.Visible = false;
            btnPick.Enabled = false;

            _ucPartyDesign = new ucSelectionGrid(ucSelectionGrid.ControlType.PartyDesign);
            _ucPartyDesign.DataSource = BusinessControls.GetPartyDesign(partyNameTextbox.Text.Trim());
            pnlInvoiceItem.Controls.Clear();
            pnlInvoiceItem.Controls.Add(_ucPartyDesign);
            _ucPartyDesign.Grid.ClearSelection();
            _ucPartyDesign.Size = new Size(pnlInvoiceItem.Size.Width, pnlInvoiceItem.Size.Height);
            _ucPartyDesign.Show();

            _ucPartyDesign.ParentMethodCall += new CallBackEvent(ShowOrderGrid);
        }

        public void ShowOrderGrid()
        {
            if (_ucPartyDesign.DataSource.Rows.Count > 0)
            {
                pnlOrderStitch.Visible = true;
                btnPick.Enabled = true;

                _ucOrderStitch = new ucSelectionGrid(ucSelectionGrid.ControlType.OrderStitch);
                DataTable table = OrderBusiness.GetOrder(PartyDesignID: _ucPartyDesign.SelectedKeyID);
                int[] stitchColumn = new int[5];
                int count = 0;

                foreach (DataColumn col in table.Columns)
                {
                    if (col.ColumnName.ToLower().EndsWith("stitch"))
                    {
                        stitchColumn[count] = table.Columns.IndexOf(col.ColumnName);
                        table.Columns[stitchColumn[count]].ColumnName = col.ColumnName.Replace("Stitch", string.Empty);
                        count++;
                    }
                }
                int index = table.Columns.Count;
                for (count = index - 1; count < index && count >= 0; count--)
                {
                    if (!table.Columns[count].ColumnName.ToLower().StartsWith("pk") && Array.BinarySearch(stitchColumn, count) < 0)
                        table.Columns.RemoveAt(count);

                    index = table.Columns.Count;
                }

                _ucOrderStitch.DataSource = table;
                pnlOrderStitch.Controls.Clear();
                pnlOrderStitch.Controls.Add(_ucOrderStitch);
                _ucOrderStitch.Grid.ClearSelection();
                _ucOrderStitch.Size = new Size(pnlOrderStitch.Size.Width, pnlOrderStitch.Size.Height);
                _ucOrderStitch.Show();
            }
        }

        /// <summary>
        /// fill values, must be in order
        /// </summary>
        /// <param name="param">Front, Back, Gala, Daman, Dopatta</param>
        public void FillSelectedValues(params object[] param)
        {
            if (param == null)
            {
                MessageBox.Show("First, select Order Stitch from Order Stitch table.");
                return;
            }

            frontTextBox.Text = param[0].ToString();
            backTextBox.Text = param[1].ToString();
            galaTextBox.Text = param[2].ToString();
            damanTextBox.Text = param[3].ToString();
            dopattaTextBox.Text = param[4].ToString();
        }

        private void btnPick_Click(object sender, EventArgs e)
        {
            FillSelectedValues(_ucOrderStitch.Stitches);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double orderCost = 0;
            double prevInvoiceAmt = 0;
            double currentInvoiceAmt = 0;

            try
            {
                // check is invoice exceeding by Order Cost
                using (IDataReader reader = OrderBusiness.GetOrderInvoice(_ucOrderStitch.SelectedKeyID))
                {
                    while (reader.Read())
                    {
                        orderCost = Convert.ToDouble(reader["OrderCost"]);
                        prevInvoiceAmt = Convert.ToDouble(reader["PrevInvoiceAmt"]);
                    }
                }

                double front = Convert.ToInt32(frontTextBox.Text);
                double back = Convert.ToInt32(backTextBox.Text);
                double daman = Convert.ToInt32(damanTextBox.Text);
                double gala = Convert.ToInt32(galaTextBox.Text);
                double dopatta = Convert.ToInt32(dopattaTextBox.Text);

                // get Cost Per yard
                front = HelperFunction.GetCostPerYard((int)front, _ucPartyDesign.Rates);
                back = HelperFunction.GetCostPerYard((int)back, _ucPartyDesign.Rates);
                daman = HelperFunction.GetCostPerYard((int)daman, _ucPartyDesign.Rates);
                gala = HelperFunction.GetCostPerYard((int)gala, _ucPartyDesign.Rates);
                dopatta = HelperFunction.GetCostPerYard((int)dopatta, _ucPartyDesign.Rates);

                frontCPYTextBox.Text = front.ToString();
                backCPYTextBox.Text = back.ToString();
                damanCPYTextBox.Text = daman.ToString();
                galaCPYTextBox.Text = gala.ToString();
                dopattaCPYTextBox.Text = dopatta.ToString();


                // refresh to actual (if 0 stitch then 0 yard)
                if (front.Equals(0)) frontDeliveredYardsTextBox.Text = "0";
                if (back.Equals(0)) backDeliveredYardsTextBox.Text = "0";
                if (daman.Equals(0)) damanDeliveredYardsTextBox.Text = "0";
                if (gala.Equals(0)) galaDeliveredYardsTextBox.Text = "0";
                if (dopatta.Equals(0)) dopattaDeliveredYardsTextBox.Text = "0";

                double frontYard;
                double backYard;
                double damanYard;
                double galaYard;
                double dopattaYard;

                frontYard = Convert.ToDouble(frontDeliveredYardsTextBox.Text);
                backYard = Convert.ToDouble(backDeliveredYardsTextBox.Text);
                damanYard = Convert.ToDouble(damanDeliveredYardsTextBox.Text);
                galaYard = Convert.ToDouble(galaDeliveredYardsTextBox.Text);
                dopattaYard = Convert.ToDouble(dopattaDeliveredYardsTextBox.Text);


                // get delivery Amount
                frontDeliveredCostTextBox.Text = HelperFunction.GetUpto2Decimals(front * frontYard).ToString();
                backDeliveredCostTextBox.Text = HelperFunction.GetUpto2Decimals(back * backYard).ToString();
                damanDeliveredCostTextBox.Text = HelperFunction.GetUpto2Decimals(daman * damanYard).ToString();
                galaDeliveredCostTextBox.Text = HelperFunction.GetUpto2Decimals(gala * galaYard).ToString();
                dopattaDeliveredCostTextBox.Text = HelperFunction.GetUpto2Decimals(dopatta * dopattaYard).ToString();


                // get total delivery Amount
                double invoiceAmount = HelperFunction.GetUpto2Decimals(
                                                (front * frontYard) +
                                                (back * backYard) +
                                                (daman * damanYard) +
                                                (dopatta * dopattaYard) +
                                                (gala * galaYard));

                invoiceAmountTextBox.Text = invoiceAmount.ToString();


                // Check, Is values exceeding??
                currentInvoiceAmt = HelperFunction.GetUpto2Decimals(invoiceAmountTextBox.Text);

                prevInvoiceTotalTextbox.Text = prevInvoiceAmt.ToString();
                orderCostTextBox.Text = orderCost.ToString();

                _isAllowedToSave = true;

                if (orderCost > 0 && orderCost < (prevInvoiceAmt + currentInvoiceAmt))
                {
                    _isAllowedToSave = false;
                    MessageBox.Show("Invoice Amount is exceeding by Order Cost.");

                    return;
                }
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }
        }
    }
}
