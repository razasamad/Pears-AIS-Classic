namespace ChMME
{
    partial class rptReceivingBalance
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
            this.rptvProduction = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tslblInvoiceNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtInvoiceNum = new System.Windows.Forms.ToolStripTextBox();
            this.tslblBar1 = new System.Windows.Forms.ToolStrip();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.ReceivingBalanceSheetPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tslblBar1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReceivingBalanceSheetPrintBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // rptvProduction
            // 
            this.rptvProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "objReceivingBalance";
            reportDataSource1.Value = this.ReceivingBalanceSheetPrintBindingSource;
            this.rptvProduction.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptReceivingBalance.rdlc";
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
            // tslblInvoiceNum
            // 
            this.tslblInvoiceNum.BackColor = System.Drawing.Color.Lavender;
            this.tslblInvoiceNum.Name = "tslblInvoiceNum";
            this.tslblInvoiceNum.Size = new System.Drawing.Size(61, 41);
            this.tslblInvoiceNum.Text = "Invoice # :";
            // 
            // tstxtInvoiceNum
            // 
            this.tstxtInvoiceNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtInvoiceNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtInvoiceNum.Name = "tstxtInvoiceNum";
            this.tstxtInvoiceNum.Size = new System.Drawing.Size(200, 44);
            // 
            // tslblBar1
            // 
            this.tslblBar1.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tslblInvoiceNum,
            this.tstxtInvoiceNum,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar1.Location = new System.Drawing.Point(0, 0);
            this.tslblBar1.Name = "tslblBar1";
            this.tslblBar1.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar1.TabIndex = 53;
            this.tslblBar1.Text = "toolStrip1";
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(274, 41);
            this.tslblReport.Text = "Receiving Balance Report";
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
            // ReceivingBalanceSheetPrintBindingSource
            // 
            this.ReceivingBalanceSheetPrintBindingSource.DataSource = typeof(ChMME.BO.ReceivingBalanceSheetPrint);
            // 
            // rptReceivingBalance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.rptvProduction);
            this.Controls.Add(this.tslblBar1);
            this.Name = "rptReceivingBalance";
            this.Text = "ReceivingBalance";
            this.Load += new System.EventHandler(this.rptReceivingBalance_Load);
            this.Click += new System.EventHandler(this.rptReceivingBalance_Load);
            this.tslblBar1.ResumeLayout(false);
            this.tslblBar1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReceivingBalanceSheetPrintBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptvProduction;
        private System.Windows.Forms.ToolStripLabel tslblInvoiceNum;
        private System.Windows.Forms.ToolStripTextBox tstxtInvoiceNum;
        private System.Windows.Forms.ToolStrip tslblBar1;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.BindingSource ReceivingBalanceSheetPrintBindingSource;
    }
}