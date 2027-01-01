namespace ChMME
{
    partial class rptCostCal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rptCostCal));
            this.vwCostCalculationPrintBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsCostCalculationReport = new ChMME.dsCostCalculationReport();
            this.rptvProduction = new Microsoft.Reporting.WinForms.ReportViewer();
            this.tslblBar2 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel7 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel9 = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tsbtnPrint = new System.Windows.Forms.ToolStripButton();
            this.tslblBar1 = new System.Windows.Forms.ToolStrip();
            this.tslblReport = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnMachineNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtMachineNum = new System.Windows.Forms.ToolStripTextBox();
            this.tslblShift = new System.Windows.Forms.ToolStripLabel();
            this.tscboShift = new System.Windows.Forms.ToolStripComboBox();
            this.tslblDesignNum = new System.Windows.Forms.ToolStripLabel();
            this.tstxtDesignNum = new System.Windows.Forms.ToolStripTextBox();
            this.dtpkrFromDate = new System.Windows.Forms.DateTimePicker();
            this.dtpkrToDate = new System.Windows.Forms.DateTimePicker();
            this.vwCostCalculationPrintTableAdapter = new ChMME.dsCostCalculationReportTableAdapters.vwCostCalculationPrintTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.vwCostCalculationPrintBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCostCalculationReport)).BeginInit();
            this.tslblBar2.SuspendLayout();
            this.tslblBar1.SuspendLayout();
            this.SuspendLayout();
            // 
            // vwCostCalculationPrintBindingSource
            // 
            this.vwCostCalculationPrintBindingSource.DataMember = "vwCostCalculationPrint";
            this.vwCostCalculationPrintBindingSource.DataSource = this.dsCostCalculationReport;
            // 
            // dsCostCalculationReport
            // 
            this.dsCostCalculationReport.DataSetName = "dsCostCalculationReport";
            this.dsCostCalculationReport.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // rptvProduction
            // 
            this.rptvProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            reportDataSource1.Name = "dsCostCalculationReport";
            reportDataSource1.Value = this.vwCostCalculationPrintBindingSource;
            this.rptvProduction.LocalReport.DataSources.Add(reportDataSource1);
            this.rptvProduction.LocalReport.ReportEmbeddedResource = "ChMME.rptCostCalcution.rdlc";
            this.rptvProduction.Location = new System.Drawing.Point(0, 80);
            this.rptvProduction.Name = "rptvProduction";
            this.rptvProduction.ShowBackButton = false;
            this.rptvProduction.ShowExportButton = false;
            this.rptvProduction.ShowFindControls = false;
            this.rptvProduction.ShowPrintButton = false;
            this.rptvProduction.ShowRefreshButton = false;
            this.rptvProduction.ShowStopButton = false;
            this.rptvProduction.Size = new System.Drawing.Size(1008, 622);
            this.rptvProduction.TabIndex = 47;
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
            this.tslblBar2.TabIndex = 46;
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
            this.tstxtMachineNum,
            this.tslblShift,
            this.tscboShift,
            this.tslblDesignNum,
            this.tstxtDesignNum});
            this.tslblBar1.Location = new System.Drawing.Point(0, 0);
            this.tslblBar1.Name = "tslblBar1";
            this.tslblBar1.Size = new System.Drawing.Size(1008, 36);
            this.tslblBar1.TabIndex = 45;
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
            this.tsbtnMachineNum.Size = new System.Drawing.Size(69, 33);
            this.tsbtnMachineNum.Text = "Machine # :";
            // 
            // tstxtMachineNum
            // 
            this.tstxtMachineNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtMachineNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtMachineNum.Name = "tstxtMachineNum";
            this.tstxtMachineNum.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblShift
            // 
            this.tslblShift.Name = "tslblShift";
            this.tslblShift.Size = new System.Drawing.Size(37, 33);
            this.tslblShift.Text = "Shift :";
            // 
            // tscboShift
            // 
            this.tscboShift.BackColor = System.Drawing.Color.Lavender;
            this.tscboShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tscboShift.DropDownWidth = 150;
            this.tscboShift.FlatStyle = System.Windows.Forms.FlatStyle.Standard;
            this.tscboShift.Items.AddRange(new object[] {
            "[All]",
            "Day",
            "Night"});
            this.tscboShift.Name = "tscboShift";
            this.tscboShift.Size = new System.Drawing.Size(150, 36);
            // 
            // tslblDesignNum
            // 
            this.tslblDesignNum.BackColor = System.Drawing.Color.Lavender;
            this.tslblDesignNum.Name = "tslblDesignNum";
            this.tslblDesignNum.Size = new System.Drawing.Size(59, 33);
            this.tslblDesignNum.Text = "Design # :";
            // 
            // tstxtDesignNum
            // 
            this.tstxtDesignNum.BackColor = System.Drawing.Color.Lavender;
            this.tstxtDesignNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tstxtDesignNum.Name = "tstxtDesignNum";
            this.tstxtDesignNum.Size = new System.Drawing.Size(200, 36);
            // 
            // dtpkrFromDate
            // 
            this.dtpkrFromDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrFromDate.Location = new System.Drawing.Point(75, 36);
            this.dtpkrFromDate.Name = "dtpkrFromDate";
            this.dtpkrFromDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrFromDate.TabIndex = 49;
            // 
            // dtpkrToDate
            // 
            this.dtpkrToDate.CustomFormat = "MMM dd, yyyy";
            this.dtpkrToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpkrToDate.Location = new System.Drawing.Point(243, 36);
            this.dtpkrToDate.Name = "dtpkrToDate";
            this.dtpkrToDate.Size = new System.Drawing.Size(105, 20);
            this.dtpkrToDate.TabIndex = 48;
            // 
            // vwCostCalculationPrintTableAdapter
            // 
            this.vwCostCalculationPrintTableAdapter.ClearBeforeFill = true;
            // 
            // rptCostCal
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
            this.Name = "rptCostCal";
            this.Text = "Cost Calculation";
            this.Load += new System.EventHandler(this.rptCostCal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vwCostCalculationPrintBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsCostCalculationReport)).EndInit();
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
        private System.Windows.Forms.ToolStripTextBox tstxtMachineNum;
        private System.Windows.Forms.ToolStripLabel tslblShift;
        private System.Windows.Forms.ToolStripComboBox tscboShift;
        private System.Windows.Forms.ToolStripLabel tslblDesignNum;
        private System.Windows.Forms.ToolStripTextBox tstxtDesignNum;
        private System.Windows.Forms.DateTimePicker dtpkrFromDate;
        private System.Windows.Forms.DateTimePicker dtpkrToDate;
        private System.Windows.Forms.BindingSource vwCostCalculationPrintBindingSource;
        private dsCostCalculationReport dsCostCalculationReport;
        private dsCostCalculationReportTableAdapters.vwCostCalculationPrintTableAdapter vwCostCalculationPrintTableAdapter;
    }
}