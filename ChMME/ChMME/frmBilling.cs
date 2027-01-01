using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmBilling : Form
    {
        public frmBilling()
        {
            InitializeComponent();
        }

        private void FormatBinding()
        {

            //lblTotalCost.DataBindings[0].FormatString =
            //lblCostPerYard.DataBindings[0].FormatString =
            //lblCostPerRound.DataBindings[0].FormatString = "N2";
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            billingBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, true);
            SetButtonsEnable(save: true, search: true);
            billNumberTextBox.Text = BaseBusiness.GenerateCode("BN", "Billing");
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (billingBindingSource.Position > -1 && billingBindingSource.Current != null)
                {
                    billingBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)billingBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                        BillingeBusiness.DeleteBilling(int.Parse(row["PkBillingId"].ToString())))
                    {
                        billingBindingSource.RemoveCurrent();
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
                Billing bill = new Billing();

                // cost per yard
                int qty = int.Parse(stitchQuantityTextBox.Text);
                double rate = double.Parse(costPerThousandStitchesTextBox.Text);
                double cpy = Convert.ToDouble((qty / 1000) * rate) * 2.77;
                cpy = Math.Round(cpy, 2);

                // cost per round (1 round = 7.5 yards)                
                double cpr = cpy * 7.5;
                cpr = Math.Round(cpr, 2);

                // total rounds (fabric length / 7.5 yards)
                double fabLen = 0;
                double.TryParse(fabricLengthTextBox.Text, out fabLen);
                double totalRounds = Math.Round(fabLen / 7.5, 2);

                // total cost (per fabric length) (cpr * fabric length)
                double totalCost = cpr * totalRounds;
                totalCost = Math.Round(totalCost, 2);

                costPerRoundTextBox.Text = cpr.ToString();
                costPerYardTextBox.Text = cpy.ToString();
                totalCostTextBox.Text = totalCost.ToString();
                totalRoundsTextBox.Text = totalRounds.ToString();

                // update
                if (billingBindingSource.Position > -1 && billingBindingSource.Current != null)
                {
                    billingBindingSource.EndEdit();
                    billingBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)billingBindingSource.Current;

                    bill.PkBillingId = Convert.ToInt32(row["PkBillingId"]);
                    bill.BillNumber = row["BillNumber"].ToString();
                    bill.PartyName = row["PartyName"].ToString();
                    bill.DesignName = row["DesignName"].ToString();
                    bill.DesignColor = row["DesignColor"].ToString();                    
                    bill.BillingDate = Convert.ToDateTime(row["BillingDate"]);
                    bill.CostPerThousandStitches = Convert.ToDouble(row["CostPerThousandStitches"]);
                    bill.FabricLength = Convert.ToDouble(row["FabricLength"]);
                    bill.StitchQuantity = Convert.ToInt64(row["StitchQuantity"]);
                    bill.TotalCost = totalCost;
                    bill.CostPerRound = cpr;
                    bill.CostPerYard = cpy;
                    bill.FabricName = row["FabricName"].ToString();
                    bill.DesignNumber = row["DesignNumber"].ToString();
                    bill.TotalRounds = Convert.ToInt32(row["TotalRounds"]);

                    bill.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                    if (BillingeBusiness.SaveBilling(bill))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                }
                // insert
                else
                {
                    bill.PkBillingId = -1;

                    bill.BillNumber = billNumberTextBox.Text;
                    bill.PartyName = partyNameTextBox.Text;
                    bill.DesignName = designNameTextBox.Text;
                    bill.DesignColor = designColorTextBox.Text;                    
                    bill.BillingDate = DateTime.Parse(billingDateDateTimePicker.Text);
                    bill.CostPerThousandStitches = Convert.ToDouble(costPerThousandStitchesTextBox.Text);
                    bill.FabricLength = Convert.ToDouble(fabricLengthTextBox.Text);
                    bill.StitchQuantity = Convert.ToInt64(stitchQuantityTextBox.Text);
                    bill.TotalCost = totalCost;
                    bill.CostPerRound = cpr;
                    bill.CostPerYard = cpy;
                    bill.FabricName = fabricNameTextBox.Text;
                    bill.DesignNumber = designNumberTextBox.Text;
                    bill.TotalRounds = Convert.ToDouble(totalRoundsTextBox.Text);

                    bill.DesignDescription = HelperFunction.SetDesignDescription(frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                    if (BillingeBusiness.SaveBilling(bill))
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
            billingBindingSource.EndEdit();
            billingBindingSource.ResumeBinding();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);
            DataTable table = BillingeBusiness.GetBilling(billNumberTextBox.Text, partyNameTextBox.Text);

            if (table.Rows.Count > 0)
            {
                billingBindingSource.Filter = SetFilter();

                try
                {
                    billingBindingSource.DataSource = null;
                }
                catch
                { }

                billingBindingSource.DataSource = table;



                grdSearch.DataSource = billingBindingSource;
                grdSearch.Columns[0].Visible = false;
                SetFieldsEnable(grid: true);
            }
            else
            {
                SetFieldsEnable();
            }
        }

        private void frmBilling_Load(object sender, EventArgs e)
        {
            ClearFields(true);
            FormatBinding();
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
            grdSearch.DataSource = billingBindingSource;
            billNumberTextBox.Focus();
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        #region Method
        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (billNumberTextBox.Text != string.Empty)
            {
                filter.Append(string.Format("BillNumber = '{0}'", billNumberTextBox.Text.Trim()));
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
            if (isClearAll)
            {
                billNumberTextBox.Text =
                partyNameTextBox.Text = string.Empty;
            }

            billingDateDateTimePicker.Text =
            costPerThousandStitchesTextBox.Text =
            designColorTextBox.Text =
            designNameTextBox.Text =
            fabricLengthTextBox.Text =
            stitchQuantityTextBox.Text = string.Empty;
        }
        #endregion

        private void frmBilling_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Billing);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                billingBindingSource.Position = grdSearch.SelectedRows[0].Index;
                //billNumberTextBox.DataBindings.DefaultDataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;

                // set design description boxes
                HelperFunction.GetDesignDescription((billingBindingSource.Current as DataRowView).Row["DesignDescription"].ToString(),
                    frontCheckBox, backCheckBox, galaCheckBox, damanCheckBox, dopattaCheckBox);

                SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, true);
            }
        }

    }
}
