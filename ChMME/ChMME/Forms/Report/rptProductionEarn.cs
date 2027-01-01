using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;
namespace ChMME.Forms.Report
{
    public partial class rptProductionEarn : Form
    {
        public rptProductionEarn()
        {
            InitializeComponent();

            tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            HelperFunction.SetReportPrint(rptvProductionEarn, ReportSource(), "rptProductionEarn");
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProductionEarn);
            rptvProductionEarn.PrintDialog();
        }

        private void rptProductionEarn_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
        }

        private ReportDataSource ReportSource()
        {
            string shift = string.Empty;

            if (tscboShift.SelectedIndex > 0)
                shift = tscboShift.SelectedItem.ToString();

            DataTable table = ProductionBusiness.GetProductionEarningPrint(dtpkrFromDate.Value, dtpkrToDate.Value, tstxtMachineNum.Text, tstxtDesignNum.Text, shift);

            return new ReportDataSource("dsProductionEarnReport", table);
        }
    }
}
