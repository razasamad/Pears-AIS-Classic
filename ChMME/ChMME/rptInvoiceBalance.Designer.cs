namespace ChMME
{
    partial class rptInvoiceBalance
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
            this.InvoiceBalanceSheetPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tslblBar1 = new System.Windows.Forms.ToolStrip();
            this.tslblOrderNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtOrderNum = new System.Windows.Forms.ToolStripTextBox();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.rptvInvoiceBalance = new Microsoft.Reporting.WinForms.ReportViewer();
            ((System.ComponentModel.ISupportInitialize)(this.InvoiceBalanceSheetPrintBindingSource)).BeginInit();
            this.tslblBar1.SuspendLayout();
            this.SuspendLayout();
            // 
            // InvoiceBalanceSheetPrintBindingSource
            // 
            this.InvoiceBalanceSheetPrintBindingSource.DataSource = typeof(ChMME.BO.InvoiceBalanceSheetPrint);
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(252, 41);
            this.tslblReport.Text = "Invoice Balance Report";
            // 
            // tslblBar1
            // 
            this.tslblBar1.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tslblOrderNum,
            this.tstxtOrderNum,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar1.Location = new System.Drawing.Point(0, 0);
            this.tslblBar1.Name = "tslblBar1";
            this.tslblBar1.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar1.TabIndex = 56;
            this.tslblBar1.Text = "toolStrip1";
            // 
            // tslblOrderNum
            // 
            this.tslblOrderNum.BackColor = System.Drawing.Color.Lavender;
            this.tslblOrderNum.Name = "tslblOrderNum";
            this.tslblOrderNum.Size = new System.Drawing.Size(53, 41);
            this.tslblOrderNum.Text = "Order # :";
            // 
            // tstxtOrderNum
            // 
            this.tstxtOrderNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtOrderNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtOrderNum.Name = "tstxtOrderNum";
            this.tstxtOrderNum.Size = new System.Drawing.Size(200, 44);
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
            // rptvInvoiceBalance
            // 
            this.rptvInvoiceBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "objInvoiceBalanceSheet";
            reportDataSource1.Value = this.InvoiceBalanceSheetPrintBindingSource;
            this.rptvInvoiceBalance.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvInvoiceBalance.LocalReport.ReportEmbeddedResource = "ChMME.rptInvoiceBalanceSheet.rdlc";
            this.rptvInvoiceBalance.Location = new System.Drawing.Point(0, 44);
            this.rptvInvoiceBalance.Name = "rptvInvoiceBalance";
            this.rptvInvoiceBalance.ShowBackButton = false;
            this.rptvInvoiceBalance.ShowExportButton = false;
            this.rptvInvoiceBalance.ShowFindControls = false;
            this.rptvInvoiceBalance.ShowPrintButton = false;
            this.rptvInvoiceBalance.ShowRefreshButton = false;
            this.rptvInvoiceBalance.ShowStopButton = false;
            this.rptvInvoiceBalance.Size = new System.Drawing.Size(1008, 658);
            this.rptvInvoiceBalance.TabIndex = 57;
            // 
            // rptInvoiceBalance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.rptvInvoiceBalance);
            this.Controls.Add(this.tslblBar1);
            this.Name = "rptInvoiceBalance";
            this.Text = "InvoiceBalance";
            this.Load += new System.EventHandler(this.rptInvoiceBalance_Load);
            ((System.ComponentModel.ISupportInitialize)(this.InvoiceBalanceSheetPrintBindingSource)).EndInit();
            this.tslblBar1.ResumeLayout(false);
            this.tslblBar1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStrip tslblBar1;
        private System.Windows.Forms.ToolStripLabel tslblOrderNum;
        private System.Windows.Forms.ToolStripTextBox tstxtOrderNum;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.BindingSource InvoiceBalanceSheetPrintBindingSource;
        private Microsoft.Reporting.WinForms.ReportViewer rptvInvoiceBalance;

    }
}