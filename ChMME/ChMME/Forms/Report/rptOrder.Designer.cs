namespace ChMME
{
    partial class rptOrder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptOrder));
            this.vwOrderPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsOrderReport = new ChMME.dsOrderReport();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tslblBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnBillCode = new System.Windows.Forms.ToolStripLabel();
            this.tstxtBillCode = new System.Windows.Forms.ToolStripTextBox();
            this.tslblParty = new System.Windows.Forms.ToolStripLabel();
            this.tstxtParty = new System.Windows.Forms.ToolStripTextBox();
            this.tslblFromDate = new System.Windows.Forms.ToolStripLabel();
            this.tslblToDate = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            this.tsspacer1 = new System.Windows.Forms.ToolStripLabel();
            this.tsspacer2 = new System.Windows.Forms.ToolStripLabel();
            this.rptvOrder = new Microsoft.Reporting.WinForms.ReportViewer();
            this.vwOrderPrintTableAdapter = new ChMME.dsOrderReportTableAdapters.vwOrderPrintTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.vwOrderPrintBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsOrderReport)).BeginInit();
            this.tslblBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // vwOrderPrintBindingSource
            // 
            this.vwOrderPrintBindingSource.DataMember = "vwOrderPrint";
            this.vwOrderPrintBindingSource.DataSource = this.dsOrderReport;
            // 
            // dsOrderReport
            // 
            this.dsOrderReport.DataSetName = "dsOrderReport";
            this.dsOrderReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.tslblReport.Size = new System.Drawing.Size(155, 41);
            this.tslblReport.Text = "Order Report";
            // 
            // tslblBar
            // 
            this.tslblBar.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tsbtnBillCode,
            this.tstxtBillCode,
            this.tslblParty,
            this.tstxtParty,
            this.tslblFromDate,
            this.tslblToDate,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar.Location = new System.Drawing.Point(0, 0);
            this.tslblBar.Name = "tslblBar";
            this.tslblBar.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar.TabIndex = 41;
            this.tslblBar.Text = "toolStrip1";
            // 
            // tsbtnBillCode
            // 
            this.tsbtnBillCode.Name = "tsbtnBillCode";
            this.tsbtnBillCode.Size = new System.Drawing.Size(53, 41);
            this.tsbtnBillCode.Text = "Order # :";
            // 
            // tstxtBillCode
            // 
            this.tstxtBillCode.BackColor = System.Drawing.Color.Lavender;
            this.tstxtBillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtBillCode.Name = "tstxtBillCode";
            this.tstxtBillCode.Size = new System.Drawing.Size(150, 44);
            // 
            // tslblParty
            // 
            this.tslblParty.Name = "tslblParty";
            this.tslblParty.Size = new System.Drawing.Size(75, 41);
            this.tslblParty.Text = "Party Name :";
            // 
            // tstxtParty
            // 
            this.tstxtParty.BackColor = System.Drawing.Color.Lavender;
            this.tstxtParty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtParty.Name = "tstxtParty";
            this.tstxtParty.Size = new System.Drawing.Size(150, 44);
            // 
            // tslblFromDate
            // 
            this.tslblFromDate.Name = "tslblFromDate";
            this.tslblFromDate.Size = new System.Drawing.Size(77, 41);
            this.tslblFromDate.Text = "   From Date :";
            // 
            // tslblToDate
            // 
            this.tslblToDate.Name = "tslblToDate";
            this.tslblToDate.Size = new System.Drawing.Size(63, 41);
            this.tslblToDate.Text = "   To Date :";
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
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(516, 11);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 45;
            // 
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(684, 10);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 43;
            // 
            // tsspacer1
            // 
            this.tsspacer1.Name = "tsspacer1";
            this.tsspacer1.Size = new System.Drawing.Size(106, 41);
            this.tsspacer1.Text = "                                 ";
            // 
            // tsspacer2
            // 
            this.tsspacer2.Name = "tsspacer2";
            this.tsspacer2.Size = new System.Drawing.Size(124, 15);
            this.tsspacer2.Text = "                                       ";
            // 
            // rptvOrder
            // 
            this.rptvOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsOrderReport";
            reportDataSource1.Value = this.vwOrderPrintBindingSource;
            this.rptvOrder.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvOrder.LocalReport.ReportEmbeddedResource = "ChMME.Reports.rptOrder.rdlc";
            this.rptvOrder.Location = new System.Drawing.Point(0, 44);
            this.rptvOrder.Name = "rptvOrder";
            this.rptvOrder.ShowBackButton = false;
            this.rptvOrder.ShowExportButton = false;
            this.rptvOrder.ShowFindControls = false;
            this.rptvOrder.ShowPrintButton = false;
            this.rptvOrder.ShowRefreshButton = false;
            this.rptvOrder.ShowStopButton = false;
            this.rptvOrder.Size = new System.Drawing.Size(1008, 518);
            this.rptvOrder.TabIndex = 46;
            // 
            // vwOrderPrintTableAdapter
            // 
            this.vwOrderPrintTableAdapter.ClearBeforeFill = true;
            // 
            // rptOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 562);
            this.Controls.Add(this.rptvOrder);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.tslblBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "rptOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.rptOrder_FormClosing);
            this.Load += new System.EventHandler(this.rptOrder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwOrderPrintBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsOrderReport)).EndInit();
            this.tslblBar.ResumeLayout(false);
            this.tslblBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStrip tslblBar;
        private System.Windows.Forms.ToolStripLabel tslblParty;
        private System.Windows.Forms.ToolStripTextBox tstxtParty;
        private System.Windows.Forms.ToolStripLabel tslblFromDate;
        private System.Windows.Forms.ToolStripLabel tslblToDate;
        private System.Windows.Forms.ToolStripLabel tsspacer1;
        private System.Windows.Forms.DateTimePicker dtpkrToDate;
        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private System.Windows.Forms.ToolStripLabel tsspacer2;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tsbtnBillCode;
        private System.Windows.Forms.ToolStripTextBox tstxtBillCode;
        private Microsoft.Reporting.WinForms.ReportViewer rptvOrder;
        private dsOrderReport dsOrderReport;
        private System.Windows.Forms.BindingSource vwOrderPrintBindingSource;
        private dsOrderReportTableAdapters.vwOrderPrintTableAdapter vwOrderPrintTableAdapter;/*
        private dsBilling dsBilling;
        private dsBillingTableAdapters.vwBillingTableAdapter vwBillingTableAdapter;
        private System.Windows.Forms.BindingSource vwProductionBindingSource;
        private dsProduction dsProduction;
        private dsProductionTableAdapters.vwProductionTableAdapter vwProductionTableAdapter;*/
    }
}