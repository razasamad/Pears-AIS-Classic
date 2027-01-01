using System;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;
using ChMME.UserControls.ControlBO;

namespace ChMME
{
    public partial class frmOrder : Form
    {
        #region Variables
        double cpr;
        double cpy;
        double totalCost;
        int totalRounds;
        int totalStitch;
        int designCount;
        #endregion

        public frmOrder()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmOrder_FormClosing);
        }

        #region Events
        private void frmOrder_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Order);
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            orderBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, false);
            SetButtonsEnable(save: true, search: true);
            orderNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Order");

            AutoCompleteBindings();
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (orderBindingSource.Position > -1 && orderBindingSource.Current != null)
                {
                    orderBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)orderBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                        OrderBusiness.DeleteOrder(int.Parse(row["PkOrderId"].ToString())))
                    {
                        orderBindingSource.RemoveCurrent();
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

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                TrimAllTextboxes();
                Order order = new Order();
                ucDesignDescription designControl = (ucDesignDescription)pnlDesignDesc.Controls.Find("ucDesignDescription", false)[0];

                order.DesignList = designControl.DesignListObj.SetDesignList(designControl.GridDesignList);

                totalStitch = order.DesignList.GetTotalStitch(out designCount);

                SetOrder();

                // save value for DB
                order.CostPerMStitches = HelperFunction.GetUpto2Decimals(Convert.ToDouble(costPerMStitchesTextBox.Text));
                order.FabricColorQty = Convert.ToInt32(fabricColorQtyTextBox.Text);
                order.FabricLength = Convert.ToDecimal(fabricLengthTextBox.Text);
                order.OrderDate = Convert.ToDateTime(orderDateDateTimePicker.Value);
                order.OrderNumber = Convert.ToString(orderNumberTextBox.Text);

                order.FabricName = Convert.ToString(fabricNameTextBox.Text);
                order.DesignNumber = Convert.ToString(designNumberTextBox.Text);
                order.PartyName = Convert.ToString(partyNameTextBox.Text);
                order.DesignName = Convert.ToString(designNameTextBox.Text);

                order.TotalRounds = totalRounds;
                order.OrderCost = totalCost;
                order.CostPerRound = cpr;
                order.CostPerYard = cpy;


                using (TransactionScope tran = new TransactionScope())
                {
                    if (OrderBusiness.SaveOrder(order))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }

                costPerRoundTextBox.Text = cpr.ToString();
                costPerYardTextBox.Text = cpy.ToString();
                orderCostTextBox.Text = totalCost.ToString();
                totalRoundsTextBox.Text = totalRounds.ToString();
                stitchQuantityTextBox.Text = totalStitch.ToString();

                SetButtonsEnable(add: true, search: true);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            orderBindingSource.EndEdit();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);
            DataTable table = OrderBusiness.GetOrder(orderNumberTextBox.Text, partyNameTextBox.Text);

            if (table.Rows.Count > 0)
            {
                orderBindingSource.Filter = SetFilter();

                try
                {
                    orderBindingSource.DataSource = null;
                }
                catch
                { }

                orderBindingSource.DataSource = table;
                SetFieldsEnable(grid: true);
            }
            else
            {
                SetFieldsEnable();
            }
        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            ClearFields(true);
            AutoCompleteBindings();

            pnlDesignDesc.Controls.Add(new ucDesignDescription(true));
            pnlDesignDesc.Controls[0].Dock = DockStyle.Fill;
            pnlDesignDesc.Show();

            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                orderBindingSource.Position = grdSearch.SelectedRows[0].Index;

                ucDesignDescription designControl = (ucDesignDescription)pnlDesignDesc.Controls.Find("ucDesignDescription", false)[0];
                designControl.Refresh((DataRowView)orderBindingSource.Current);

                SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, true);
                SetButtonsEnable(true, true, false, true);
            }
        }
        #endregion

        #region Method
        private void SetOrder()
        {
            // cost per yard
            double rate = double.Parse(costPerMStitchesTextBox.Text);
            cpy = Convert.ToDouble((totalStitch / 1000) * rate) * 2.77;

            // cost per round (1 round = 7.5 yards)                
            cpr = cpy * 7.5;

            // total rounds (fabric length / 7.5 yards * fabric len * design count)
            double fabLen = 0;
            double.TryParse(fabricLengthTextBox.Text, out fabLen);
            totalRounds = Convert.ToInt32(Math.Floor(fabLen / 7.5) * designCount);

            // total cost (cpy * fabric length * design count)
            totalCost = cpy * fabLen * designCount;

            cpr = HelperFunction.GetUpto2Decimals(cpr);
            cpy = HelperFunction.GetUpto2Decimals(cpy);
            totalCost = HelperFunction.GetUpto2Decimals(totalCost);
        }

        private void TrimAllTextboxes()
        {
            costPerMStitchesTextBox.Text = costPerMStitchesTextBox.Text.Trim();
            fabricColorQtyTextBox.Text = fabricColorQtyTextBox.Text.Trim();
            fabricLengthTextBox.Text = fabricLengthTextBox.Text.Trim();
            orderCostTextBox.Text = orderCostTextBox.Text.Trim();
            orderNumberTextBox.Text = orderNumberTextBox.Text.Trim();
            stitchQuantityTextBox.Text = stitchQuantityTextBox.Text.Trim();

            fabricNameTextBox.Text = fabricNameTextBox.Text.Trim();
            designNumberTextBox.Text = designNumberTextBox.Text.Trim();
            partyNameTextBox.Text = partyNameTextBox.Text.Trim();
            designNameTextBox.Text = designNameTextBox.Text.Trim();
        }

        private void AutoCompleteBindings()
        {
            partyNameTextBox.AutoCompleteSource =
            fabricNameTextBox.AutoCompleteSource =
            designNameTextBox.AutoCompleteSource =
            designNumberTextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;

            partyNameTextBox.AutoCompleteMode =
            fabricNameTextBox.AutoCompleteMode =
            designNameTextBox.AutoCompleteMode =
            designNumberTextBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            designNumberTextBox.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.DesignNumber));

            fabricNameTextBox.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.FabricName));

            partyNameTextBox.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.PartyName));

            designNameTextBox.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.DesignName));
        }

        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (orderNumberTextBox.Text != string.Empty)
            {
                filter.Append(string.Format("OrderNumber = '{0}'", orderNumberTextBox.Text.Trim()));
                isConcatenate = true;
            }
            if (partyNameTextBox.Text != string.Empty)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("PartyName like '%{0}%'", partyNameTextBox.Text.Trim()));
            }

            return (filter.ToString() != string.Empty) ? filter.ToString() : null;
        }

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void SetFieldsEnable(bool code = true, bool invoiceTo = true, bool billingDate = false,
            bool costPerXYZ = false, bool designColor = false, bool designDescription = false, bool designName = false,
            bool fabricLength = false, bool stitchQuantity = false, bool xYZ = false, bool grid = false)
        {/*
            billCodeTextBox.Enabled = code;
            invoiceToTextBox.Enabled = invoiceTo;

            billingDateDateTimePicker.Enabled = billingDate;
            costPerXYZstitchesTextBox.Enabled = costPerXYZ;
            designColorTextBox.Enabled = designColor;
            designDescriptionTextBox.Enabled = designDescription;
            designNameTextBox.Enabled = designName;
            fabricLengthTextBox.Enabled = fabricLength;
            stitchQuantityTextBox.Enabled = stitchQuantity;
            xYZTextBox.Enabled = xYZ;
            */
            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {
            // search fields
            if (isClearAll)
            {
                orderNumberTextBox.Text =
                partyNameTextBox.Text = string.Empty;
            }

            orderDateDateTimePicker.Text =
            fabricNameTextBox.Text =
            fabricLengthTextBox.Text =
            fabricColorQtyTextBox.Text =
            stitchQuantityTextBox.Text =
            costPerMStitchesTextBox.Text =
            designNameTextBox.Text =
            designNumberTextBox.Text =
            costPerRoundTextBox.Text =
            costPerYardTextBox.Text =
            totalRoundsTextBox.Text =
            orderCostTextBox.Text =
            string.Empty;
            /*
            // unchecked
            frontCheckBox.Checked =
            backCheckBox.Checked =
            damanCheckBox.Checked =
            galaCheckBox.Checked =
            dopattaCheckBox.Checked =
            false;*/
        }
        #endregion
    }
}
