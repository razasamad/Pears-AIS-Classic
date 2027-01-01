namespace ChMME
{
    partial class rptPaidSalaryBalanceSheet
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.PaidSalarySheetPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.rptvProduction = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tslblBar2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)(this.PaidSalarySheetPrintBindingSource)).BeginInit();
            this.tslblBar2.SuspendLayout();
            this.SuspendLayout();
            // 
            // PaidSalarySheetPrintBindingSource
            // 
            this.PaidSalarySheetPrintBindingSource.DataSource = typeof(ChMME.BO.PaidSalarySheetPrint);
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(53, 36);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.ShowUpDown = true;
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 57;
            // 
            // rptvProduction
            // 
            this.rptvProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "objPaidSalaryBalanceSheet";
            reportDataSource1.Value = this.PaidSalarySheetPrintBindingSource;
            this.rptvProduction.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.Reports.rptPaidSalaryBalanceSheet.rdlc";
            this.rptvProduction.Location = new System.Drawing.Point(0, 44);
            this.rptvProduction.Name = "rptvProduction";
            this.rptvProduction.ShowBackButton = false;
            this.rptvProduction.ShowExportButton = false;
            this.rptvProduction.ShowFindControls = false;
            this.rptvProduction.ShowPrintButton = false;
            this.rptvProduction.ShowRefreshButton = false;
            this.rptvProduction.ShowStopButton = false;
            this.rptvProduction.Size = new System.Drawing.Size(1008, 658);
            this.rptvProduction.TabIndex = 55;
            // 
            // tslblBar2
            // 
            this.tslblBar2.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel7,
            this.tsbtnSearch,
            this.tsbtnPrint,
            this.tslblReport});
            this.tslblBar2.Location = new System.Drawing.Point(0, 0);
            this.tslblBar2.Name = "tslblBar2";
            this.tslblBar2.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar2.TabIndex = 54;
            this.tslblBar2.Text = "toolStrip1";
            // 
            // toolStripLabel7
            // 
            this.toolStripLabel7.Name = "toolStripLabel7";
            this.toolStripLabel7.Size = new System.Drawing.Size(68, 41);
            this.toolStripLabel7.Text = "From Date :";
            // 
            // tsbtnSearch
            // 
            this.tsbtnSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSearch.Image = global::ChMME.Properties.Resources.search;
            this.tsbtnSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSearch.Name = "tsbtnSearch";
            this.tsbtnSearch.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnSearch.Size = new System.Drawing.Size(56, 41);
            this.tsbtnSearch.Text = "&Search";
            this.tsbtnSearch.Click += new System.EventHandler(this.tsbtnSearch_Click);
            // 
            // tsbtnPrint
            // 
            this.tsbtnPrint.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnPrint.Image = global::ChMME.Properties.Resources.print_3;
            this.tsbtnPrint.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnPrint.Name = "tsbtnPrint";
            this.tsbtnPrint.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnPrint.Size = new System.Drawing.Size(56, 41);
            this.tsbtnPrint.Text = "&Print this report";
            this.tsbtnPrint.Click += new System.EventHandler(this.tsbtnPrint_Click);
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(287, 41);
            this.tslblReport.Text = "Paid Salary Balance Report";
            // 
            // rptPaidSalaryBalanceSheet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.rptvProduction);
            this.Controls.Add(this.tslblBar2);
            this.Name = "rptPaidSalaryBalanceSheet";
            this.Text = "PaidSalaryBalanceSheet";
            this.Load += new System.EventHandler(this.rptPaidSalaryBalanceSheet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PaidSalarySheetPrintBindingSource)).EndInit();
            this.tslblBar2.ResumeLayout(false);
            this.tslblBar2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private Microsoft.Reporting.WinForms.ReportViewer rptvProduction;
        private System.Windows.Forms.ToolStrip tslblBar2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.BindingSource PaidSalarySheetPrintBindingSource;
    }
}