using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
            // TODO: This line of code loads data into the 'dsCostCalculationScreen.vwCostCalculation' table. You can move, or remove it, as needed.
            //this.vwCostCalculationTableAdapter.Fill(this.dsCostCalculationScreen.vwCostCalculation);
            WindowState = FormWindowState.Maximized;
        }

        private void frmCostCalculation_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.CostCalculation);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            DataTable table = ProductionBusiness.GetCostCalculation(productionTextBox.Text);
            vwCostCalculationBindingSource.DataSource = table;

            if (table.Rows.Count > 0)
            {
                lblNoRecord.Visible = false;
            }
            else
            {
                lblNoRecord.Visible = true;
            }
        }

    }
}
