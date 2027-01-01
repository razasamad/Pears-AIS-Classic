using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmCostCalculation : Form
    {
        public frmCostCalculation()
        {
            InitializeComponent();
        }

        private void frmCostCalculation_Load(object sender, EventArgs e)
        {
            HelperFunction.SetSearchControlColor(productionTextBox);
            helpHandler.RegisterControls(this);
            helpHandler.ClearControls();
            WindowState = FormWindowState.Maximized;
        }

        private void frmCostCalculation_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.CostCalculation);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            DataTable table = ProductionBusiness.GetCostCalculation(productionTextBox.Text);
            costCalculationPrintBindingSource.DataSource = table;

            if (table.Rows.Count > 0)
            {
                lblNoRecord.Visible = false;
                productionDateTextBox.DataBindings[0].FormatString = "dd MMM, yyyy";

                totalCostTextBox.Text = string.Format("{0}",    Convert.ToDouble(consumedThreadCostTextBox.Text)
                                                              + Convert.ToDouble(consumedZariCostTextBox.Text)
                                                              + Convert.ToDouble(consumedSequenceCostTextBox.Text));
            }
            else
            {
                lblNoRecord.Visible = true;
            }
        }
    }
}
