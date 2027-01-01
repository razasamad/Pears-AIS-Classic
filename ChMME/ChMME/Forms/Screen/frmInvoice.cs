using System;
using System.Data;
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
        frmSearch searchWindow;

        bool _isAllowedToSave = false;

        public frmInvoice()
        {
            InitializeComponent();

            FormClosing += new FormClosingEventHandler(frmInvoice_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Generate Invoice", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        protected override void AddRecord()
        {
            invoiceBindingSource.SuspendBinding();
            helpHandler.ClearControls();

            btnPick.Enabled = false;
            pnlOrderStitch.Visible = false;

            invoiceNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Invoice");
        }

        protected override void SaveRecord()
        {
            if (_isAllowedToSave)
            {
                try
                {
                    int invoiceID = (searchWindow == null) ? -1 : searchWindow.SelectedKeyID;

                    string xmlInvoice = Invoice.GetXmlInvoice(
                        invoiceNumberTextBox.Text, invoiceDateDateTimePicker.Value, invoiceAmountTextBox.Text, _ucPartyDesign.SelectedKeyID,
                        backDeliveredYardsTextBox.Text, backDeliveredCostTextBox.Text, damanDeliveredCostTextBox.Text, damanDeliveredYardsTextBox.Text,
                        dopattaDeliveredCostTextBox.Text, dopattaDeliveredYardsTextBox.Text, frontDeliveredCostTextBox.Text, frontDeliveredYardsTextBox.Text,
                        galaDeliveredCostTextBox.Text, galaDeliveredYardsTextBox.Text, _ucOrderStitch.SelectedKeyID, invoiceID
                        );


                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (InvoiceBusiness.SaveInvoice(xmlInvoice))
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
            else
            {
                MessageBox.Show("Not allowed to save this record");
            }
        }

        protected override void SearchRecord()
        {
            invoiceBindingSource.EndEdit();
            invoiceBindingSource.ResumeBinding();

            helpHandler.ClearControls();

            try
            {
                searchWindow = new frmSearch(
                                                "Generate Invoice",
                                                InvoiceBusiness.GetInvoice(null, null, invoiceNumberTextBox.Text),
                                                BusinessGenerics.enmDBTable.Invoice
                                                );
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    _ucControlStrip.SetToUpdateMode();

                    invoiceBindingSource.DataSource = searchWindow.DataSource;
                    invoiceBindingSource.Position = searchWindow.SearchGrid.Grid.SelectedRows[0].Index;

                    int KeyID = 0;

                    KeyID = Convert.ToInt32(searchWindow.DataSource.Rows[0]["FkPartyDesignID"]);

                    _ucPartyDesign = new ucSelectionGrid(ucSelectionGrid.ControlType.PartyDesign, Conventions.Titles[Conventions.enmTitles.PartyDesigns]);
                    _ucPartyDesign.DataSource = BusinessControls.GetPartyDesign(string.Empty, KeyID);
                    _ucPartyDesign.LoadIntoParent(pnlInvoiceItem);
                    _ucPartyDesign.SelectedKeyID = KeyID;

                    KeyID = Convert.ToInt32(searchWindow.DataSource.Rows[0]["FkOrderID"]);

                    ShowOrderGrid();
                    _ucOrderStitch.Grid.DataSource = ProductionBusiness.GetProductionOrderSearch(orderID: KeyID);
                    _ucOrderStitch.SelectedKeyID = KeyID;

                    // fill design stitch
                    FillSelectedValues(_ucOrderStitch.RefreshOrderStitches());
                    _ucOrderStitch.Grid.ClearSelection();
                    _ucPartyDesign.Grid.ClearSelection();

                    _ucPartyDesign.RefreshDesignRates();


                    double prevInvoiceAmt = 0;
                    double orderCost = GetOrderCost(out prevInvoiceAmt);
                    double currentInvoiceAmt = CalculateInvoiceAmount();

                    invoiceAmountTextBox.Text = HelperFunction.GetUpto2Decimals(currentInvoiceAmt).ToString();
                    prevInvoiceTotalTextbox.Text = prevInvoiceAmt.ToString();
                    orderCostTextBox.Text = orderCost.ToString();
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        #region Events
        private void btnGet_Click(object sender, EventArgs e)
        {
            pnlOrderStitch.Visible = false;
            btnPick.Enabled = false;

            _ucPartyDesign = new ucSelectionGrid(ucSelectionGrid.ControlType.PartyDesign, Conventions.Titles[Conventions.enmTitles.PartyDesigns]);
            _ucPartyDesign.DataSource = BusinessControls.GetPartyDesign(partyNameTextbox.Text.Trim());
            _ucPartyDesign.ParentMethodCall += new CallBackEvent(ShowOrderGrid);
            _ucPartyDesign.LoadIntoParent(pnlInvoiceItem);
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

            orderCost = GetOrderCost(out prevInvoiceAmt);
            currentInvoiceAmt = CalculateInvoiceAmount();

            invoiceAmountTextBox.Text = HelperFunction.GetUpto2Decimals(currentInvoiceAmt).ToString();
            prevInvoiceTotalTextbox.Text = prevInvoiceAmt.ToString();
            orderCostTextBox.Text = orderCost.ToString();

            _isAllowedToSave = true;

            // Check, Is values exceeding??
            if (orderCost > 0 && orderCost < (prevInvoiceAmt + currentInvoiceAmt))
            {
                _isAllowedToSave = false;
                MessageBox.Show("Invoice Amount is exceeding by Order Cost.");

                return;
            }
        }

        private void frmInvoice_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.InvoiceBill);
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            helpHandler.ClearControls();
            HelperFunction.SetSearchControlColor(invoiceNumberTextBox);

            btnPick.Enabled = false;
            pnlOrderStitch.Visible = false;

            WindowState = FormWindowState.Maximized;
        }
        #endregion

        #region Methods
        private double CalculateInvoiceAmount()
        {
            double invoiceAmount = 0;

            try
            {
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
                invoiceAmount = HelperFunction.GetUpto2Decimals(
                                                (front * frontYard) +
                                                (back * backYard) +
                                                (daman * damanYard) +
                                                (dopatta * dopattaYard) +
                                                (gala * galaYard));
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }

            return invoiceAmount;
        }

        private double GetOrderCost(out double prevInvoiceAmt)
        {
            double orderCost = 0;
            prevInvoiceAmt = 0;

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
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }

            return orderCost;
        }

        public void ShowOrderGrid()
        {
            pnlOrderStitch.Visible = true;
            btnPick.Enabled = true;

            _ucOrderStitch = new ucSelectionGrid(ucSelectionGrid.ControlType.OrderStitch, Conventions.Titles[Conventions.enmTitles.OrderStitches]);
            _ucOrderStitch.DataSource = HelperFunction.ShowOrderGrid(_ucPartyDesign, _ucOrderStitch);
            _ucOrderStitch.LoadIntoParent(pnlOrderStitch);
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
        #endregion
    }
}
