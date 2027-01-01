namespace ChMME
{
    partial class rptInvoice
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptInvoice));
            this.vwInvoicePrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsInvoiceReport = new ChMME.dsInvoiceReport();
            this.rptvProduction = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tslblBar2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel9 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.tslblBar1 = new System.Windows.Forms.ToolStrip();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnMachineNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtOrderNum = new System.Windows.Forms.ToolStripTextBox();
            this.tslblShift = new System.Windows.Forms.ToolStripLabel();
            this.tstxtParty = new System.Windows.Forms.ToolStripTextBox();
            this.tslblDesignNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtInvoiceNum = new System.Windows.Forms.ToolStripTextBox();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            this.vwInvoicePrintTableAdapter = new ChMME.dsInvoiceReportTableAdapters.vwInvoicePrintTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.vwInvoicePrintBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsInvoiceReport)).BeginInit();
            this.tslblBar2.SuspendLayout();
            this.tslblBar1.SuspendLayout();
            this.SuspendLayout();
            // 
            // vwInvoicePrintBindingSource
            // 
            this.vwInvoicePrintBindingSource.DataMember = "vwInvoicePrint";
            this.vwInvoicePrintBindingSource.DataSource = this.dsInvoiceReport;
            // 
            // dsInvoiceReport
            // 
            this.dsInvoiceReport.DataSetName = "dsInvoiceReport";
            this.dsInvoiceReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rptvProduction
            // 
            this.rptvProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsInvoiceReport";
            reportDataSource1.Value = this.vwInvoicePrintBindingSource;
            this.rptvProduction.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptInvoice.rdlc";
            this.rptvProduction.Location = new System.Drawing.Point(0, 80);
            this.rptvProduction.Name = "rptvProduction";
            this.rptvProduction.ShowBackButton = false;
            this.rptvProduction.ShowExportButton = false;
            this.rptvProduction.ShowFindControls = false;
            this.rptvProduction.ShowPrintButton = false;
            this.rptvProduction.ShowRefreshButton = false;
            this.rptvProduction.ShowStopButton = false;
            this.rptvProduction.Size = new System.Drawing.Size(1008, 622);
            this.rptvProduction.TabIndex = 50;
            // 
            // tslblBar2
            // 
            this.tslblBar2.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar2.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel7,
            this.toolStripLabel9,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar2.Location = new System.Drawing.Point(0, 36);
            this.tslblBar2.Name = "tslblBar2";
            this.tslblBar2.Size = new System.Drawing.Size(1008, 44);
            this.tslblBar2.TabIndex = 49;
            this.tslblBar2.Text = "toolStrip1";
            // 
            // toolStripLabel7
            // 
            this.toolStripLabel7.Name = "toolStripLabel7";
            this.toolStripLabel7.Size = new System.Drawing.Size(68, 41);
            this.toolStripLabel7.Text = "From Date :";
            // 
            // toolStripLabel9
            // 
            this.toolStripLabel9.Name = "toolStripLabel9";
            this.toolStripLabel9.Size = new System.Drawing.Size(63, 41);
            this.toolStripLabel9.Text = "   To Date :";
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
            // tslblBar1
            // 
            this.tslblBar1.BackColor = System.Drawing.Color.Transparent;
            this.tslblBar1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tslblBar1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tslblBar1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tslblBar1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblReport,
            this.tsbtnMachineNum,
            this.tstxtOrderNum,
            this.tslblShift,
            this.tstxtParty,
            this.tslblDesignNum,
            this.tstxtInvoiceNum});
            this.tslblBar1.Location = new System.Drawing.Point(0, 0);
            this.tslblBar1.Name = "tslblBar1";
            this.tslblBar1.Size = new System.Drawing.Size(1008, 36);
            this.tslblBar1.TabIndex = 48;
            this.tslblBar1.Text = "toolStrip1";
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(257, 33);
            this.tslblReport.Text = "Cost Calculation Report";
            // 
            // tsbtnMachineNum
            // 
            this.tsbtnMachineNum.Name = "tsbtnMachineNum";
            this.tsbtnMachineNum.Size = new System.Drawing.Size(53, 33);
            this.tsbtnMachineNum.Text = "Order # :";
            // 
            // tstxtOrderNum
            // 
            this.tstxtOrderNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtOrderNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtOrderNum.Name = "tstxtOrderNum";
            this.tstxtOrderNum.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblShift
            // 
            this.tslblShift.Name = "tslblShift";
            this.tslblShift.Size = new System.Drawing.Size(75, 33);
            this.tslblShift.Text = "Party Name :";
            // 
            // tstxtParty
            // 
            this.tstxtParty.BackColor = System.Drawing.Color.Lavender;
            this.tstxtParty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtParty.Name = "tstxtParty";
            this.tstxtParty.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblDesignNum
            // 
            this.tslblDesignNum.BackColor = System.Drawing.Color.Lavender;
            this.tslblDesignNum.Name = "tslblDesignNum";
            this.tslblDesignNum.Size = new System.Drawing.Size(61, 33);
            this.tslblDesignNum.Text = "Invoice # :";
            // 
            // tstxtInvoiceNum
            // 
            this.tstxtInvoiceNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtInvoiceNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtInvoiceNum.Name = "tstxtInvoiceNum";
            this.tstxtInvoiceNum.Size = new System.Drawing.Size(200, 36);
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(53, 36);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 52;
            // 
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(221, 36);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 51;
            // 
            // vwInvoicePrintTableAdapter
            // 
            this.vwInvoicePrintTableAdapter.ClearBeforeFill = true;
            // 
            // rptInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.dtpkrToDate);
            this.Controls.Add(this.rptvProduction);
            this.Controls.Add(this.tslblBar2);
            this.Controls.Add(this.tslblBar1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "rptInvoice";
            this.Text = "Invoice Report";
            this.Load += new System.EventHandler(this.rptInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwInvoicePrintBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsInvoiceReport)).EndInit();
            this.tslblBar2.ResumeLayout(false);
            this.tslblBar2.PerformLayout();
            this.tslblBar1.ResumeLayout(false);
            this.tslblBar1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rptvProduction;
        private System.Windows.Forms.ToolStrip tslblBar2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private System.Windows.Forms.ToolStripLabel toolStripLabel9;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private System.Windows.Forms.ToolStrip tslblBar1;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStripLabel tsbtnMachineNum;
        private System.Windows.Forms.ToolStripTextBox tstxtOrderNum;
        private System.Windows.Forms.ToolStripLabel tslblShift;
        private System.Windows.Forms.ToolStripLabel tslblDesignNum;
        private System.Windows.Forms.ToolStripTextBox tstxtInvoiceNum;
        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private System.Windows.Forms.DateTimePicker dtpkrToDate;
        private System.Windows.Forms.BindingSource vwInvoicePrintBindingSource;
        private dsInvoiceReport dsInvoiceReport;
        private dsInvoiceReportTableAdapters.vwInvoicePrintTableAdapter vwInvoicePrintTableAdapter;
        private System.Windows.Forms.ToolStripTextBox tstxtParty;
    }
}