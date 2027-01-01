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
            costPerXYZstitchesTextBox.DataBindings[0].FormatString =
            lblTotalCost.DataBindings[0].FormatString =
            lblCostPerYard.DataBindings[0].FormatString =
            lblCostPerRound.DataBindings[0].FormatString = "N2";
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            billingBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, true);
            SetButtonsEnable(save: true, search: true);
            billCodeTextBox.Text = GenerateCode();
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
                decimal rate = decimal.Parse(costPerXYZstitchesTextBox.Text) / int.Parse(xYZTextBox.Text);
                double cpy = Convert.ToDouble(qty * rate) * 2.77;
                cpy = Math.Round(cpy, 2);

                // cost per round (1 round = 7.5 yards)                
                double cpr = cpy * 7.5;
                cpr = Math.Round(cpr, 2);

                // cost per fabric (cpr * fabric length)
                double total = cpr * double.Parse(fabricLengthTextBox.Text);
                total = Math.Round(total, 2);

                lblCostPerRound.Text = cpr.ToString();
                lblCostPerYard.Text = cpy.ToString();
                lblTotalCost.Text = total.ToString();

                // update
                if (billingBindingSource.Position > -1 && billingBindingSource.Current != null)
                {
                    billingBindingSource.EndEdit();
                    billingBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)billingBindingSource.Current;

                    bill.PkBillingId = int.Parse(row["PkBillingId"].ToString());
                    bill.BillCode = row["BillCode"].ToString();
                    bill.BillingDate = DateTime.Parse(row["BillingDate"].ToString());
                    bill.CostPerXYZstitches = decimal.Parse(row["CostPerXYZstitches"].ToString());
                    bill.DesignColor = row["DesignColor"].ToString();
                    bill.DesignDescription = row["DesignDescription"].ToString();
                    bill.DesignName = row["DesignName"].ToString();
                    bill.FabricLength = decimal.Parse(row["FabricLength"].ToString());
                    bill.InvoiceTo = row["InvoiceTo"].ToString();
                    bill.StitchQuantity = long.Parse(row["StitchQuantity"].ToString());
                    bill.XYZ = decimal.Parse(row["XYZ"].ToString());
                    bill.TotalAmount = total;
                    bill.CostPerRound = cpr;
                    bill.CostPerYard = cpy;

                    if (BillingeBusiness.SaveBilling(bill))
                        MessageBox.Show(HelperFunction.GetMessageById(990), HelperFunction.GetMessageById(100));
                }
                // insert
                else
                {
                    bill.PkBillingId = -1;

                    bill.BillCode = billCodeTextBox.Text;
                    bill.BillingDate = DateTime.Parse(billingDateDateTimePicker.Text);
                    bill.CostPerXYZstitches = decimal.Parse(costPerXYZstitchesTextBox.Text);
                    bill.DesignColor = designColorTextBox.Text;
                    bill.DesignDescription = designDescriptionTextBox.Text;
                    bill.DesignName = designNameTextBox.Text;
                    bill.FabricLength = decimal.Parse(fabricLengthTextBox.Text);
                    bill.InvoiceTo = invoiceToTextBox.Text;
                    bill.StitchQuantity = long.Parse(stitchQuantityTextBox.Text);
                    bill.XYZ = decimal.Parse(xYZTextBox.Text);
                    bill.TotalAmount = total;
                    bill.CostPerRound = cpr;
                    bill.CostPerYard = cpy;

                    if (BillingeBusiness.SaveBilling(bill))
                        MessageBox.Show(HelperFunction.GetMessageById(990), HelperFunction.GetMessageById(100));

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
            DataTable table = BillingeBusiness.GetBilling(billCodeTextBox.Text, invoiceToTextBox.Text);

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
            billCodeTextBox.Focus();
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

            if (billCodeTextBox.Text != string.Empty)
            {
                filter.Append(string.Format("BillCode = '{0}'", billCodeTextBox.Text.Trim()));
                isConcatenate = true;
            }
            if (invoiceToTextBox.Text != string.Empty)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("InvoiceTo like '%{0}%'", invoiceToTextBox.Text.Trim()));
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
        {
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

            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {
            if (isClearAll)
            {
                billCodeTextBox.Text =
                invoiceToTextBox.Text = string.Empty;
            }

            billingDateDateTimePicker.Text =
            costPerXYZstitchesTextBox.Text =
            designColorTextBox.Text =
            designDescriptionTextBox.Text =
            designNameTextBox.Text =
            fabricLengthTextBox.Text =
            stitchQuantityTextBox.Text =
            xYZTextBox.Text = string.Empty;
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

        private void frmBilling_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Billing);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                billingBindingSource.Position = grdSearch.SelectedRows[0].Index;
                billCodeTextBox.DataBindings.DefaultDataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
                SetFieldsEnable(false, true, true, true, true, true, true, true, true, true, true);
            }
        }

    }
}
