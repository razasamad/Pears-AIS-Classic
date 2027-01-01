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
            //vw_CostCalculationTableAdapter.Fill(costCalculation.vw_CostCalculation);
            WindowState = FormWindowState.Maximized;
        }

        private void frmCostCalculation_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.CostCalculation);
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            //vw_CostCalculationTableAdapter.Fill(costCalculation.vw_CostCalculation);
            //vw_CostCalculationTableAdapter.Fill(GetDataNEW());
            vw_CostCalculationBindingSource.DataSource = ProductionBusiness.GetCostCalculation(productionTextBox.Text);
            vw_CostCalculationBindingSource.ResetBindings(false);
        }

        private CostCalculation.vw_CostCalculationDataTable GetDataNEW()
        {
            CostCalculation.vw_CostCalculationDataTable table =
                new CostCalculation.vw_CostCalculationDataTable(ProductionBusiness.GetCostCalculation(productionTextBox.Text));

            return table;
        }
    }
}
