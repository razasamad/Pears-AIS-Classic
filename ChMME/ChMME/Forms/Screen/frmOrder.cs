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

        frmSearch searchWindow;
        Order order = new Order();

        ucDesignDescription _ucDesignDesc;
        #endregion

        public frmOrder()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmOrder_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Place an Order", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        protected override void AddRecord()
        {
            orderBindingSource.SuspendBinding();
            helpHandler.ClearControls();

            _ucDesignDesc = new ucDesignDescription(true);
            _ucDesignDesc.LoadIntoParent(pnlDesignDesc);

            orderNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Order");

            AutoCompleteBindings();
        }

        protected override void SaveRecord()
        {
            try
            {
                order.PkOrderID = (searchWindow == null) ? -1 : searchWindow.SelectedKeyID;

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
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                _ucControlStrip.AllowToMaintainControlStatus();
            }
        }

        protected override void SearchRecord()
        {
            orderBindingSource.EndEdit();

            helpHandler.ClearControls();

            try
            {
                searchWindow = new frmSearch("Place an Order", OrderBusiness.GetOrder(orderNumberTextBox.Text, partyNameTextBox.Text), BusinessGenerics.enmDBTable.Order);
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    _ucControlStrip.SetToUpdateMode();
                    orderBindingSource.DataSource = searchWindow.DataSource;
                    orderBindingSource.ResumeBinding();
                    orderBindingSource.Position = searchWindow.SearchGrid.Grid.SelectedRows[0].Index;

                    _ucDesignDesc = new ucDesignDescription(true);
                    _ucDesignDesc.LoadIntoParent(pnlDesignDesc);

                    //ucDesignDescription designControl = (ucDesignDescription)pnlDesignDesc.Controls.Find("ucDesignDescription", false)[0];
                    _ucDesignDesc.Refresh((DataRowView)orderBindingSource.Current);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        #region Events
        private void frmOrder_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Order);
        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            HelperFunction.SetSearchControlColor(orderNumberTextBox, partyNameTextBox);
            helpHandler.ClearControls();
            AutoCompleteBindings();

            WindowState = FormWindowState.Maximized;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                helpHandler.TrimAllText();

                order.DesignList = _ucDesignDesc.DesignList.SetDesignList(_ucDesignDesc.DesignGrid);
                totalStitch = _ucDesignDesc.DesignList.SetDesignList(_ucDesignDesc.DesignGrid).GetTotalStitch(out designCount);

                SetOrder();

                costPerRoundTextBox.Text = cpr.ToString();
                costPerYardTextBox.Text = cpy.ToString();
                orderCostTextBox.Text = totalCost.ToString();
                totalRoundsTextBox.Text = totalRounds.ToString();
                stitchQuantityTextBox.Text = totalStitch.ToString();
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }
        }
        #endregion

        #region Method
        private void SetOrder()
        {
            double fabLen = double.Parse(fabricLengthTextBox.Text);

            cpy = Formulae.GetCostPerYard(double.Parse(costPerMStitchesTextBox.Text), totalStitch);
            cpr = Formulae.GetCostPerRound(cpy);
            //_ucDesignDesc.RoundCalculation
            totalRounds = Formulae.GetCompletedRounds(fabLen, designCount);

            // total cost = (cpy * fabric length * design count)
            totalCost = cpy * fabLen * designCount;

            cpr = HelperFunction.GetUpto2Decimals(cpr);
            cpy = HelperFunction.GetUpto2Decimals(cpy);
            totalCost = HelperFunction.GetUpto2Decimals(totalCost);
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
        #endregion
    }
}
