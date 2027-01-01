namespace ChMME
{
    partial class rptProduction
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptProduction));
            this.vwProductionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsProduction = new ChMME.dsProduction();
            this.tstxtBillCode = new System.Windows.Forms.ToolStripTextBox();
            this.tslblBar = new System.Windows.Forms.ToolStrip();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnBillCode = new System.Windows.Forms.ToolStripLabel();
            this.tscboOperator = new System.Windows.Forms.ToolStripComboBox();
            this.tslblHelper = new System.Windows.Forms.ToolStripLabel();
            this.tscboHelper = new System.Windows.Forms.ToolStripComboBox();
            this.tslblPartyName = new System.Windows.Forms.ToolStripLabel();
            this.tstxtPartyName = new System.Windows.Forms.ToolStripTextBox();
            this.tslblDesign = new System.Windows.Forms.ToolStripLabel();
            this.tstxtDesign = new System.Windows.Forms.ToolStripTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel6 = new System.Windows.Forms.ToolStripLabel();
            this.tstxtFabric = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel8 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel9 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel10 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.rptvProduction = new Microsoft.Reporting.WinForms.ReportViewer();
            this.vwProductionTableAdapter = new ChMME.dsProductionTableAdapters.vwProductionTableAdapter();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.vwProductionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsProduction)).BeginInit();
            this.tslblBar.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // vwProductionBindingSource
            // 
            this.vwProductionBindingSource.DataMember = "vwProduction";
            this.vwProductionBindingSource.DataSource = this.dsProduction;
            // 
            // dsProduction
            // 
            this.dsProduction.DataSetName = "dsProduction";
            this.dsProduction.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tstxtBillCode
            // 
            this.tstxtBillCode.BackColor = System.Drawing.Color.Lavender;
            this.tstxtBillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtBillCode.Name = "tstxtBillCode";
            this.tstxtBillCode.Size = new System.Drawing.Size(150, 23);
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
            this.tscboOperator,
            this.tslblHelper,
            this.tscboHelper,
            this.tslblPartyName,
            this.tstxtPartyName,
            this.tslblDesign,
            this.tstxtDesign});
            this.tslblBar.Location = new System.Drawing.Point(0, 0);
            this.tslblBar.Name = "tslblBar";
            this.tslblBar.Size = new System.Drawing.Size(1255, 36);
            this.tslblBar.TabIndex = 42;
            this.tslblBar.Text = "toolStrip1";
            // 
            // tslblReport
            // 
            this.tslblReport.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblReport.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblReport.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblReport.Name = "tslblReport";
            this.tslblReport.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.tslblReport.Size = new System.Drawing.Size(205, 33);
            this.tslblReport.Text = "Production Report";
            // 
            // tsbtnBillCode
            // 
            this.tsbtnBillCode.Name = "tsbtnBillCode";
            this.tsbtnBillCode.Size = new System.Drawing.Size(60, 33);
            this.tsbtnBillCode.Text = "Operator :";
            // 
            // tscboOperator
            // 
            this.tscboOperator.BackColor = System.Drawing.Color.Lavender;
            this.tscboOperator.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscboOperator.DropDownWidth = 150;
            this.tscboOperator.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.tscboOperator.Name = "tscboOperator";
            this.tscboOperator.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblHelper
            // 
            this.tslblHelper.Name = "tslblHelper";
            this.tslblHelper.Size = new System.Drawing.Size(48, 33);
            this.tslblHelper.Text = "Helper :";
            // 
            // tscboHelper
            // 
            this.tscboHelper.BackColor = System.Drawing.Color.Lavender;
            this.tscboHelper.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscboHelper.DropDownWidth = 150;
            this.tscboHelper.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.tscboHelper.Name = "tscboHelper";
            this.tscboHelper.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblPartyName
            // 
            this.tslblPartyName.BackColor = System.Drawing.Color.Lavender;
            this.tslblPartyName.Name = "tslblPartyName";
            this.tslblPartyName.Size = new System.Drawing.Size(75, 33);
            this.tslblPartyName.Text = "Party Name :";
            // 
            // tstxtPartyName
            // 
            this.tstxtPartyName.BackColor = System.Drawing.Color.Lavender;
            this.tstxtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtPartyName.Name = "tstxtPartyName";
            this.tstxtPartyName.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblDesign
            // 
            this.tslblDesign.BackColor = System.Drawing.Color.Lavender;
            this.tslblDesign.Name = "tslblDesign";
            this.tslblDesign.Size = new System.Drawing.Size(84, 33);
            this.tslblDesign.Text = "Design Name :";
            // 
            // tstxtDesign
            // 
            this.tstxtDesign.BackColor = System.Drawing.Color.Lavender;
            this.tstxtDesign.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtDesign.Name = "tstxtDesign";
            this.tstxtDesign.Size = new System.Drawing.Size(150, 36);
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.Transparent;
            this.toolStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel6,
            this.tstxtFabric,
            this.toolStripLabel7,
            this.toolStripLabel8,
            this.toolStripLabel9,
            this.toolStripLabel10,
            this.tsbtnSearch,
            this.tsbtnPrint});
            this.toolStrip1.Location = new System.Drawing.Point(0, 36);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1255, 44);
            this.toolStrip1.TabIndex = 43;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel6
            // 
            this.toolStripLabel6.BackColor = System.Drawing.Color.Lavender;
            this.toolStripLabel6.Name = "toolStripLabel6";
            this.toolStripLabel6.Size = new System.Drawing.Size(80, 41);
            this.toolStripLabel6.Text = "Fabric Name :";
            // 
            // tstxtFabric
            // 
            this.tstxtFabric.BackColor = System.Drawing.Color.Lavender;
            this.tstxtFabric.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtFabric.Name = "tstxtFabric";
            this.tstxtFabric.Size = new System.Drawing.Size(150, 44);
            // 
            // toolStripLabel7
            // 
            this.toolStripLabel7.Name = "toolStripLabel7";
            this.toolStripLabel7.Size = new System.Drawing.Size(77, 41);
            this.toolStripLabel7.Text = "   From Date :";
            // 
            // toolStripLabel8
            // 
            this.toolStripLabel8.Name = "toolStripLabel8";
            this.toolStripLabel8.Size = new System.Drawing.Size(106, 41);
            this.toolStripLabel8.Text = "                                 ";
            // 
            // toolStripLabel9
            // 
            this.toolStripLabel9.Name = "toolStripLabel9";
            this.toolStripLabel9.Size = new System.Drawing.Size(63, 41);
            this.toolStripLabel9.Text = "   To Date :";
            // 
            // toolStripLabel10
            // 
            this.toolStripLabel10.Name = "toolStripLabel10";
            this.toolStripLabel10.Size = new System.Drawing.Size(124, 41);
            this.toolStripLabel10.Text = "                                       ";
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
            // rptvProduction
            // 
            this.rptvProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsProduction";
            reportDataSource1.Value = this.vwProductionBindingSource;
            this.rptvProduction.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.Report1.rdlc";
            this.rptvProduction.Location = new System.Drawing.Point(0, 80);
            this.rptvProduction.Name = "rptvProduction";
            this.rptvProduction.ShowBackButton = false;
            this.rptvProduction.ShowExportButton = false;
            this.rptvProduction.ShowFindControls = false;
            this.rptvProduction.ShowPrintButton = false;
            this.rptvProduction.ShowRefreshButton = false;
            this.rptvProduction.ShowStopButton = false;
            this.rptvProduction.Size = new System.Drawing.Size(1255, 482);
            this.rptvProduction.TabIndex = 44;
            // 
            // vwProductionTableAdapter
            // 
            this.vwProductionTableAdapter.ClearBeforeFill = true;
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(310, 48);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 47;
            // 
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(479, 48);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 46;
            // 
            // rptProduction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1255, 562);
            this.Controls.Add(this.dtpkrFromDate);
            this.Controls.Add(this.dtpkrToDate);
            this.Controls.Add(this.rptvProduction);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.tslblBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "rptProduction";
            this.Text = "Production";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.rptProduction_FormClosing);
            this.Load += new System.EventHandler(this.rptProduction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwProductionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsProduction)).EndInit();
            this.tslblBar.ResumeLayout(false);
            this.tslblBar.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripTextBox tstxtBillCode;
        private System.Windows.Forms.ToolStrip tslblBar;
        private System.Windows.Forms.ToolStripLabel tslblReport;
        private System.Windows.Forms.ToolStripLabel tsbtnBillCode;
        private System.Windows.Forms.ToolStripComboBox tscboOperator;
        private System.Windows.Forms.ToolStripLabel tslblHelper;
        private System.Windows.Forms.ToolStripComboBox tscboHelper;
        private System.Windows.Forms.ToolStripLabel tslblPartyName;
        private System.Windows.Forms.ToolStripTextBox tstxtPartyName;
        private System.Windows.Forms.ToolStripLabel tslblDesign;
        private System.Windows.Forms.ToolStripTextBox tstxtDesign;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel6;
        private System.Windows.Forms.ToolStripTextBox tstxtFabric;
        private System.Windows.Forms.ToolStripLabel toolStripLabel7;
        private System.Windows.Forms.ToolStripLabel toolStripLabel8;
        private System.Windows.Forms.ToolStripLabel toolStripLabel9;
        private System.Windows.Forms.ToolStripLabel toolStripLabel10;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripButton tsbtnPrint;
        private Microsoft.Reporting.WinForms.ReportViewer rptvProduction;
        private System.Windows.Forms.BindingSource vwProductionBindingSource;
        private dsProduction dsProduction;
        private dsProductionTableAdapters.vwProductionTableAdapter vwProductionTableAdapter;
        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private System.Windows.Forms.DateTimePicker dtpkrToDate;

    }
}