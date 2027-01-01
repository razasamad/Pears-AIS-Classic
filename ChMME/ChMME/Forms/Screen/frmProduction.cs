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
    public partial class frmProduction : Form
    {
        #region Member Variable
        private double _SPY = 0;
        private double _TotalYards = 0;
        private double _ExactTotalRounds = 0;
        private int _CompletedRounds = 0;
        private int _Current = 0;
        private int Max_Colors_Allowed = 5;
        private int _TotalDesignStitch = 0;

        private ucSelectionGrid _ucPartyNames;
        private ucSelectionGrid _ucPurchaseCost;
        private ucSelectionGrid _ucPartyDesigns;
        private ucSelectionGrid _ucOrderStitch;
        private ucDesignDescription _ucDesignDesc;

        private int _CurPro_CurSt = 0;
        private int _CurPro_TotSt = 0;
        private int _CurPro_PrevSt = 0;
        private int _CurPro_ExtProID = 0;

        private int _FkOrderID = 0;
        private int _FkPartyDesignID = 0;

        private string Col_TheardPrice = "ThreadPrice";
        private string Col_ZariPrice = "ZariPrice";
        private string Col_SequencePrice = "SequencePrice";

        private string Col_TotalDesignStitch = "TotalStitch";

        private Dictionary<int, int> _OrderStitchList = new Dictionary<int, int>();
        #endregion

        public frmProduction()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmProduction_FormClosing);

            ucTopControlsStrip _ucControlStrip = new ucTopControlsStrip("Record Production", AddRecord, SaveRecord, SearchRecord, pnlTopControls);

            helpHandler = new HelperFunction();
            helpHandler.RegisterControls(this.pnlBody);
        }

        #region Events
        private void frmProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Production);
        }

        private void frmProduction_Load(object sender, EventArgs e)
        {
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

        protected override void AddRecord()
        {
            _SPY =
            _TotalYards =
            _ExactTotalRounds =
            _CompletedRounds =
            _Current = 0;

            helpHandler.ClearControls();

            productionBindingSource.SuspendBinding();

            productionNumberTextBox.Text = BaseBusiness.GenerateCode("00", Conventions.DBTables[Conventions.enmDBTables.Production]);

            FillCostGrid();
            GetPartyName();
            FillOperatorStitchGrid();
        }

        protected override void SaveRecord()
        {
            try
            {
                Production p = new Production();
                CostCalculation cost = new CostCalculation();

                p.ColorShades = new ColorShade();
                p.ColorShades = p.ColorShades.SetColorShades(grdColorShades);

                cost = Formulae.GetCostCalculation(
                                    _ucPurchaseCost.Grid.SelectedRows[0].Cells[Col_TheardPrice].Value
                                    , _ucPurchaseCost.Grid.SelectedRows[0].Cells[Col_ZariPrice].Value
                                    , _ucPurchaseCost.Grid.SelectedRows[0].Cells[Col_SequencePrice].Value
                                    , machineNumberComboBox.SelectedItem
                                    , zariQtyTextBox.Text
                                    , sequenceQtyTextBox.Text
                                    , totalStitchTextBox.Text
                                    , _ucOrderStitch.Grid.SelectedRows[0].Cells[Col_TotalDesignStitch].Value
                                    , headOffTextBox.Text
                                    );

                using (TransactionScope tran = new TransactionScope())
                {
                    // get Production record in XML Format
                    string xmlProduction =
                        Production.GetProductionXml(
                            -1, operatorComboBox.SelectedValue, helperComboBox.SelectedValue, _FkOrderID, _FkPartyDesignID,
                            _CurPro_ExtProID, productionDateDateTimePicker.Value, productionNumberTextBox.Text, dayRadioButton.Checked,
                            stitchPerYardTextBox.Text, _Current, _CurPro_PrevSt, machineNumberComboBox.Text, headOffTextBox.Text,
                            _CompletedRounds, _TotalYards, sequenceQtyTextBox.Text, zariQtyTextBox.Text,

                            _ucDesignDesc.GridDesignList[1, 0].Value,
                            _ucDesignDesc.GridDesignList[1, 1].Value,
                            _ucDesignDesc.GridDesignList[1, 2].Value,
                            _ucDesignDesc.GridDesignList[1, 3].Value,
                            _ucDesignDesc.GridDesignList[1, 4].Value,

                            _ucDesignDesc.GridDesignList[2, 0].Value,
                            _ucDesignDesc.GridDesignList[2, 1].Value,
                            _ucDesignDesc.GridDesignList[2, 2].Value,
                            _ucDesignDesc.GridDesignList[2, 3].Value,
                            _ucDesignDesc.GridDesignList[2, 4].Value,

                            p.ColorShades.ShadeName[0],
                            p.ColorShades.ShadeName[1],
                            p.ColorShades.ShadeName[2],
                            p.ColorShades.ShadeName[3],
                            p.ColorShades.ShadeName[4],
                            p.ColorShades.ShadeNameQty[0],
                            p.ColorShades.ShadeNameQty[1],
                            p.ColorShades.ShadeNameQty[2],
                            p.ColorShades.ShadeNameQty[3],
                            p.ColorShades.ShadeNameQty[4]

                            , _ucPurchaseCost.SelectedKeyID
                            , cost.ConsumedThreadCost
                            , cost.ConsumedZariCost
                            , cost.ConsumedSequenceCost
                            , cost.ConsumedThreadCones
                            , cost.ConsumedZariCones
                            , cost.ConsumedSequenceDiscs
                            );

                    if (ProductionBusiness.SaveProduction(xmlProduction))
                    {
                        FillOperatorStitchGrid();
                        _ucPartyNames.Grid.ClearSelection();
                        _ucPartyDesigns.Grid.DataSource = _ucOrderStitch.Grid.DataSource = null;
                        _ucPartyDesigns.Grid.RefreshEdit();
                        _ucOrderStitch.Grid.RefreshEdit();
                        colorShadeBindingSource.DataSource = AddEmptyColorShades();

                        tran.Complete();

                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                    }
                }

                //SetButtonsEnable(add: true, search: true);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SearchRecord()
        {
            productionBindingSource.EndEdit();
            productionBindingSource.ResumeBinding();

            helpHandler.ClearControls();

            try
            {
                int operatorName =
                        (operatorComboBox.SelectedValue != null && Convert.ToInt32(operatorComboBox.SelectedValue) > 0) ? Convert.ToInt32(operatorComboBox.SelectedValue) : -1;

                int helperName =
                    (helperComboBox.SelectedValue != null && Convert.ToInt32(helperComboBox.SelectedValue) > 0) ? Convert.ToInt32(helperComboBox.SelectedValue) : -1;


                frmSearch searchWindow = new frmSearch("Production", ProductionBusiness.GetProductionSearch(operatorName, helperName), ProductionBusiness.DeleteProduction);
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    DataTable production = ProductionBusiness.GetProduction(searchWindow.SelectedKeyID);

                    int partyDesignID = Convert.ToInt32(production.Rows[0]["FkMergedProductionID"]);
                    int purchaseCostID = Convert.ToInt32(production.Rows[0]["FkPurchasePriceID"]);
                    int partyID = Convert.ToInt32(production.Rows[0]["PkPartyID"]);
                    int orderID = Convert.ToInt32(production.Rows[0]["FkOrderID"]);

                    productionBindingSource.DataSource = production;
                    productionBindingSource.Position = 0;

                    DataTable operatorDesign = new DataTable();
                    operatorDesign.Columns.AddRange(new DataColumn[]
                                                        {
                                                            new DataColumn(){ ColumnName ="Design Desc"},
                                                            new DataColumn(){ ColumnName ="Stitch"}
                                                        });

                    foreach (DataRow row in production.Rows)
                    {
                        operatorDesign.Rows.Add("FrontStitch", row["FrontStitch"]);
                        operatorDesign.Rows.Add("BackStitch", row["BackStitch"]);
                        operatorDesign.Rows.Add("GalaStitch", row["GalaStitch"]);
                        operatorDesign.Rows.Add("DamanStitch", row["DamanStitch"]);
                        operatorDesign.Rows.Add("DopattaStitch", row["DopattaStitch"]);
                    }

                    FillCostGrid();
                    _ucPurchaseCost.Grid.DataSource = ProductionBusiness.GetPurchasePrice(purchaseCostID);

                    GetPartyName();
                    _ucPartyNames.Grid.DataSource = ReceivePaymentBusiness.GetParty(string.Empty, partyID);

                    GetDesignNames();
                    _ucPartyDesigns.Grid.DataSource = BusinessControls.GetPartyDesign(string.Empty, partyDesignID);

                    GetOrderStitches();


                    _ucOrderStitch.Grid.DataSource = OrderBusiness.GetOrder(orderID: orderID);
                    _ucDesignDesc.GridDesignList.DataSource = operatorDesign;

                    DataRowView selectedProduction = productionBindingSource.Current as DataRowView;

                    SelectCombos(selectedProduction);
                    SetProductionGrid(selectedProduction);

                    // set Shade Box
                    colorShadeBindingSource.DataSource = ColorShade.GetColorShades(selectedProduction);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            helpHandler.ClearControls();
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {/*
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                productionBindingSource.Position = grdSearch.SelectedRows[0].Index;

                if (productionBindingSource.Position >= 0)
                {
                    DataRowView selectedProduction = productionBindingSource.Current as DataRowView;

                    SelectCombos(selectedProduction);
                    SetProductionGrid(selectedProduction);

                    // set design description boxes
                    //HelperFunction.GetDesignDescription(selectedProduction.Row["DesignDescription"].ToString(),
                    //    frontRadBtn, backRadBtn, galaRadBtn, damanRadBtn, dopattaRadBtn);

                    // set shade box
                    colorShadeBindingSource.DataSource = ColorShade.GetColorShades(selectedProduction);

                    // set cost price
                    costCalculationBindingSource.DataSource = ProductionBusiness.GetCostCalculation(selectedProduction.Row["ProductionNumber"].ToString());
                }

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);

                SetButtonsEnable(search: true, add: true, save: false, remove: true);
            }*/
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                int rounds = 0;
                _OrderStitchList.Clear();
                _CompletedRounds = 0;
                _CurPro_TotSt = 0;
                _TotalDesignStitch = Convert.ToInt32(_ucOrderStitch.Grid.SelectedRows[0].Cells["TotalStitch"].Value);


                foreach (DataGridViewCell val in _ucOrderStitch.Grid.SelectedRows[0].Cells)
                {
                    if (val.ColumnIndex > 0 && val.ColumnIndex < (_ucOrderStitch.Grid.ColumnCount - 1))
                    {
                        _OrderStitchList.Add(index, Convert.ToInt32(val.Value));

                        index++;
                    }
                }

                if (_ucDesignDesc.GridDesignList.Columns.Count < 3)
                {
                    _ucDesignDesc.GridDesignList.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Rounds" });
                    _ucDesignDesc.GridDesignList.Columns[2].ReadOnly = true;
                }

                index = 0;

                foreach (DataGridViewRow row in _ucDesignDesc.GridDesignList.Rows)
                {
                    _CurPro_TotSt += Convert.ToInt32(row.Cells[1].Value);
                    rounds = Formulae.GetCompletedRounds(_OrderStitchList[index], Convert.ToInt32(_ucDesignDesc.GridDesignList[1, index].Value));

                    _CompletedRounds += rounds;

                    row.Cells[2].Value = rounds;

                    index++;
                }

                totalStitchTextBox.Text = _CurPro_TotSt.ToString();

                /* set values global values for Current Production */
                _FkOrderID = _ucOrderStitch.SelectedKeyID;
                _FkPartyDesignID = _ucPartyDesigns.SelectedKeyID;


                // Get Current Stitch
                // Get Previous Stitch
                // Get Merging Production ID (ExtProID)
                // of this Production
                CalculateStitches();


                // Get Total Yards
                // Get Completed Rounds
                // Get SPY
                Formulae.SetResultantValues(_TotalDesignStitch, _CurPro_TotSt, _CurPro_CurSt, out _SPY, out _TotalYards, out _ExactTotalRounds, true);

                totalYardsPrintTextBox.Text = _TotalYards.ToString();
                completedNumberOfRoundsTextBox.Text = _CompletedRounds.ToString();
                stitchPerYardTextBox.Text = _SPY.ToString();

                _ucDesignDesc.GridDesignList.AutoResizeColumns();
            }
            catch (Exception excp)
            {
                MessageBox.Show(excp.Message);
            }
        }
        #endregion

        #region Method
        private void FillCostGrid()
        {
            DataTable table = ProductionBusiness.GetPurchasePrice(-1);

            _ucPurchaseCost = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.PurchaseRate]);
            _ucPurchaseCost.DataSource = table;
            _ucPurchaseCost.LoadIntoParent(pnlPurchaseCost);
        }

        private void GetPartyName()
        {
            _ucPartyNames = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.PartyNames]);
            _ucPartyNames.DataSource = ReceivePaymentBusiness.GetParty(string.Empty);
            _ucPartyNames.ParentMethodCall += new CallBackEvent(GetDesignNames);
            _ucPartyNames.LoadIntoParent(pnlPartyNames);
        }

        private void GetDesignNames()
        {
            _ucPartyDesigns = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.PartyDesigns]);
            _ucPartyDesigns.DataSource =
                BusinessControls.GetPartyDesign(_ucPartyNames.Grid.SelectedRows[0].Cells[Conventions.DBColumns[Conventions.enmDBColumns.PartyName]].Value.ToString());
            _ucPartyDesigns.ParentMethodCall += new CallBackEvent(GetOrderStitches);
            _ucPartyDesigns.LoadIntoParent(pnlDesigns);
        }

        private void GetOrderStitches()
        {
            _ucOrderStitch = new ucSelectionGrid(Conventions.Titles[Conventions.enmTitles.OrderStitches]);
            _ucOrderStitch.DataSource = HelperFunction.ShowOrderGrid(_ucPartyNames, _ucOrderStitch);
            _ucOrderStitch.LoadIntoParent(pnlOrderStitch);
        }

        private void FillOperatorStitchGrid()
        {
            _ucDesignDesc = new ucDesignDescription(true);
            pnlDesignDesc.Controls.Add(_ucDesignDesc);
            pnlDesignDesc.Controls[0].Dock = DockStyle.Fill;
            _ucDesignDesc.GridDesignList.RefreshEdit();
            pnlDesignDesc.Show();
        }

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

        private void CalculateStitches()
        {
            string prevProdNum = extensionOfProduction.Text.Trim();
            int stc = 0;
            int prevCurrentStitch = 0;

            if (!string.IsNullOrEmpty(prevProdNum) && !prevProdNum.Equals("0"))
            {
                DataTable prevProduction = new DataTable();

                prevProduction = ProductionBusiness.GetProduction(productionNumber: prevProdNum);

                if (prevProduction.Rows.Count > 0)
                {
                    int prevDesignStitch = Convert.ToInt32(prevProduction.Rows[0]["StitchQuantity"]);
                    int prevTotalStitch = Convert.ToInt32(prevProduction.Rows[0]["TotalStitch"]);
                    int prevPreviousStitch = Convert.ToInt32(prevProduction.Rows[0]["PreviousStitch"]);
                    int prevCompletedRounds = Convert.ToInt32(prevProduction.Rows[0]["CompletedNumberOfRounds"]);
                    int prevProductionID = Convert.ToInt32(prevProduction.Rows[0]["PkProductionID"]);

                    // from Previous Production
                    int incompleteStitches = prevTotalStitch - (prevDesignStitch * prevCompletedRounds) + prevPreviousStitch;

                    // from Current Production
                    int completeStitches = prevDesignStitch - incompleteStitches;

                    if (_CurPro_TotSt >= completeStitches)
                        _CurPro_CurSt = completeStitches;
                    else
                        _CurPro_CurSt = 0;

                    _CurPro_PrevSt = incompleteStitches;
                    _CurPro_ExtProID = prevProductionID;



                    // values from last production
                    _CurPro_ExtProID = Convert.ToInt32(prevProduction.Rows[0]["PkProductionID"]);
                    prevCurrentStitch = Convert.ToInt32(prevProduction.Rows[0]["CurrentStitch"]);
                }
                else
                    throw new Exception(string.Format("No Production Found with Production Number {0}", prevProdNum));
            }


            // stitches to complete current design of this production
            // current reading = stitches in a design - prev reading
            stc = _TotalDesignStitch - prevCurrentStitch;

            if (_CurPro_TotSt < stc)
            {
                _Current = _CurPro_TotSt;
            }
            else
            {
                /* 'current' of this production is:
                 * 
                 *  current = total - stc
                 *  current = current % design stitch
                 */

                _Current = _CurPro_TotSt - stc;
                _Current = _Current % _TotalDesignStitch;
            }

            _CurPro_CurSt = _Current;
            _CurPro_PrevSt = prevCurrentStitch;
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

        private void AutoCompleteBindings()
        {
            extensionOfProduction.AutoCompleteSource = AutoCompleteSource.CustomSource;
            extensionOfProduction.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            extensionOfProduction.AutoCompleteCustomSource.AddRange(BusinessGenerics.GetAutoComleteList(BusinessGenerics.AutoCompleteList.ProductionNumber));
        }



        private void ClearFields(bool isClearAll = false)
        {/*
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
            false;*/
        }
        #endregion
    }
}