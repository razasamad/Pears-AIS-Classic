using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptProduction : Form
    {
        public rptProduction()
        {
            InitializeComponent();

            tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});

            FormClosing += new FormClosingEventHandler(rptProduction_FormClosing);
        }

        private void rptProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ProductionReport);
        }

        private void rptProduction_Load(object sender, EventArgs e)
        {
            vwProductionPrintTableAdapter.Fill(dsProductionReport.vwProductionPrint);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProduction);
            rptvProduction.PrintDialog();
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvProduction.Reset();

            //set processing to local mode
            rptvProduction.ProcessingMode = ProcessingMode.Local;
            rptvProduction.LocalReport.DataSources.Clear();
            rptvProduction.LocalReport.ReportPath = null;
            rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptProduction.rdlc";

            rptvProduction.LocalReport.DataSources.Add(ReportSource());
            rptvProduction.RefreshReport();
        }

        private ReportDataSource ReportSource()
        {
            string shift = string.Empty;

            if (tscboShift.SelectedIndex > 0)
                shift = tscboShift.SelectedItem.ToString();

            DataTable table = ProductionBusiness.GetProductionPrint(dtpkrFromDate.Value, dtpkrToDate.Value, tstxtMachineNum.Text, tstxtDesignNum.Text, shift);

            return new ReportDataSource("dsProductionReport", table);
        }
    }
}