namespace ChMME
{
    partial class rptExpense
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptExpense));
            this.rptvBilling = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            this.tslblBar = new System.Windows.Forms.ToolStrip();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnExpense = new System.Windows.Forms.ToolStripLabel();
            this.tscboExpense = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel10 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel9 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel8 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.rptvExpense = new Microsoft.Reporting.WinForms.ReportViewer();
            this.ExpenseBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tslblBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpenseBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rptvBilling
            // 
            this.rptvBilling.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsBilling";
            reportDataSource1.Value = null;
            this.rptvBilling.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvBilling.LocalReport.ReportEmbeddedResource = "ChMME.rptBilling.rdlc";
            this.rptvBilling.Location = new System.Drawing.Point(0, 0);
            this.rptvBilling.Name = "rptvBilling";
            this.rptvBilling.ShowBackButton = false;
            this.rptvBilling.ShowExportButton = false;
            this.rptvBilling.ShowFindControls = false;
            this.rptvBilling.ShowPrintButton = false;
            this.rptvBilling.ShowRefreshButton = false;
            this.rptvBilling.ShowStopButton = false;
            this.rptvBilling.Size = new System.Drawing.Size(961, 562);
            this.rptvBilling.TabIndex = 47;
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(285, 12);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 49;
            // 
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(470, 12);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 48;
            // 
            // tslblBar
            // 
            this.tslblBar.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tsbtnExpense,
            this.tscboExpense,
            this.toolStripLabel7,
            this.toolStripLabel10,
            this.toolStripLabel9,
            this.toolStripLabel8,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar.Location = new System.Drawing.Point(0, 0);
            this.tslblBar.Name = "tslblBar";
            this.tslblBar.Size = new System.Drawing.Size(961, 44);
            this.tslblBar.TabIndex = 50;
            this.tslblBar.Text = "toolStrip1";
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(205, 41);
            this.tslblReport.Text = "Production Report";
            // 
            // tsbtnExpense
            // 
            this.tsbtnExpense.Name = "tsbtnExpense";
            this.tsbtnExpense.Size = new System.Drawing.Size(55, 41);
            this.tsbtnExpense.Text = "Expense :";
            // 
            // tscboExpense
            // 
            this.tscboExpense.BackColor = System.Drawing.Color.Lavender;
            this.tscboExpense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscboExpense.DropDownWidth = 150;
            this.tscboExpense.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.tscboExpense.Name = "tscboExpense";
            this.tscboExpense.Size = new System.Drawing.Size(150, 44);
            // 
            // toolStripLabel7
            // 
            this.toolStripLabel7.Name = "toolStripLabel7";
            this.toolStripLabel7.Size = new System.Drawing.Size(77, 41);
            this.toolStripLabel7.Text = "   From Date :";
            // 
            // toolStripLabel10
            // 
            this.toolStripLabel10.Name = "toolStripLabel10";
            this.toolStripLabel10.Size = new System.Drawing.Size(124, 41);
            this.toolStripLabel10.Text = "                                       ";
            // 
            // toolStripLabel9
            // 
            this.toolStripLabel9.Name = "toolStripLabel9";
            this.toolStripLabel9.Size = new System.Drawing.Size(63, 41);
            this.toolStripLabel9.Text = "   To Date :";
            // 
            // toolStripLabel8
            // 
            this.toolStripLabel8.Name = "toolStripLabel8";
            this.toolStripLabel8.Size = new System.Drawing.Size(106, 41);
            this.toolStripLabel8.Text = "                                 ";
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
            // rptvExpense
            // 
            this.rptvExpense.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource2.Name = "dsExpense";
            reportDataSource2.Value = this.ExpenseBindingSource;
            this.rptvExpense.LocalReport.DataSources.Add(reportDataSource2);
            this.rptvExpense.LocalReport.ReportEmbeddedResource = "ChMME.rptExpense.rdlc";
            this.rptvExpense.Location = new System.Drawing.Point(0, 44);
            this.rptvExpense.Name = "rptvExpense";
            this.rptvExpense.ShowBackButton = false;
            this.rptvExpense.ShowExportButton = false;
            this.rptvExpense.ShowFindControls = false;
            this.rptvExpense.ShowPrintButton = false;
            this.rptvExpense.ShowRefreshButton = false;
            this.rptvExpense.ShowStopButton = false;
            this.rptvExpense.Size = new System.Drawing.Size(961, 518);
            this.rptvExpense.TabIndex = 53;
            // 
            // ExpenseBindingSource
            // 
            this.ExpenseBindingSource.DataSource = typeof(ChMME.BO.Expense);
            // 
            // rptExpense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(961, 562);
            this.Controls.Add(this.dtpkrToDate);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.rptvExpense);
            this.Controls.Add(this.tslblBar);
            this.Controls.Add(this.rptvBilling);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "rptExpense";
            this.Text = "Expense Sheet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.rptExpense_FormClosing);
            this.Load += new System.EventHandler(this.rptExpense_Load);
            this.tslblBar.ResumeLayout(false);
            this.tslblBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ExpenseBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptvBilling;
        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private System.Windows.Forms.DateTimePicker dtpkrToDate;
        private System.Windows.Forms.ToolStrip tslblBar;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStripLabel tsbtnExpense;
        private System.Windows.Forms.ToolStripComboBox tscboExpense;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private System.Windows.Forms.ToolStripLabel toolStripLabel10;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel toolStripLabel9;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.ToolStripLabel toolStripLabel8;
        private Microsoft.Reporting.WinForms.ReportViewer rptvExpense;
        private System.Windows.Forms.BindingSource ExpenseBindingSource;
    }
}