using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmProduction : Form
    {
        public frmProduction()
        {
            InitializeComponent();
        }

        private void FormatBinding()
        {
            lblTotalAmount.DataBindings[0].FormatString = "N2";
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
                DataTable helperTable = EmployeeBusiness.GetEmployees(employeeType: 1);
                DataRow row = helperTable.NewRow();
                row["pkEmployeeId"] = -1;
                row["EmployeeName"] = "[No]";
                helperTable.Rows.InsertAt(row, 0);

                DataTable operatorTable = EmployeeBusiness.GetEmployees(employeeType: 0);
                row = operatorTable.NewRow();
                row["pkEmployeeId"] = -1;
                row["EmployeeName"] = "[Select Operator]";
                operatorTable.Rows.InsertAt(row, 0);

                helperBindingSource.DataSource = helperTable;
                operatorBindingSource.DataSource = operatorTable;

                billingTableAdapter.Fill(dsPartyName.Billing);
                row = dsPartyName.Billing.NewRow();
                row[0] = -1;
                row[1] = "[All]";
                dsPartyName.Billing.Rows.InsertAt(row, 0);
            }
            catch (Exception exp)
            {
                MessageBox.Show(HelperFunction.GetMessageById(101), exp.Message);
            }

            FormatBinding();
            ClearFields(true);
            dateDateTimePicker.Focus();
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
                Production production = new Production();

                // update
                if (productionBindingSource.Position > -1 && productionBindingSource.Current != null)
                {
                    productionBindingSource.EndEdit();
                    productionBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)productionBindingSource.Current;

                    production.PkProductionId = int.Parse(row["PkProductionId"].ToString());
                    production.ColorCode = row["ColorCode"].ToString();
                    production.CurrentStitch = long.Parse(row["CurrentStitch"].ToString());
                    production.Date = DateTime.Parse(row["Date"].ToString());
                    production.Description = row["Description"].ToString();
                    production.DesignName = row["DesignName"].ToString();
                    production.DesignStitch = long.Parse(row["DesignStitch"].ToString());
                    production.FabricName = row["FabricName"].ToString();
                    production.FkHelperId = int.Parse(row["FkHelperId"].ToString());
                    production.FkOperatorId = int.Parse(row["FkOperatorId"].ToString());
                    production.HeadOff = row["HeadOff"].ToString();
                    production.NumberOfRounds = int.Parse(row["NumberOfRounds"].ToString());
                    production.FkBillingId = int.Parse(partyNameCombobox.SelectedValue.ToString());
                    production.PreviousStitch = long.Parse(row["PreviousStitch"].ToString());
                    production.Sequence = row["Sequence"].ToString();
                    production.Shift = bool.Parse(row["Shift"].ToString());
                    production.StitchYard = decimal.Parse(row["StitchYard"].ToString());
                    production.Suits = int.Parse(row["Suits"].ToString());
                    production.TotalStitch = long.Parse(row["TotalStitch"].ToString());
                    production.TotalYard = decimal.Parse(row["TotalYard"].ToString());
                    production.Zari = row["Zari"].ToString();
                    production.TotalAmount = decimal.Parse(lblTotalAmount.Text);

                    if (ProductionBusiness.SaveProduction(production))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                }
                // insert
                else
                {
                    production.PkProductionId = -1;

                    production.ColorCode = colorCodeTextBox.Text;
                    production.CurrentStitch = long.Parse(currentStitchTextBox.Text);
                    production.Date = dateDateTimePicker.Value;
                    production.Description = descriptionTextBox.Text;
                    production.DesignName = designNameTextBox.Text;
                    production.DesignStitch = long.Parse(designStitchTextBox.Text);
                    production.FabricName = fabricNameTextBox.Text;
                    production.FkHelperId = int.Parse(cboHelper.SelectedValue.ToString());
                    production.FkOperatorId = int.Parse(cboOperator.SelectedValue.ToString());
                    production.HeadOff = headOffTextBox.Text;
                    production.NumberOfRounds = int.Parse(numberOfRoundsTextBox.Text);
                    production.FkBillingId = int.Parse(partyNameCombobox.SelectedValue.ToString());
                    production.PreviousStitch = long.Parse(previousStitchTextBox.Text);
                    production.Sequence = sequenceTextBox.Text;
                    production.StitchYard = decimal.Parse(stitchYardTextBox.Text);
                    production.Suits = int.Parse(suitsTextBox.Text);
                    production.TotalAmount = decimal.Parse(lblTotalAmount.Text);
                    production.TotalStitch = long.Parse(totalStitchTextBox.Text);
                    production.TotalYard = decimal.Parse(totalYardTextBox.Text);
                    production.Zari = zariTextBox.Text;
                    production.Shift = (shiftRadioButton.Enabled == true) ? true : false;

                    if (ProductionBusiness.SaveProduction(production))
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
                var tmp = partyNameCombobox.SelectedValue == null ? -1 : int.Parse(partyNameCombobox.SelectedValue.ToString());
                DataTable table = ProductionBusiness.GetProduction(int.Parse(cboOperator.SelectedValue.ToString()),
                    int.Parse(cboHelper.SelectedValue.ToString()), tmp, designNameTextBox.Text,
                    fabricNameTextBox.Text);

                if (table.Rows.Count > 0)
                {
                    var partyName = (Convert.ToInt32(partyNameCombobox.SelectedValue) > 0) ? partyNameCombobox.SelectedValue : -1;
                    var operatorName = (Convert.ToInt32(cboOperator.SelectedValue) > 0) ? cboOperator.SelectedValue : -1;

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
        }

        #region Method
        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (cboOperator.SelectedIndex > 0)
            {
                filter.Append(string.Format("fkOperatorId = '{0}'", cboOperator.SelectedValue.ToString()));
                isConcatenate = true;
            }
            if (cboHelper.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("fkHelperId = '{0}'", cboHelper.SelectedValue.ToString()));
            }
            if (cboHelper.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("PartyName like '%{0}%'", partyNameCombobox.Text.Trim()));
            }
            if (cboHelper.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("DesignName like '%{0}%'", designNameTextBox.Text.Trim()));
            }
            if (cboHelper.SelectedIndex > 0)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("FabricName like '%{0}%'", fabricNameTextBox.Text.Trim()));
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
        {
            partyNameCombobox.Enabled = partyName;
            designNameTextBox.Enabled = designName;
            fabricNameTextBox.Enabled = fabricName;
            cboOperator.Enabled = operatorCombo;
            cboHelper.Enabled = helperCombo;
            designStitchTextBox.Enabled = designStitch;
            colorCodeTextBox.Enabled = colorCode;
            descriptionTextBox.Enabled = description;
            previousStitchTextBox.Enabled = previousStitch;
            headOffTextBox.Enabled = headOff;
            numberOfRoundsTextBox.Enabled = numberOfRounds;
            sequenceTextBox.Enabled = sequence;
            zariTextBox.Enabled = zari;
            stitchYardTextBox.Enabled = stitchYard;
            suitsTextBox.Enabled = suits;
            totalYardTextBox.Enabled = totalYard;
            totalStitchTextBox.Enabled = totalStitch;
            currentStitchTextBox.Enabled = currentStitch;

            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {
            if (isClearAll)
            {
                designNameTextBox.Text =
                fabricNameTextBox.Text = string.Empty;
                cboOperator.SelectedIndex =
                cboHelper.SelectedIndex = 0;

                if (partyNameCombobox.Items.Count > 0)
                    partyNameCombobox.SelectedIndex = 0;
            }

            designStitchTextBox.Text =
            colorCodeTextBox.Text =
            descriptionTextBox.Text =
            previousStitchTextBox.Text =
            headOffTextBox.Text =
            numberOfRoundsTextBox.Text =
            sequenceTextBox.Text =
            zariTextBox.Text =
            stitchYardTextBox.Text =
            suitsTextBox.Text =
            totalYardTextBox.Text =
            totalStitchTextBox.Text =
            currentStitchTextBox.Text = string.Empty;

            if (cboOperator.Items.Count > 0)
                cboOperator.SelectedIndex = 0;
            if (cboHelper.Items.Count > 0)
                cboHelper.SelectedIndex = 0;
        }

        private string GenerateCode()
        {
            string id = string.Empty;
            int ind = 1;

            for (int i = 0; i < 2; i++)
            {
                id += (Guid.NewGuid().ToString().Split('-'))[ind++];
            }

            return id.ToUpper();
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

                if ((bool)grdSearch.SelectedRows[0].Cells["Shift"].Value)
                    radioButton1.Checked = true;
                else
                    shiftRadioButton.Checked = true;

                if (productionBindingSource.Position >= 0 &&
                    (
                        (productionBindingSource.Current as DataRowView).Row["FkHelperId"].ToString() == "" ||
                        (productionBindingSource.Current as DataRowView).Row["FkHelperId"].ToString() == "-1"
                    ))
                {
                    cboHelper.SelectedIndex = 0;
                }

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }

        private void currentStitchTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SetTotal();
        }

        private void previousStitchTextBox_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SetTotal();
        }

        private void SetTotal()
        {
            long a = (currentStitchTextBox.Text.Trim() != string.Empty) ? long.Parse(currentStitchTextBox.Text) : 0;
            
            long b = (previousStitchTextBox.Text.Trim() != string.Empty) ? long.Parse(previousStitchTextBox.Text) : 0;

            totalStitchTextBox.Text = (a + b).ToString();

            //decimal total = (decimal.Parse(totalStitchTextBox.Text) / int.Parse(lblXYZ.Text)) * decimal.Parse(lblCostPerXYZstitches.Text);

            decimal total = (Convert.ToDecimal(a) / int.Parse(lblXYZ.Text)) * decimal.Parse(lblCostPerXYZstitches.Text);
            lblTotalAmount.Text = decimal.Round(total, 2).ToString();
        }
    }
}
