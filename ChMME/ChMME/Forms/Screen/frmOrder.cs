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

            _ucControlStrip = new ucTopControlsStrip("Place an Order", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
            helpHandler.RegisterControls(pnlBody);
        }

        protected override void AddRecord()
        {
            orderBindingSource.SuspendBinding();
            helpHandler.ClearControls();

            orderNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Order");

            AutoCompleteBindings();
        }

        protected override void SaveRecord()
        {
            try
            {
                helpHandler.TrimAllText();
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
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SearchRecord()
        {
            orderBindingSource.EndEdit();

            helpHandler.ClearControls();

            try
            {
                frmSearch searchWindow = new frmSearch("Place an Order", OrderBusiness.GetOrder(orderNumberTextBox.Text, partyNameTextBox.Text), OrderBusiness.DeleteOrder);
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    orderBindingSource.DataSource = searchWindow.DataSource;
                    orderBindingSource.Position = searchWindow.SearchGrid.Grid.SelectedRows[0].Index;
                    DataRowView selectedInvoice = orderBindingSource.Current as DataRowView;

                    ucDesignDescription designControl = (ucDesignDescription)pnlDesignDesc.Controls.Find("ucDesignDescription", false)[0];
                    designControl.Refresh((DataRowView)orderBindingSource.Current);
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
            helpHandler.ClearControls();
            AutoCompleteBindings();

            pnlDesignDesc.Controls.Add(new ucDesignDescription(true));
            pnlDesignDesc.Controls[0].Dock = DockStyle.Fill;
            pnlDesignDesc.Show();

            WindowState = FormWindowState.Maximized;
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            helpHandler.ClearControls();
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
