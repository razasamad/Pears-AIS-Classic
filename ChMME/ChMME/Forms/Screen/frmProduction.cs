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

        private frmSearch searchWindow;

        private int _CurPro_CurSt = 0;
        private int _CurPro_TotSt = 0;
        private int _CurPro_PrevSt = 0;
        private int _CurPro_ExtProID = 0;

        private int _FkOrderID = 0;
        private int _FkPartyDesignID = 0;

        private string Col_TheardPrice = "ThreadPrice";
        private string Col_ZariPrice = "ZariPrice";
        private string Col_SequencePrice = "SequencePrice";

        private string Col_TotalDesignStitch = "StitchQuantity";
        #endregion

        public frmProduction()
        {
            InitializeComponent();
            FormClosing += new FormClosingEventHandler(frmProduction_FormClosing);

            _ucControlStrip = new ucTopControlsStrip("Record Production", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        #region Events
        private void frmProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Production);
        }

        private void frmProduction_Load(object sender, EventArgs e)
        {
            HelperFunction.SetSearchControlColor(operatorComboBox, helperComboBox);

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

            helpHandler.ClearControls();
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

                p.PkProductionID = (searchWindow == null) ? -1 : searchWindow.SelectedKeyID;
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
                            p.PkProductionID, operatorComboBox.SelectedValue, helperComboBox.SelectedValue, _ucOrderStitch.SelectedKeyID, _ucPartyDesigns.SelectedKeyID,
                            _CurPro_ExtProID, productionDateDateTimePicker.Value, productionNumberTextBox.Text, dayRadioButton.Checked,
                            stitchPerYardTextBox.Text, _Current, _CurPro_PrevSt, machineNumberComboBox.Text, headOffTextBox.Text,
                            _ucDesignDesc.CompletedRounds, _TotalYards, sequenceQtyTextBox.Text, zariQtyTextBox.Text,

                            _ucDesignDesc.DesignGrid[1, 0].Value,
                            _ucDesignDesc.DesignGrid[1, 1].Value,
                            _ucDesignDesc.DesignGrid[1, 2].Value,
                            _ucDesignDesc.DesignGrid[1, 3].Value,
                            _ucDesignDesc.DesignGrid[1, 4].Value,

                            _ucDesignDesc.DesignGrid[2, 0].Value,
                            _ucDesignDesc.DesignGrid[2, 1].Value,
                            _ucDesignDesc.DesignGrid[2, 2].Value,
                            _ucDesignDesc.DesignGrid[2, 3].Value,
                            _ucDesignDesc.DesignGrid[2, 4].Value,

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
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                _ucControlStrip.AllowToMaintainControlStatus();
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


                searchWindow = new frmSearch("Production", ProductionBusiness.GetProductionSearch(operatorName, helperName), ProductionBusiness.DeleteProduction);
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    _ucControlStrip.SetToUpdateMode();

                    DataTable production = ProductionBusiness.GetProduction(searchWindow.SelectedKeyID);

                    _CurPro_ExtProID = (production.Rows[0]["FkMergedProductionID"].ToString() == string.Empty) ? 0 : Convert.ToInt32(production.Rows[0]["FkMergedProductionID"]);


                    productionBindingSource.DataSource = production;
                    productionBindingSource.Position = 0;

                    DataTable operatorDesign = new DataTable();
                    operatorDesign.Columns.AddRange(new DataColumn[]
                                                        {
                                                            new DataColumn(){ ColumnName ="DesignDesc"},
                                                            new DataColumn(){ ColumnName ="Stitch"},
                                                            new DataColumn(){ ColumnName ="Round"}
                                                        });

                    operatorDesign.Rows.Add("Front", production.Rows[0]["FrontStitch"], production.Rows[0]["FrontRound"]);
                    operatorDesign.Rows.Add("Back", production.Rows[0]["BackStitch"], production.Rows[0]["BackRound"]);
                    operatorDesign.Rows.Add("Gala", production.Rows[0]["GalaStitch"], production.Rows[0]["GalaRound"]);
                    operatorDesign.Rows.Add("Daman", production.Rows[0]["DamanStitch"], production.Rows[0]["DamanRound"]);
                    operatorDesign.Rows.Add("Dopatta", production.Rows[0]["DopattaStitch"], production.Rows[0]["DopattaRound"]);

                    FillCostGrid();
                    _ucPurchaseCost.SelectedKeyID = Convert.ToInt32(production.Rows[0]["FkPurchasePriceID"]);
                    _ucPurchaseCost.Grid.DataSource = ProductionBusiness.GetPurchasePrice(_ucPurchaseCost.SelectedKeyID);


                    GetPartyName();
                    _ucPartyNames.Grid.DataSource = ReceivePaymentBusiness.GetParty(string.Empty, Convert.ToInt32(production.Rows[0]["PkPartyID"]));


                    GetDesignNames();
                    _ucPartyDesigns.SelectedKeyID = (production.Rows[0]["FkPartyDesignID"].ToString() == string.Empty) ? 0 : Convert.ToInt32(production.Rows[0]["FkPartyDesignID"]);
                    _ucPartyDesigns.Grid.DataSource = BusinessControls.GetPartyDesign(string.Empty, _ucPartyDesigns.SelectedKeyID);


                    GetOrderStitches();
                    _ucOrderStitch.Grid.DataSource = ProductionBusiness.GetProductionOrderSearch(searchWindow.SelectedKeyID);
                    _ucOrderStitch.SelectedKeyID = Convert.ToInt32(production.Rows[0]["FkOrderID"]);

                    _ucDesignDesc = new ucDesignDescription(true);
                    _ucDesignDesc.LoadIntoParent(pnlDesignDesc);
                    _ucDesignDesc.DesignGrid.DataSource = operatorDesign;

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

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                _TotalDesignStitch = Convert.ToInt32(_ucOrderStitch.Grid.SelectedRows[0].Cells[Col_TotalDesignStitch].Value);

                _ucDesignDesc.RoundCalculation(_ucOrderStitch, out _CurPro_TotSt);

                totalStitchTextBox.Text = _CurPro_TotSt.ToString();


                /* set values global values for Current Production */
                //_FkOrderID = _ucOrderStitch.SelectedKeyID;
                //_FkPartyDesignID = _ucPartyDesigns.SelectedKeyID;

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
                completedNumberOfRoundsTextBox.Text = _ucDesignDesc.CompletedRounds.ToString();
                stitchPerYardTextBox.Text = _SPY.ToString();

                _ucDesignDesc.DesignGrid.AutoResizeColumns();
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
            _ucDesignDesc.LoadIntoParent(pnlDesignDesc);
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

            // new
            _CurPro_ExtProID = 0;
            // end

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
        #endregion
    }
}