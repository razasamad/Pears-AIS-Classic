namespace ChMME
{
    partial class rptOrderBalance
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
            this.OrderBalanceSheetPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tslblBar1 = new System.Windows.Forms.ToolStrip();
            this.tslblPartyDesign = new System.Windows.Forms.ToolStripLabel();
            this.tslblSelectedPartyDesign = new System.Windows.Forms.ToolStripLabel();
            this.tstbtnPartyDesign = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.rptvOrderBalance = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.OrderBalanceSheetPrintBindingSource)).BeginInit();
            this.tslblBar1.SuspendLayout();
            this.SuspendLayout();
            // 
            // OrderBalanceSheetPrintBindingSource
            // 
            this.OrderBalanceSheetPrintBindingSource.DataSource = typeof(ChMME.BO.OrderBalanceSheetPrint);
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(235, 41);
            this.tslblReport.Text = "Order Balance Report";
            // 
            // tslblBar1
            // 
            this.tslblBar1.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tslblPartyDesign,
            this.tslblSelectedPartyDesign,
            this.tstbtnPartyDesign,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar1.Location = new System.Drawing.Point(0, 0);
            this.tslblBar1.Name = "tslblBar1";
            this.tslblBar1.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar1.TabIndex = 56;
            this.tslblBar1.Text = "toolStrip1";
            // 
            // tslblPartyDesign
            // 
            this.tslblPartyDesign.BackColor = System.Drawing.Color.Lavender;
            this.tslblPartyDesign.Name = "tslblPartyDesign";
            this.tslblPartyDesign.Size = new System.Drawing.Size(79, 41);
            this.tslblPartyDesign.Text = "Party Design :";
            // 
            // tslblSelectedPartyDesign
            // 
            this.tslblSelectedPartyDesign.AutoSize = false;
            this.tslblSelectedPartyDesign.Name = "tslblSelectedPartyDesign";
            this.tslblSelectedPartyDesign.Size = new System.Drawing.Size(228, 41);
            this.tslblSelectedPartyDesign.Text = "[No Design is Selected]";
            this.tslblSelectedPartyDesign.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tstbtnPartyDesign
            // 
            this.tstbtnPartyDesign.BackColor = System.Drawing.Color.White;
            this.tstbtnPartyDesign.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tstbtnPartyDesign.Image = global::ChMME.Properties.Resources.pick;
            this.tstbtnPartyDesign.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tstbtnPartyDesign.Name = "tstbtnPartyDesign";
            this.tstbtnPartyDesign.Size = new System.Drawing.Size(36, 41);
            this.tstbtnPartyDesign.Click += new System.EventHandler(this.tstbtnPartyDesign_Click);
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
            // rptvOrderBalance
            // 
            this.rptvOrderBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsOrderBalSheet";
            reportDataSource1.Value = this.OrderBalanceSheetPrintBindingSource;
            this.rptvOrderBalance.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvOrderBalance.LocalReport.ReportEmbeddedResource = "ChMME.Reports.rptOrderBalanceSheet.rdlc";
            this.rptvOrderBalance.Location = new System.Drawing.Point(0, 44);
            this.rptvOrderBalance.Name = "rptvOrderBalance";
            this.rptvOrderBalance.ShowBackButton = false;
            this.rptvOrderBalance.ShowExportButton = false;
            this.rptvOrderBalance.ShowFindControls = false;
            this.rptvOrderBalance.ShowPrintButton = false;
            this.rptvOrderBalance.ShowRefreshButton = false;
            this.rptvOrderBalance.ShowStopButton = false;
            this.rptvOrderBalance.Size = new System.Drawing.Size(1008, 658);
            this.rptvOrderBalance.TabIndex = 57;
            // 
            // rptOrderBalance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.rptvOrderBalance);
            this.Controls.Add(this.tslblBar1);
            this.Name = "rptOrderBalance";
            this.Text = "Order Balance";
            this.Load += new System.EventHandler(this.rptInvoiceBalance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.OrderBalanceSheetPrintBindingSource)).EndInit();
            this.tslblBar1.ResumeLayout(false);
            this.tslblBar1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStrip tslblBar1;
        private System.Windows.Forms.ToolStripLabel tslblPartyDesign;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private Microsoft.Reporting.WinForms.ReportViewer rptvOrderBalance;
        private System.Windows.Forms.ToolStripButton tstbtnPartyDesign;
        private System.Windows.Forms.ToolStripLabel tslblSelectedPartyDesign;
        private System.Windows.Forms.BindingSource OrderBalanceSheetPrintBindingSource;

    }
}