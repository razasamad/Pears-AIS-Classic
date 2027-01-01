using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using BO = ChMME.BO;

namespace ChMME
{
    public partial class frmProduction : Form
    {
        private double spy = 0;
        private double totalYards = 0;
        private double totalRounds = 0;

        public frmProduction()
        {
            InitializeComponent();
        }

        private void frmProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Production);
        }

        private void frmProduction_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;

            try
            {
                DataTable helperTable = EmployeeBusiness.GetEmployees(employeeType: 0);
                DataRow row = helperTable.NewRow();
                row["pkEmployeeId"] = -1;
                row["EmployeeName"] = "[No]";
                helperTable.Rows.InsertAt(row, 0);

                DataTable operatorTable = EmployeeBusiness.GetEmployees(employeeType: 1);
                row = operatorTable.NewRow();
                row["pkEmployeeId"] = -1;
                row["EmployeeName"] = "[Select Operator]";
                operatorTable.Rows.InsertAt(row, 0);

                helperBindingSource.DataSource = helperTable;
                operatorBindingSource.DataSource = operatorTable;

                DataTable billingTable = BillingeBusiness.GetBilling();
                row = billingTable.NewRow();
                row["pkBillingId"] = -1;
                row["BillNumber"] = "[Select Bill]";
                billingTable.Rows.InsertAt(row, 0);

                billingBindingSource.DataSource = billingTable;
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

                    production.FkBillingId = Convert.ToInt32(billNumberComboBox.SelectedValue);
                    production.ProductionNumber = productionNumberTextBox.Text;
                    production.CostPerCone = Convert.ToDouble(costPerConeTextBox.Text);
                    production.PkProductionId = Convert.ToInt32(row["PkProductionId"]);
                    production.ColorCode = row["ColorCode"].ToString();
                    production.CurrentStitch = Convert.ToInt64(row["CurrentStitch"]);
                    production.ProductionDate = Convert.ToDateTime(row["ProductionDate"]);
                    production.FkHelperId = Convert.ToInt32(row["FkHelperId"]);
                    production.FkOperatorId = Convert.ToInt32(row["FkOperatorId"]);
                    production.HeadOff = row["HeadOff"].ToString();
                    production.NumberOfRounds = Convert.ToDouble(row["NumberOfRounds"]);
                    production.Sequence = row["Sequence"].ToString();
                    production.Shift = Convert.ToBoolean(row["Shift"]);
                    production.StitchPerYard = Convert.ToInt64(spy);
                    production.NumberOfSuits = Convert.ToInt32(row["NumberOfSuits"]);
                    production.TotalYard = Convert.ToDouble(row["TotalYard"].ToString());
                    production.Zari = row["Zari"].ToString();
                    production.MachineNumber = machineNumberComboBox.SelectedItem.ToString();

                    production.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                    if (SaveCostCalculation(ProductionBusiness.SaveProduction(production)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                }
                // insert
                else
                {
                    SetPredefinedValues(true);

                    production.PkProductionId = -1;

                    production.FkBillingId = Convert.ToInt32(billNumberComboBox.SelectedValue);
                    production.ProductionNumber = productionNumberTextBox.Text;
                    production.CostPerCone = Convert.ToDouble(costPerConeTextBox.Text);
                    production.ColorCode = colorCodeTextBox.Text;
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

                    if (SaveCostCalculation(ProductionBusiness.SaveProduction(production)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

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
                    (billNumberComboBox.SelectedValue != null && Convert.ToInt32(billNumberComboBox.SelectedValue) > 0) ? Convert.ToInt32(billNumberComboBox.SelectedValue) : -1;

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


                    //// fill grdcombo
                    //grdcboPartyName.DataSource = BaseBusiness.ChocosDb.ExecuteDataSet(CommandType.Text,
                    //                                "Select [pkBillingId], [InvoiceTo] From Billing Where 0 > " + partyName + " Or pkBillingId = " + partyName).Tables[0];
                    //grdcboPartyName.ValueMember = "pkBillingId";
                    //grdcboPartyName.DisplayMember = "InvoiceTo";

                    //// fill grdcombo
                    //grdcboOperatorName.DataSource = BaseBusiness.ChocosDb.ExecuteDataSet(CommandType.Text,
                    //                                "Select [pkEmployeeId], [EmployeeName] From EMployee Where 0 > " + operatorName + " Or pkEmployeeId = " + operatorName).Tables[0];
                    //grdcboOperatorName.ValueMember = "pkEmployeeId";
                    //grdcboOperatorName.DisplayMember = "EmployeeName";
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
            // (stitch per yard = design stitich / 7.5)
            if (!setAll)
            {
                long tmp = 0;
                long.TryParse(stitchQuantityTextBox.Text, out tmp);
                spy = tmp / 7.5;
                spy = Math.Round(spy, 2);
                stitchPerYardTextBox.Text = spy.ToString();
            }

            else
            {
                // (reset stitch per yard)
                long tmp = 0;
                long.TryParse(stitchQuantityTextBox.Text, out tmp);
                spy = tmp / 7.5;
                spy = Math.Round(spy, 2);
                stitchPerYardTextBox.Text = spy.ToString();

                // (total yards = spy * current stitch)
                tmp = 0;
                long.TryParse(currentStitchTextBox.Text, out tmp);
                totalYards = tmp / spy;
                totalYards = Math.Round(totalYards, 2);
                totalYardTextBox.Text = totalYards.ToString();

                // (number of rounds = total yards / 7.5)
                totalRounds = totalYards / 7.5;
                totalRounds = Math.Round(totalRounds, 2);
                numberOfRoundsTextBox.Text = totalRounds.ToString();
            }
        }

        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (operatorComboBox.SelectedIndex > 0)
            {
                filter.Append(string.Format("fkOperatorId = '{0}'", operatorComboBox.SelectedValue.ToString()));
                isConcatenate = true;
            }
            if (helperComboBox.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("fkHelperId = '{0}'", helperComboBox.SelectedValue.ToString()));
            }
            if (helperComboBox.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("PkBillingId = '{0}'", billNumberComboBox.Text.Trim()));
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
            {
                designNameTextBox.Text =
                fabricNameTextBox.Text = string.Empty;
                operatorComboBox.SelectedIndex =
                helperComboBox.SelectedIndex = 0;

                if (billNumberComboBox.Items.Count > 0)
                    billNumberComboBox.SelectedIndex = 0;
            }

            colorCodeTextBox.Text =
            headOffTextBox.Text =
            numberOfRoundsTextBox.Text =
            sequenceTextBox.Text =
            zariTextBox.Text =
            stitchPerYardTextBox.Text =
            numberOfSuitsTextBox.Text =
            totalYardTextBox.Text =
            currentStitchTextBox.Text = string.Empty;

            if (operatorComboBox.Items.Count > 0)
                operatorComboBox.SelectedIndex = 0;
            if (helperComboBox.Items.Count > 0)
                helperComboBox.SelectedIndex = 0;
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
                productionBindingSource.Position = grdSearch.SelectedRows[0].Index;

                SetProductionGrid();
                GetProductionGrid();

                HelperFunction.GetDesignDescription((productionBindingSource.Current as DataRowView).Row["DesignDescription"].ToString(),
                    frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }

        private void SetProductionGrid()
        {
            // Set Helper
            //if (productionBindingSource.Position >= 0 &&
            //    (
            //        (productionBindingSource.Current as DataRowView).Row["FkHelperId"].ToString() == "" ||
            //        (productionBindingSource.Current as DataRowView).Row["FkHelperId"].ToString() == "-1"
            //    ))
            //{
            //    helperComboBox.SelectedIndex = 0;
            //}


            // Set Operator
            if (productionBindingSource.Position >= 0 &&
                (
                    (productionBindingSource.Current as DataRowView).Row["FkOperatorId"] != null &&
                    Convert.ToInt32((productionBindingSource.Current as DataRowView).Row["FkOperatorId"]) > 0
                ))
            {
                BO.Employee emp = new BO.Employee();
                //int.TryParse((productionBindingSource.Current as DataRowView).Row["FkOperatorId"].ToString(), out tmp);
                emp.PkEmployeeId = Convert.ToInt32((productionBindingSource.Current as DataRowView).Row["FkOperatorId"]);
                operatorBindingSource.Position = operatorBindingSource.IndexOf(emp);
            }


            // Set Billing
            //if (productionBindingSource.Position >= 0 &&
            //    (
            //        (productionBindingSource.Current as DataRowView).Row["FkBillingId"].ToString() == "" ||
            //        (productionBindingSource.Current as DataRowView).Row["FkBillingId"].ToString() == "-1"
            //    ))
            //{
            //    helperComboBox.SelectedIndex = 0;
            //}


            machineNumberComboBox.SelectedIndex =
                machineNumberComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["MachineNumber"]);
        }

        private void GetProductionGrid()
        {
            // Set Shift
            if ((bool)grdSearch.SelectedRows[0].Cells["Shift"].Value)
                nightRadioButton.Checked = true;
            else
                dayRadioButton.Checked = true;

            /*
            // Get Operator
            operatorComboBox.SelectedIndex =
                    operatorComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["FkOperatorId"]);

            // Get Billing
            billNumberComboBox.SelectedIndex =
                    billNumberComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["FkBillingId"]);


            // Get Helper
            if (productionBindingSource.Position >= 0 &&
                (
                    (productionBindingSource.Current as DataRowView).Row["FkHelperId"] != null &&
                    Convert.ToInt32((productionBindingSource.Current as DataRowView).Row["FkHelperId"]) > 0
                ))
            {
                helperComboBox.SelectedIndex =
                    helperComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["FkHelperId"]);
            }
            */

            // Get machine combo
            machineNumberComboBox.SelectedIndex =
                machineNumberComboBox.Items.IndexOf(((DataRowView)productionBindingSource.Current)["MachineNumber"]);
        }

        private void stitchQuantityTextBox_TextChanged(object sender, EventArgs e)
        {
            SetPredefinedValues();
        }

        private void billNumberComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            billingBindingSource.Position = (billNumberComboBox.SelectedIndex - 1);
        }

        private bool SaveCostCalculation(long pkProductionId)
        {
            // (stitches per cone)
            const long spc = 300000;

            long ds = Convert.ToInt64(stitchQuantityTextBox.Text);
            long cs = Convert.ToInt64(currentStitchTextBox.Text);
            decimal heads = Convert.ToDecimal(headOffTextBox.Text);
            decimal costPerCone = Convert.ToDecimal(costPerConeTextBox.Text);
            decimal zari = Convert.ToDecimal(zariTextBox.Text);

            // (marked stitches)
            long ms = Convert.ToInt64(ds - (ds * (zari / 100)));

            // (consumption per design)
            decimal cpd = Math.Round(Convert.ToDecimal(ds) / Convert.ToDecimal(spc), 2);

            // (stitches per head)
            int sph = Convert.ToInt32(cs / heads);

            // (consumption per cone = stitch per head / stitch per cone)
            decimal cpc = Math.Round(Convert.ToDecimal(sph) / Convert.ToDecimal(spc), 2);

            // (total cone consumption = consumption per cone * heads consume)
            decimal tcc = Math.Round(cpc * heads, 2);

            // (total consumption amount)
            decimal tca = Math.Round(tcc * costPerCone, 2);

            BO.CostCalculation cost = new BO.CostCalculation();

            cost.PkProductionId = pkProductionId;
            cost.ConeConsumption = Convert.ToDouble(tcc);
            cost.ConsumptionPerDesign = cpd;
            cost.CostPerCone = Convert.ToDouble(costPerCone);
            cost.MarkedStitches = ms;
            cost.TotalConsumption = Convert.ToDouble(tca);

            return ProductionBusiness.SaveCostCalculation(cost);
        }
    }
}