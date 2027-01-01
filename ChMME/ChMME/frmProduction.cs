using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Transactions;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmProduction : Form
    {
        private int spy = 0;
        private double totalYards = 0;
        private double totalRounds = 0;
        private int Max_Colors_Allowed = 5;
        private int extProductionID = 0;

        private void AutoCompleteBindings()
        {
            extensionOfProduction.AutoCompleteSource = AutoCompleteSource.CustomSource;
            extensionOfProduction.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            extensionOfProduction.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.ProductionNumber));
        }

        public frmProduction()
        {
            InitializeComponent();
        }

        private void frmProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Production);
        }

        private void FillColorShades()
        {
            for (int i = 0; i < Max_Colors_Allowed; i++)
            {
                grdColorShades.Rows.Add();
            }
        }

        private void frmProduction_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
            FillColorShades();

            try
            {
                DataTable helperTable = EmployeeBusiness.GetEmployees(employeeType: 0);
                DataRow row = helperTable.NewRow();
                row["PkEmployeeID"] = -1;
                row["EmployeeName"] = "[No]";
                helperTable.Rows.InsertAt(row, 0);

                DataTable operatorTable = EmployeeBusiness.GetEmployees(employeeType: 1);
                row = operatorTable.NewRow();
                row["PkEmployeeID"] = -1;
                row["EmployeeName"] = "[Select Operator]";
                operatorTable.Rows.InsertAt(row, 0);

                helperBindingSource.DataSource = helperTable;
                operatorBindingSource.DataSource = operatorTable;

                DataTable billingTable = OrderBusiness.GetOrder();
                row = billingTable.NewRow();
                row["PkOrderID"] = -1;
                row["OrderNumber"] = "[Select Order]";
                billingTable.Rows.InsertAt(row, 0);

                orderBindingSource.DataSource = billingTable;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            ClearFields(true);
            productionDateDateTimePicker.Focus();
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (productionBindingSource.Position > -1 && productionBindingSource.Current != null)
                {
                    productionBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)productionBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                        ProductionBusiness.DeleteProduction(int.Parse(row["PkProductionId"].ToString())))
                    {
                        productionBindingSource.RemoveCurrent();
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
                BO.Production production = new BO.Production();

                // update
                if (productionBindingSource.Position > -1 && productionBindingSource.Current != null)
                {
                    productionBindingSource.EndEdit();
                    productionBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)productionBindingSource.Current;
                    SetPredefinedValues(true);
                    /*
                    @				int,
                  @				int,
                  @					int,
                  @					int,
                  @			datetime,
                  @						bit,
                  @rvcProductionNumber			varchar(50),
                  @riFkExtensionOfProductionID	int,
                  @rvcDesignDescription			varchar(50),
                  @				int,
                  @	int,
                  @rdTotalYardsPrint			decimal(6,2),
                  @riHeadOff					int,
                  @rvcMachineNumber				varchar(50),
                  @riNumberOfSuits				int,
                  @riSequenceQty				int,
                  @rdZariQty					decimal(6,2),
                  @riTotalStitch				int,
                  @riPreviousStitch				int,
                    */
                    //production.FkOperatorID = Convert.ToInt32(billNumberComboBox.SelectedValue);
                    //production.ProductionNumber = row["ProductionNumber"].ToString();
                    //production.FkHelperID = Convert.ToDouble(row["CostPerCone"]);
                    //production.PkProductionID = Convert.ToInt32(row["PkProductionId"]);                    
                    //production.CurrentStitch = Convert.ToInt64(row["CurrentStitch"]);
                    //production.ProductionDate = Convert.ToDateTime(row["ProductionDate"]);
                    //production.FkOrderID = Convert.ToInt32(row["FkHelperId"]);
                    //production.Shift = Convert.ToInt32(row["FkOperatorId"]);
                    //production.HeadOff = row["HeadOff"].ToString();
                    //production.CompletedNumberOfRounds = Convert.ToDouble(row["NumberOfRounds"]);                    
                    //production.Shift = (nightRadioButton.Checked == true) ? true : false;
                    //production.StitchPerYard = Convert.ToInt64(spy);
                    //production.NumberOfSuits = Convert.ToInt32(row["NumberOfSuits"]);
                    //production.TotalYard = Convert.ToDouble(row["TotalYard"].ToString());
                    //production.Zari = row["Zari"].ToString();
                    //production.MachineNumber = machineNumberComboBox.SelectedItem.ToString();

                    //production.SequenceQty = row["Sequence"].ToString();

                    //production.ColorShades = row["ColorCode"].ToString();

                    //production.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (SaveCostCalculation(ProductionBusiness.SaveProduction(production)))
                            MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                        tran.Complete();
                    }
                }
                // insert
                else
                {
                    SetPredefinedValues(true);

                    production.PkProductionID = -1;

                    production.FkOrderID = Convert.ToInt32(orderNumberComboBox.SelectedValue);
                    production.FkHelperID = Convert.ToInt32(helperComboBox.SelectedValue);
                    production.FkOperatorID = Convert.ToInt32(operatorComboBox.SelectedValue);
                    production.FkExtensionOfProductionID = extProductionID;

                    production.CompletedNumberOfRounds = Convert.ToInt32(Math.Truncate(Convert.ToDouble(completedNumberOfRoundsTextBox.Text)));
                    production.TotalYardsPrint = Convert.ToDecimal(totalYardsPrintTextBox.Text);
                    production.TotalStitch = Convert.ToInt32(totalStitchTextBox.Text);

                    production.ZariQty = Convert.ToDecimal(zariQtyTextBox.Text);
                    production.SequenceQty = Convert.ToInt32(sequenceQtyTextBox.Text);
                    production.HeadOff = Convert.ToInt32(headOffTextBox.Text);
                    production.MachineNumber = machineNumberComboBox.Text;
                    production.NumberOfSuits = Convert.ToInt32(numberOfSuitsTextBox.Text);
                    production.ProductionDate = productionDateDateTimePicker.Value;
                    production.ProductionNumber = productionNumberTextBox.Text;
                    production.Shift = (nightRadioButton.Checked == true) ? true : false;

                    production.ColorShades = new ColorShade();
                    production.ColorShades = production.ColorShades.SetColorShades(grdColorShades);
                    production.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                    production.StitchPerYard = Convert.ToInt32(spy);

                    /*
                    production.FkOrderID = Convert.ToInt32(row["FkOrderID"]);

                    production.ProductionNumber = productionNumberTextBox.Text;
                    production.CostPerCone = Convert.ToDouble(costPerConeTextBox.Text);
                    //production.ColorCode = colorCodeTextBox.Text;
                    production.CurrentStitch = Convert.ToInt64(currentStitchTextBox.Text);
                    production.ProductionDate = productionDateDateTimePicker.Value;
                    production.FkHelperId = Convert.ToInt32(helperComboBox.SelectedValue);
                    production.FkOperatorId = Convert.ToInt32(operatorComboBox.SelectedValue);
                    production.HeadOff = headOffTextBox.Text;
                    production.NumberOfRounds = Convert.ToDouble(numberOfRoundsTextBox.Text);
                    production.Sequence = sequenceTextBox.Text;
                    production.StitchPerYard = Convert.ToInt64(spy);
                    production.NumberOfSuits = Convert.ToInt32(numberOfSuitsTextBox.Text);
                    production.TotalYard = Convert.ToDouble(totalYardTextBox.Text);
                    production.Zari = zariTextBox.Text;
                    production.Shift = (nightRadioButton.Checked == true) ? true : false;
                    production.MachineNumber = machineNumberComboBox.SelectedItem.ToString();

                    production.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);
                    */
                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (SaveCostCalculation(ProductionBusiness.SaveProduction(production)))
                            MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                        tran.Complete();
                    }

                    tsbtnAdd_Click(sender, e);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            productionBindingSource.EndEdit();
            productionBindingSource.ResumeBinding();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);

            try
            {
                int billNumber =
                    (orderNumberComboBox.SelectedValue != null && Convert.ToInt32(orderNumberComboBox.SelectedValue) > 0) ? Convert.ToInt32(orderNumberComboBox.SelectedValue) : -1;

                int operatorName =
                        (operatorComboBox.SelectedValue != null && Convert.ToInt32(operatorComboBox.SelectedValue) > 0) ? Convert.ToInt32(operatorComboBox.SelectedValue) : -1;

                int helperName =
                    (helperComboBox.SelectedValue != null && Convert.ToInt32(helperComboBox.SelectedValue) > 0) ? Convert.ToInt32(helperComboBox.SelectedValue) : -1;


                DataTable table = ProductionBusiness.GetProduction(operatorName, helperName, billNumber);

                if (table.Rows.Count > 0)
                {
                    productionBindingSource.Filter = SetFilter();

                    try
                    { productionBindingSource.DataSource = null; }
                    catch
                    { }

                    productionBindingSource.DataSource = table;

                    grdSearch.DataSource = productionBindingSource;
                    grdSearch.Columns[0].Visible = false;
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

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            productionBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, true);
            SetButtonsEnable(save: true, search: true);

            productionNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Production");
        }

        #region Method
        private void SetPredefinedValues(bool setAll = false)
        {
            if (extensionOfProduction.Text.Length > 2)
                extProductionID = Convert.ToInt32(extensionOfProduction.Text.Substring(2));
            else
                extProductionID = -1;

            // (stitch per yard = design stitich / 7.5)
            long tmp = 0;
            long.TryParse(stitchQuantityTextBox.Text, out tmp);
            spy = Convert.ToInt32(tmp / 7.5);

            if (setAll)
            {
                // (total yards print = total stitch / spy)
                tmp = 0;
                long.TryParse(totalStitchTextBox.Text, out tmp);
                totalYards = tmp / spy;

                // (number of rounds = total yards / 7.5)
                totalRounds = totalYards / 7.5;

                totalYards = HelperFunction.GetUpto2Decimals(totalYards);
                totalRounds = HelperFunction.GetUpto2Decimals(totalRounds);

                totalYardsPrintTextBox.Text = totalYards.ToString();
                completedNumberOfRoundsTextBox.Text = totalRounds.ToString();
            }

            stitchPerYardTextBox.Text = spy.ToString();
        }

        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (operatorComboBox.SelectedIndex > 0)
            {
                filter.Append(string.Format("FkOperatorId = '{0}'", operatorComboBox.SelectedValue.ToString()));
                isConcatenate = true;
            }
            if (helperComboBox.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("FkHelperId = '{0}'", helperComboBox.SelectedValue.ToString()));
            }
            if (orderNumberComboBox.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("FkOrderID = '{0}'", orderNumberComboBox.SelectedValue.ToString()));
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
            {/*
                designNameTextBox.Text =
                fabricNameTextBox.Text = string.Empty;*/
                operatorComboBox.SelectedIndex =
                helperComboBox.SelectedIndex = 0;

                if (orderNumberComboBox.Items.Count > 0)
                    orderNumberComboBox.SelectedIndex = 0;
            }

            headOffTextBox.Text =
            stitchPerYardTextBox.Text =
            numberOfSuitsTextBox.Text = string.Empty;
        }
        #endregion

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                productionBindingSource.ResetBindings(false);
                //
                productionBindingSource.Position = grdSearch.SelectedRows[0].Index;

                SelectCombos();
                SetProductionGrid();

                // set design description boxes
                HelperFunction.GetDesignDescription((productionBindingSource.Current as DataRowView).Row["DesignDescription"].ToString(),
                    frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }

        private void SelectCombos()
        {
            if (productionBindingSource.Position >= 0)
            {
                string helperId = (productionBindingSource.Current as DataRowView).Row["FkHelperId"].ToString();
                string operatorId = (productionBindingSource.Current as DataRowView).Row["FkOperatorId"].ToString();

                // Set Operator
                if ((!string.IsNullOrEmpty(operatorId) && Convert.ToInt32(operatorId) > 0))
                {
                    operatorBindingSource.Position = operatorBindingSource.Find("PkEmployeeID", operatorId);
                }

                // Set Helper
                if ((!string.IsNullOrEmpty(helperId) && Convert.ToInt32(helperId) > 0))
                {
                    helperBindingSource.Position = helperBindingSource.Find("PkEmployeeID", helperId);
                }
                else if (string.IsNullOrEmpty(helperId))
                {
                    helperComboBox.SelectedIndex = 0;
                }
            }

            // Set machine combo
            machineNumberComboBox.SelectedIndex =
                machineNumberComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["MachineNumber"]);
        }

        private void SetProductionGrid()
        {
            // Set Shift
            if ((bool)grdSearch.SelectedRows[0].Cells["Shift"].Value)
                nightRadioButton.Checked = true;
            else
                dayRadioButton.Checked = true;
        }

        private void stitchQuantityTextBox_TextChanged(object sender, EventArgs e)
        {
            SetPredefinedValues();
        }

        private void billNumberComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            orderBindingSource.Position = (orderNumberComboBox.SelectedIndex - 1);
        }

        private bool SaveCostCalculation(int pkProductionId)
        {
            BO.CostCalculation cost = new BO.CostCalculation();

            double conePrice = Convert.ToDouble(conePurchasePriceTextBox.Text);
            double zariPrice = Convert.ToDouble(zariPurchasePriceTextBox.Text);
            double seqPrice = Convert.ToDouble(sequncePurchasePriceTextBox.Text);

            // (stitches per cone)
            const int spc = 300000;
            // (sequence per disc)
            const int spd = 300000;
            // (zari per cone)
            const int zpc = 300000;

            int machineHeads = 21;

            if (machineNumberComboBox.SelectedText.Contains("42"))
                machineHeads = 42;

            int ds = Convert.ToInt32(stitchQuantityTextBox.Text);
            int ts = Convert.ToInt32(totalStitchTextBox.Text);
            int workingHeads = machineHeads - Convert.ToInt32(headOffTextBox.Text);
            double markedZariQty = Convert.ToDouble(zariQtyTextBox.Text);
            int markedSeqQty = Convert.ToInt32(sequenceQtyTextBox.Text);

            // ( thread% = 100% - zari% )
            double threadQty = 100 - markedZariQty;

            double consumedConeQty = ts / spc;
            consumedConeQty = consumedConeQty * workingHeads;

            double consumedConeCost = ts * (threadQty / 100);
            consumedConeCost = consumedConeCost / spc * conePrice;
            consumedConeCost = consumedConeCost * workingHeads;

            double consumedZariCost = ts * (markedZariQty / 100);
            consumedZariCost = consumedZariCost / zpc * zariPrice;
            consumedZariCost = consumedZariCost * workingHeads;

            double consumedSeqCost = seqPrice / spd;
            consumedSeqCost = consumedSeqCost * markedSeqQty;
            consumedSeqCost = consumedSeqCost * workingHeads;


            cost.PkProductionID = pkProductionId;

            cost.ConePurchasePrice = conePrice;
            cost.SequncePurchasePrice = seqPrice;
            cost.ZariPurchasePrice = zariPrice;

            cost.TotalConsumedCone = consumedConeQty;
            cost.ConeConsumptionCost = consumedConeCost;
            cost.SequenceConsumptionCost = consumedSeqCost;
            cost.ZariConsumptionCost = consumedZariCost;

            return ProductionBusiness.SaveCostCalculation(cost);
        }
    }
}