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

            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            toolStripLabel9,
            new System.Windows.Forms.ToolStripControlHost(dtpkrToDate),
            tsbtnSearch,
            tsbtnPrint});
        }

        private void rptProduction_Load(object sender, EventArgs e)
        {
            vwProductionTableAdapter.Fill(this.dsProductionView.vwProduction);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Text = DateTime.Now.AddDays(-30).ToString();
            dtpkrToDate.Text = DateTime.Now.ToString();

            FillEmployees();
        }

        private void rptProduction_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.ProductionReport);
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
            string operatorName = string.Empty;
            string helperName = string.Empty;

            if (tscboOperator.SelectedIndex > 0)
                operatorName = tscboOperator.SelectedItem.ToString();
            if (tscboHelper.SelectedIndex > 0)
                helperName = tscboHelper.SelectedItem.ToString();


            DataTable table = ProductionBusiness.GetProductionPrint(dtpkrFromDate.Value, dtpkrToDate.Value, operatorName, helperName, tstxtPartyName.Text);

            return new ReportDataSource("dsProductionView", table);
        }

        private void FillEmployees()
        {
            DataTable table = EmployeeBusiness.GetEmployees(0);

            tscboOperator.Items.Add("All");
            tscboHelper.Items.Add("[None]");

            // fill helper
            foreach (DataRow row in table.Rows)
            {
                tscboHelper.Items.Add(row["EmployeeName"].ToString());
            }

            table.Rows.Clear();
            table = EmployeeBusiness.GetEmployees(1);

            // fill operator
            foreach (DataRow row in table.Rows)
            {
                tscboOperator.Items.Add(row["EmployeeName"].ToString());
            }

            tscboOperator.SelectedIndex = tscboHelper.SelectedIndex = 0;
        }
    }
}