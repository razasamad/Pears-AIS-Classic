using System;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmProduction : Form
    {
        #region Member Variable
        private double spy = 0;
        private double totalYards = 0;
        private double exactTotalRounds = 0;
        private int completedRounds = 0;
        private int current = 0;
        private int Max_Colors_Allowed = 5;
        #endregion

        public frmProduction()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmProduction_FormClosing);
        }

        #region Events
        private void frmProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Production);
        }

        private void frmProduction_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
            colorShadeBindingSource.DataSource = AddEmptyColorShades();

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

                DataTable orderTable = OrderBusiness.GetOrder();
                row = orderTable.NewRow();
                row["PkOrderID"] = -1;
                row["OrderNumber"] = "[Select Order]";
                orderTable.Rows.InsertAt(row, 0);

                orderBindingSource.DataSource = orderTable;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            ClearFields(true);
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (productionBindingSource.Position > -1 && productionBindingSource.Current != null)
                {
                    productionBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)productionBindingSource.Current;

                    using (TransactionScope tran = new TransactionScope())
                    {
                        if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                            ProductionBusiness.DeleteProduction(int.Parse(row["PkProductionID"].ToString())))
                        {
                            tran.Complete();

                            productionBindingSource.RemoveCurrent();
                            MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                        }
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

                int fakeValue = -1;

                // insert
                production.PkProductionID = -1;

                production.FkOrderID = Convert.ToInt32(orderNumberComboBox.SelectedValue);
                production.FkHelperID = Convert.ToInt32(helperComboBox.SelectedValue);
                production.FkOperatorID = Convert.ToInt32(operatorComboBox.SelectedValue);

                production.ZariQty = Convert.ToDecimal(zariQtyTextBox.Text);
                production.SequenceQty = Convert.ToInt32(sequenceQtyTextBox.Text);
                production.TotalStitch = Convert.ToInt32(totalStitchTextBox.Text);
                production.HeadOff = Convert.ToInt32(headOffTextBox.Text);
                production.MachineNumber = machineNumberComboBox.Text;
                production.NumberOfSuits = Convert.ToInt32(numberOfSuitsTextBox.Text);
                production.ProductionDate = productionDateDateTimePicker.Value;
                production.ProductionNumber = productionNumberTextBox.Text;
                production.Shift = (nightRadioButton.Checked == true) ? true : false;

                production.ColorShades = new ColorShade();
                production.ColorShades = production.ColorShades.SetColorShades(grdColorShades);
                production.DesignDescription = HelperFunction.SetDesignDescription(out fakeValue, frontRadBtn, backRadBtn, galaRadBtn, damanRadBtn, dopattaRadBtn);


                // calculate current stitch from previous production
                CalculateStitches(ref production);

                // set total of this production
                SetResultantValues(true);

                production.StitchPerYard = Convert.ToInt32(spy);
                production.CompletedNumberOfRounds = Convert.ToInt32(completedRounds);
                production.TotalYardsPrint = Convert.ToDecimal(totalYards);


                using (TransactionScope tran = new TransactionScope())
                {
                    if (SaveCostCalculation(ProductionBusiness.SaveProduction(production)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }

                totalYardsPrintTextBox.Text = totalYards.ToString();
                completedNumberOfRoundsTextBox.Text = completedRounds.ToString();
                stitchPerYardTextBox.Text = spy.ToString();

                SetButtonsEnable(add: true, search: true);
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
            SetButtonsEnable(search: true, add: true, save: false, remove: true);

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
            spy =
            totalYards =
            exactTotalRounds =
            completedRounds =
            current = 0;

            productionBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, false);
            SetButtonsEnable(save: true, search: true);

            productionNumberTextBox.Text = BaseBusiness.GenerateCode("00", "Production");
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                productionBindingSource.Position = grdSearch.SelectedRows[0].Index;

                if (productionBindingSource.Position >= 0)
                {
                    DataRowView selectedProduction = productionBindingSource.Current as DataRowView;

                    SelectCombos(selectedProduction);
                    SetProductionGrid(selectedProduction);

                    // set design description boxes
                    HelperFunction.GetDesignDescription(selectedProduction.Row["DesignDescription"].ToString(),
                        frontRadBtn, backRadBtn, galaRadBtn, damanRadBtn, dopattaRadBtn);

                    // set shade box
                    colorShadeBindingSource.DataSource = ColorShade.GetColorShades(selectedProduction);

                    // set cost price
                    costCalculationBindingSource.DataSource = ProductionBusiness.GetCostCalculation(selectedProduction.Row["ProductionNumber"].ToString());
                }

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);

                SetButtonsEnable(search: true, add: true, save: false, remove: true);
            }
        }

        private void stitchQuantityTextBox_TextChanged(object sender, EventArgs e)
        {
            SetResultantValues();
        }

        private void billNumberComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            orderBindingSource.Position = (orderNumberComboBox.SelectedIndex - 1);
        }
        #endregion

        #region Method
        private DataTable AddEmptyColorShades()
        {
            DataTable list = new DataTable();
            list.Columns.AddRange(new DataColumn[] {
                                        new DataColumn() { ColumnName = "ShadeNameColumn" },
                                        new DataColumn() { ColumnName = "ShadeNameQtyColumn" }});

            for (int i = 0; i < Max_Colors_Allowed; i++)
            {
                list.Rows.Add(null, null);
            }

            return list;
        }

        private void CalculateStitches(ref Production currentProduction)
        {
            int designStitch = Convert.ToInt32(stitchQuantityTextBox.Text);
            string prevProdNum = extensionOfProduction.Text.Trim();
            int stc = 0;
            int prevCurrentStitch = 0;

            if (!string.IsNullOrEmpty(prevProdNum))
            {
                DataTable prevProduction = new DataTable();

                prevProduction = ProductionBusiness.GetProduction(productionNumber: prevProdNum);

                if (prevProduction.Rows.Count > 0)
                {
                    #region unused
                    /*
                    int prevDesignStitch = Convert.ToInt32(prevProduction.Rows[0]["StitchQuantity"]);
                    int prevTotalStitch = Convert.ToInt32(prevProduction.Rows[0]["TotalStitch"]);
                    int prevPreviousStitch = Convert.ToInt32(prevProduction.Rows[0]["PreviousStitch"]);
                    int prevCompletedRounds = Convert.ToInt32(prevProduction.Rows[0]["CompletedNumberOfRounds"]);
                    int prevProductionID = Convert.ToInt32(prevProduction.Rows[0]["PkProductionID"]);

                    // from Previous Production
                    int incompleteStitches = prevTotalStitch - (prevDesignStitch * prevCompletedRounds) + prevPreviousStitch;

                    // from Current Production
                    int completeStitches = prevDesignStitch - incompleteStitches;

                    if (currentProduction.TotalStitch >= completeStitches)
                        currentProduction.CurrentStitch = completeStitches;
                    else
                        currentProduction.CurrentStitch = 0;

                    currentProduction.PreviousStitch = incompleteStitches;
                    currentProduction.FkExtensionOfProductionID = prevProductionID;
                     */

                    #endregion

                    // values from last production
                    currentProduction.FkExtensionOfProductionID = Convert.ToInt32(prevProduction.Rows[0]["PkProductionID"]);
                    prevCurrentStitch = Convert.ToInt32(prevProduction.Rows[0]["CurrentStitch"]);
                }
                else
                    throw new Exception(string.Format("No Production Found with Production Number {0}", prevProdNum));
            }


            // stitches to complete current design of this production
            // current reading = stitches in a design - prev reading
            stc = designStitch - prevCurrentStitch;

            if (currentProduction.TotalStitch < stc)
            {
                current = currentProduction.TotalStitch;
            }
            else
            {
                /* 'current' of this production is:
                 * 
                 *  current = total - stc
                 *  current = current % design stitch
                 */

                current = currentProduction.TotalStitch - stc;
                current = current % designStitch;
            }

            currentProduction.CurrentStitch = current;
            currentProduction.PreviousStitch = prevCurrentStitch;
        }

        private void SelectCombos(DataRowView selectedProduction)
        {
            string helperId = selectedProduction.Row["FkHelperID"].ToString();
            string operatorId = selectedProduction.Row["FkOperatorID"].ToString();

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

            // Set Order combo
            orderBindingSource.Position = orderBindingSource.Find("PkOrderID", selectedProduction["FkOrderID"]);

            // Set machine combo
            machineNumberComboBox.SelectedIndex = machineNumberComboBox.Items.IndexOf(selectedProduction["MachineNumber"]);
        }

        private void SetProductionGrid(DataRowView selectedProduction)
        {
            // Set Shift
            if ((bool)selectedProduction.Row["Shift"])
                nightRadioButton.Checked = true;
            else
                dayRadioButton.Checked = true;
        }

        private bool SaveCostCalculation(int pkProductionId)
        {
            CostCalculation cost = new CostCalculation();
            cost.PkProductionID = pkProductionId;

            SetProductionConsumption(cost);

            return ProductionBusiness.SaveCostCalculation(cost);
        }

        private void SetProductionConsumption(CostCalculation costCal)
        {
            /*** limits ***/
            // (thread per cone = 300,000)
            const int tpc = 300000;
            // (sequence per disc = 30,000)
            const int spd = 30000;
            // (zari per cone = 300,000)
            const int zpc = 300000;


            /*** purchase price ***/
            double threadPrice = Convert.ToDouble(conePurchasePriceTextBox.Text);
            double zariPrice = Convert.ToDouble(zariPurchasePriceTextBox.Text);
            double seqPrice = Convert.ToDouble(sequncePurchasePriceTextBox.Text);


            /*** input figures ***/
            int machineHeads = machineNumberComboBox.Text.Contains("42") ? 42 : 21;
            double markedZariQty = Convert.ToDouble(zariQtyTextBox.Text);
            double markedSeqQty = Convert.ToInt32(sequenceQtyTextBox.Text);
            double ts = Convert.ToInt32(totalStitchTextBox.Text);
            double ds = Convert.ToInt32(stitchQuantityTextBox.Text);


            /*** calculated figures ***/
            // ( thread% = 100% - zari% )
            double markedThreadQty = 100 - markedZariQty;
            int workingHeads = machineHeads - Convert.ToInt32(headOffTextBox.Text);


            /*** marked count ***/
            markedZariQty = ts * (markedZariQty / 100) * workingHeads;
            markedThreadQty = ts * (markedThreadQty / 100) * workingHeads;
            markedSeqQty = ts * (markedSeqQty / ds) * workingHeads;


            /*** consumed quantity ***/
            double consumedThreadQty = (markedThreadQty / Convert.ToDouble(tpc));
            double consumedZariQty = (markedZariQty / Convert.ToDouble(zpc));
            double consumedSeqQty = (markedSeqQty / Convert.ToDouble(spd));


            /*** consumed cost ***/
            double consumedThreadCost = threadPrice * consumedThreadQty;
            double consumedZariCost = zariPrice * consumedZariQty;
            double consumedSeqCost = seqPrice * consumedSeqQty;



            /*** store in object values in object ***/
            costCal.ConsumedSequenceCost = HelperFunction.GetUpto2Decimals(consumedSeqCost);
            costCal.ConsumedSequenceDiscs = Convert.ToInt32(Math.Floor(consumedSeqQty));
            costCal.SequencePurchasePrice = HelperFunction.GetUpto2Decimals(seqPrice);

            costCal.ConsumedThreadCost = HelperFunction.GetUpto2Decimals(consumedThreadCost);
            costCal.ConsumedThreadCones = Convert.ToInt32(Math.Floor(consumedThreadQty));
            costCal.ThreadPurchasePrice = HelperFunction.GetUpto2Decimals(threadPrice);

            costCal.ConsumedZariCost = HelperFunction.GetUpto2Decimals(consumedZariCost);
            costCal.ConsumedZariCones = Convert.ToInt32(Math.Floor(consumedZariQty));
            costCal.ZariPurchasePrice = HelperFunction.GetUpto2Decimals(zariPrice);
        }

        private void AutoCompleteBindings()
        {
            extensionOfProduction.AutoCompleteSource = AutoCompleteSource.CustomSource;
            extensionOfProduction.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            extensionOfProduction.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.ProductionNumber));
        }

        /// <summary>
        /// Set All Totals, CurrentStitch is used here too
        /// </summary>
        /// <param name="setAll"></param>
        private void SetResultantValues(bool setAll = false)
        {
            int designSt = 0;

            // (stitch per yard = design stitich / 7.5)            
            int.TryParse(stitchQuantityTextBox.Text, out designSt);
            spy = designSt / 7.5;

            if (setAll)
            {
                int totalSt = 0;
                int stitchConcernwWithTodayProduction = 0;

                // (total yards print = total stitch / spy)
                int.TryParse(totalStitchTextBox.Text, out totalSt);
                totalYards = totalSt / spy;

                stitchConcernwWithTodayProduction = totalSt - current;

                // (number of rounds = total yards / 7.5)
                // (number of rounds = stitch of this production / design stitch)
                //exactTotalRounds = (stitchConcernwWithTodayProduction / spy) / 7.5;
                exactTotalRounds = (stitchConcernwWithTodayProduction / designSt);

                totalYards = HelperFunction.GetUpto2Decimals(totalYards);
                completedRounds = Convert.ToInt32(Math.Floor(exactTotalRounds));
            }

            spy = Math.Floor(spy);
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
            // search fields
            if (isClearAll)
            {
                operatorComboBox.SelectedIndex =
                helperComboBox.SelectedIndex =
                orderNumberComboBox.SelectedIndex = 0;
            }

            productionNumberTextBox.Text =
            extensionOfProduction.Text =
            conePurchasePriceTextBox.Text =
            zariPurchasePriceTextBox.Text =
            sequncePurchasePriceTextBox.Text =
            productionDateDateTimePicker.Text =
            headOffTextBox.Text =
            numberOfSuitsTextBox.Text =
            sequenceQtyTextBox.Text =
            zariQtyTextBox.Text =
            totalStitchTextBox.Text =
            partyNameTextBox.Text =
            designNumberTextBox.Text =
            designNameTextBox.Text =
            stitchQuantityTextBox.Text =
            stitchPerYardTextBox.Text =
            completedNumberOfRoundsTextBox.Text =
            totalYardsPrintTextBox.Text =
            string.Empty;

            machineNumberComboBox.SelectedIndex = 0;

            // shade box
            foreach (DataGridViewRow row in grdColorShades.Rows)
            {
                row.SetValues(null, null);
            }

            // unchecked
            dayRadioButton.Checked =
            nightRadioButton.Checked =
            frontRadBtn.Checked =
            backRadBtn.Checked =
            damanRadBtn.Checked =
            galaRadBtn.Checked =
            dopattaRadBtn.Checked =
            false;
        }
        #endregion
    }
}