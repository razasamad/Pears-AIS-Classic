using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using Microsoft.Reporting.WinForms;

namespace ChMME
{
    public partial class rptPaidSalaryBalanceSheet : Form
    {
        private bool bRegisteredAsBS;
        private string rptName = string.Empty;

        internal rptPaidSalaryBalanceSheet(MdiInformer.Windows RegisteredAs)
        {
            InitializeComponent();

            tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            toolStripLabel7,
            new System.Windows.Forms.ToolStripControlHost(dtpkrFromDate),
            tsbtnSearch,
            tsbtnPrint});

            if (RegisteredAs == MdiInformer.Windows.PaidSalaryBalanceReport)
            {
                tslblReport.Text = "Paid Salary Balance Report";
                bRegisteredAsBS = true;
                FormClosing += new FormClosingEventHandler(rptPaidSalaryBalanceReport_FormClosing);
                rptName = "ChMME.rptPaidSalaryBalanceSheet.rdlc";
            }
            else
            {
                tslblReport.Text = "Monthly Salary Report";
                bRegisteredAsBS = false;
                FormClosing += new FormClosingEventHandler(rptMonthlySalaryReport_FormClosing);
                rptName = "ChMME.rptMonthlySalarySheet.rdlc";
            }
        }

        void rptMonthlySalaryReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.MonthlySalaryReport);
        }

        void rptPaidSalaryBalanceReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.PaidSalaryBalanceReport);
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            //reset the report viewer
            rptvProduction.Reset();

            //set processing to local mode
            rptvProduction.ProcessingMode = ProcessingMode.Local;
            rptvProduction.LocalReport.DataSources.Clear();
            rptvProduction.LocalReport.ReportPath = null;
            rptvProduction.LocalReport.ReportEmbeddedResource = rptName;

            rptvProduction.LocalReport.DataSources.Add(ReportSource());
            rptvProduction.RefreshReport();
        }

        private void tsbtnPrint_Click(object sender, EventArgs e)
        {
            HelperFunction.AdjustPrint(rptvProduction);
            rptvProduction.PrintDialog();
        }

        private void rptPaidSalaryBalanceSheet_Load(object sender, EventArgs e)
        {
            PaidSalarySheetPrintBindingSource.DataSource = SalaryPaymentBusiness.GetPaidSalaryBalanceSheet(dtpkrFromDate.Value);
            WindowState = FormWindowState.Maximized;
            dtpkrFromDate.Value = DateTime.Now;
        }

        private ReportDataSource ReportSource()
        {
            DataTable table = new DataTable();

            if (bRegisteredAsBS)
                table =SalaryPaymentBusiness.GetPaidSalaryBalanceSheet(dtpkrFromDate.Value);
            else
                table = SalaryPaymentBusiness.GetMonthlySalarySheet(dtpkrFromDate.Value);

            return new ReportDataSource("objPaidSalaryBalanceSheet", table);
        }
    }
}
