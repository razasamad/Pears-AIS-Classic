namespace ChMME
{
    partial class rptBilling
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptBilling));
            this.vwBillingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsBilling = new ChMME.dsBilling();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tslblBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnBillCode = new System.Windows.Forms.ToolStripLabel();
            this.tstxtBillCode = new System.Windows.Forms.ToolStripTextBox();
            this.tslblParty = new System.Windows.Forms.ToolStripLabel();
            this.tstxtParty = new System.Windows.Forms.ToolStripTextBox();
            this.tslblFromDate = new System.Windows.Forms.ToolStripLabel();
            this.tsspacer1 = new System.Windows.Forms.ToolStripLabel();
            this.tslblToDate = new System.Windows.Forms.ToolStripLabel();
            this.tsspacer2 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.rptvBilling = new Microsoft.Reporting.WinForms.ReportViewer();
            this.vwBillingTableAdapter = new ChMME.dsBillingTableAdapters.vwBillingTableAdapter();
            this.dsProduction = new ChMME.dsProduction();
            this.vwProductionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vwProductionTableAdapter = new ChMME.dsProductionTableAdapters.vwProductionTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.vwBillingBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsBilling)).BeginInit();
            this.tslblBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsProduction)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductionBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // vwBillingBindingSource
            // 
            this.vwBillingBindingSource.DataMember = "vwBilling";
            this.vwBillingBindingSource.DataSource = this.dsBilling;
            // 
            // dsBilling
            // 
            this.dsBilling.DataSetName = "dsBilling";
            this.dsBilling.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            this.tslblReport.Size = new System.Drawing.Size(162, 41);
            this.tslblReport.Text = "Billing Report";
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
            this.tsspacer1,
            this.tslblToDate,
            this.tsspacer2,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.tslblBar.Location = new System.Drawing.Point(0, 0);
            this.tslblBar.Name = "tslblBar";
            this.tslblBar.Size = new System.Drawing.Size(961, 44);
            this.tslblBar.TabIndex = 41;
            this.tslblBar.Text = "toolStrip1";
            // 
            // tsbtnBillCode
            // 
            this.tsbtnBillCode.Name = "tsbtnBillCode";
            this.tsbtnBillCode.Size = new System.Drawing.Size(60, 41);
            this.tsbtnBillCode.Text = "Bill Code :";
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
            // tsspacer1
            // 
            this.tsspacer1.Name = "tsspacer1";
            this.tsspacer1.Size = new System.Drawing.Size(106, 41);
            this.tsspacer1.Text = "                                 ";
            // 
            // tslblToDate
            // 
            this.tslblToDate.Name = "tslblToDate";
            this.tslblToDate.Size = new System.Drawing.Size(63, 41);
            this.tslblToDate.Text = "   To Date :";
            // 
            // tsspacer2
            // 
            this.tsspacer2.Name = "tsspacer2";
            this.tsspacer2.Size = new System.Drawing.Size(124, 15);
            this.tsspacer2.Text = "                                       ";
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
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(688, 12);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 43;
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(519, 12);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 45;
            // 
            // rptvBilling
            // 
            this.rptvBilling.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsBilling";
            reportDataSource1.Value = this.vwBillingBindingSource;
            this.rptvBilling.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvBilling.LocalReport.ReportEmbeddedResource = "ChMME.rptBilling.rdlc";
            this.rptvBilling.Location = new System.Drawing.Point(0, 44);
            this.rptvBilling.Name = "rptvBilling";
            this.rptvBilling.ShowBackButton = false;
            this.rptvBilling.ShowExportButton = false;
            this.rptvBilling.ShowFindControls = false;
            this.rptvBilling.ShowPrintButton = false;
            this.rptvBilling.ShowRefreshButton = false;
            this.rptvBilling.ShowStopButton = false;
            this.rptvBilling.Size = new System.Drawing.Size(961, 518);
            this.rptvBilling.TabIndex = 46;
            // 
            // vwBillingTableAdapter
            // 
            this.vwBillingTableAdapter.ClearBeforeFill = true;
            // 
            // dsProduction
            // 
            this.dsProduction.DataSetName = "dsProduction";
            this.dsProduction.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // vwProductionBindingSource
            // 
            this.vwProductionBindingSource.DataMember = "vwProduction";
            this.vwProductionBindingSource.DataSource = this.dsProduction;
            // 
            // vwProductionTableAdapter
            // 
            this.vwProductionTableAdapter.ClearBeforeFill = true;
            // 
            // rptBilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(961, 562);
            this.Controls.Add(this.rptvBilling);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.dtpkrToDate);
            this.Controls.Add(this.tslblBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "rptBilling";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Billing Report";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.rptBilling_FormClosing);
            this.Load += new System.EventHandler(this.rptBilling_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwBillingBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsBilling)).EndInit();
            this.tslblBar.ResumeLayout(false);
            this.tslblBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dsProduction)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductionBindingSource)).EndInit();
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
        private Microsoft.Reporting.WinForms.ReportViewer rptvBilling;
        private System.Windows.Forms.BindingSource vwBillingBindingSource;
        private dsBilling dsBilling;
        private dsBillingTableAdapters.vwBillingTableAdapter vwBillingTableAdapter;
        private System.Windows.Forms.BindingSource vwProductionBindingSource;
        private dsProduction dsProduction;
        private dsProductionTableAdapters.vwProductionTableAdapter vwProductionTableAdapter;
    }
}