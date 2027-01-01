namespace ChMME
{
    partial class mdiMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mdiMain));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.miEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.orderToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProduction = new System.Windows.Forms.ToolStripMenuItem();
            this.miProduction = new System.Windows.Forms.ToolStripMenuItem();
            this.miCostCalculation = new System.Windows.Forms.ToolStripMenuItem();
            this.invoiceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miInvoice = new System.Windows.Forms.ToolStripMenuItem();
            this.policyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.miPolicy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBilling = new System.Windows.Forms.ToolStripMenuItem();
            this.miExpensePmt = new System.Windows.Forms.ToolStripMenuItem();
            this.miSalaryPmt = new System.Windows.Forms.ToolStripMenuItem();
            this.miReceivePmt = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBalanceSheet = new System.Windows.Forms.ToolStripMenuItem();
            this.miMonthlySalSheet = new System.Windows.Forms.ToolStripMenuItem();
            this.miPaidSalaryBalSheet = new System.Windows.Forms.ToolStripMenuItem();
            this.miInvoiceBalSheet = new System.Windows.Forms.ToolStripMenuItem();
            this.miReceivingBalSheet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.miOrderRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miProductionRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miCostRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miInvoiceRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miReportsSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miExpenseRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miReportsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miMonthlySalRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miPaidSalBalRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miInvoiceBalRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miReceiveRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miCloseAllOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.miReportsSep3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEmployee,
            this.orderToolStripMenuItem,
            this.mnuProduction,
            this.invoiceToolStripMenuItem,
            this.policyToolStripMenuItem,
            this.mnuBilling,
            this.mnuBalanceSheet,
            this.mnuReports,
            this.miCloseAllOpen,
            this.mnuAbout});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(1008, 32);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // mnuEmployee
            // 
            this.mnuEmployee.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miEmployee});
            this.mnuEmployee.Image = global::ChMME.Properties.Resources.employee;
            this.mnuEmployee.Name = "mnuEmployee";
            this.mnuEmployee.Size = new System.Drawing.Size(101, 28);
            this.mnuEmployee.Text = "&Employee";
            // 
            // miEmployee
            // 
            this.miEmployee.Name = "miEmployee";
            this.miEmployee.Size = new System.Drawing.Size(146, 22);
            this.miEmployee.Text = "&Registration";
            this.miEmployee.Click += new System.EventHandler(this.miEmployee_Click);
            // 
            // orderToolStripMenuItem
            // 
            this.orderToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOrder});
            this.orderToolStripMenuItem.Image = global::ChMME.Properties.Resources.order;
            this.orderToolStripMenuItem.Name = "orderToolStripMenuItem";
            this.orderToolStripMenuItem.Size = new System.Drawing.Size(79, 28);
            this.orderToolStripMenuItem.Text = "&Order";
            // 
            // miOrder
            // 
            this.miOrder.Name = "miOrder";
            this.miOrder.Size = new System.Drawing.Size(163, 22);
            this.miOrder.Text = "&Place an Order";
            this.miOrder.Click += new System.EventHandler(this.miOrder_Click);
            // 
            // mnuProduction
            // 
            this.mnuProduction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miProduction,
            this.miCostCalculation});
            this.mnuProduction.Image = global::ChMME.Properties.Resources.product;
            this.mnuProduction.Name = "mnuProduction";
            this.mnuProduction.Size = new System.Drawing.Size(107, 28);
            this.mnuProduction.Text = "&Production";
            // 
            // miProduction
            // 
            this.miProduction.Name = "miProduction";
            this.miProduction.Size = new System.Drawing.Size(185, 22);
            this.miProduction.Text = "&Record Production";
            this.miProduction.Click += new System.EventHandler(this.miProduction_Click);
            // 
            // miCostCalculation
            // 
            this.miCostCalculation.Name = "miCostCalculation";
            this.miCostCalculation.Size = new System.Drawing.Size(185, 22);
            this.miCostCalculation.Text = "&Production Cost";
            this.miCostCalculation.Click += new System.EventHandler(this.miCostCalculation_Click);
            // 
            // invoiceToolStripMenuItem
            // 
            this.invoiceToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miInvoice});
            this.invoiceToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("invoiceToolStripMenuItem.Image")));
            this.invoiceToolStripMenuItem.Name = "invoiceToolStripMenuItem";
            this.invoiceToolStripMenuItem.Size = new System.Drawing.Size(84, 28);
            this.invoiceToolStripMenuItem.Text = "&Invoice";
            // 
            // miInvoice
            // 
            this.miInvoice.Name = "miInvoice";
            this.miInvoice.Size = new System.Drawing.Size(173, 22);
            this.miInvoice.Text = "Generate Invoice";
            this.miInvoice.Click += new System.EventHandler(this.miInvoice_Click);
            // 
            // policyToolStripMenuItem
            // 
            this.policyToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miPolicy});
            this.policyToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("policyToolStripMenuItem.Image")));
            this.policyToolStripMenuItem.Name = "policyToolStripMenuItem";
            this.policyToolStripMenuItem.Size = new System.Drawing.Size(77, 28);
            this.policyToolStripMenuItem.Text = "Policy";
            // 
            // miPolicy
            // 
            this.miPolicy.Name = "miPolicy";
            this.miPolicy.Size = new System.Drawing.Size(201, 22);
            this.miPolicy.Text = "Salary Payment Policy";
            this.miPolicy.Click += new System.EventHandler(this.miPolicy_Click);
            // 
            // mnuBilling
            // 
            this.mnuBilling.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miExpensePmt,
            this.miSalaryPmt,
            this.miReceivePmt});
            this.mnuBilling.Image = global::ChMME.Properties.Resources.bill;
            this.mnuBilling.Name = "mnuBilling";
            this.mnuBilling.Size = new System.Drawing.Size(99, 28);
            this.mnuBilling.Text = "P&ayments";
            // 
            // miExpensePmt
            // 
            this.miExpensePmt.Name = "miExpensePmt";
            this.miExpensePmt.Size = new System.Drawing.Size(177, 22);
            this.miExpensePmt.Text = "&Expense Payment";
            this.miExpensePmt.Click += new System.EventHandler(this.miExpensePmt_Click);
            // 
            // miSalaryPmt
            // 
            this.miSalaryPmt.Name = "miSalaryPmt";
            this.miSalaryPmt.Size = new System.Drawing.Size(177, 22);
            this.miSalaryPmt.Text = "&Salary Payment";
            this.miSalaryPmt.Click += new System.EventHandler(this.miSalaryPmt_Click);
            // 
            // miReceivePmt
            // 
            this.miReceivePmt.Name = "miReceivePmt";
            this.miReceivePmt.Size = new System.Drawing.Size(177, 22);
            this.miReceivePmt.Text = "&Receive Payment";
            this.miReceivePmt.Click += new System.EventHandler(this.miReceivePmt_Click);
            // 
            // mnuBalanceSheet
            // 
            this.mnuBalanceSheet.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miMonthlySalSheet,
            this.miPaidSalaryBalSheet,
            this.miInvoiceBalSheet,
            this.miReceivingBalSheet});
            this.mnuBalanceSheet.Image = global::ChMME.Properties.Resources.balance;
            this.mnuBalanceSheet.Name = "mnuBalanceSheet";
            this.mnuBalanceSheet.Size = new System.Drawing.Size(82, 28);
            this.mnuBalanceSheet.Text = "&Sheets";
            // 
            // miMonthlySalSheet
            // 
            this.miMonthlySalSheet.Name = "miMonthlySalSheet";
            this.miMonthlySalSheet.Size = new System.Drawing.Size(224, 22);
            this.miMonthlySalSheet.Text = "&Monthly Salary Sheet";
            this.miMonthlySalSheet.Click += new System.EventHandler(this.miSalarySheet_Click);
            // 
            // miPaidSalaryBalSheet
            // 
            this.miPaidSalaryBalSheet.Name = "miPaidSalaryBalSheet";
            this.miPaidSalaryBalSheet.Size = new System.Drawing.Size(224, 22);
            this.miPaidSalaryBalSheet.Text = "&Paid Salary Balance Sheet";
            this.miPaidSalaryBalSheet.Click += new System.EventHandler(this.miPaidSalaryBalSheet_Click);
            // 
            // miInvoiceBalSheet
            // 
            this.miInvoiceBalSheet.Name = "miInvoiceBalSheet";
            this.miInvoiceBalSheet.Size = new System.Drawing.Size(224, 22);
            this.miInvoiceBalSheet.Text = "&Invoice Balance Sheet";
            this.miInvoiceBalSheet.Click += new System.EventHandler(this.miInvoiceBalSheet_Click);
            // 
            // miReceivingBalSheet
            // 
            this.miReceivingBalSheet.Name = "miReceivingBalSheet";
            this.miReceivingBalSheet.Size = new System.Drawing.Size(224, 22);
            this.miReceivingBalSheet.Text = "&Receiving Balance Sheet";
            this.miReceivingBalSheet.Click += new System.EventHandler(this.miReceivingBalSheet_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOrderRpt,
            this.miProductionRpt,
            this.miCostRpt,
            this.miInvoiceRpt,
            this.miReportsSep1,
            this.miExpenseRpt,
            this.miReportsSep2,
            this.miMonthlySalRpt,
            this.miPaidSalBalRpt,
            this.miReportsSep3,
            this.miInvoiceBalRpt,
            this.miReceiveRpt});
            this.mnuReports.Image = global::ChMME.Properties.Resources.reports;
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(90, 28);
            this.mnuReports.Text = "&Reports";
            // 
            // miOrderRpt
            // 
            this.miOrderRpt.Name = "miOrderRpt";
            this.miOrderRpt.Size = new System.Drawing.Size(265, 22);
            this.miOrderRpt.Text = "&Order Report";
            this.miOrderRpt.Click += new System.EventHandler(this.miOrderRpt_Click);
            // 
            // miProductionRpt
            // 
            this.miProductionRpt.Name = "miProductionRpt";
            this.miProductionRpt.Size = new System.Drawing.Size(265, 22);
            this.miProductionRpt.Text = "&Production Report";
            this.miProductionRpt.Click += new System.EventHandler(this.miProductionRpt_Click);
            // 
            // miCostRpt
            // 
            this.miCostRpt.Name = "miCostRpt";
            this.miCostRpt.Size = new System.Drawing.Size(265, 22);
            this.miCostRpt.Text = "&Cost Calculation Report";
            this.miCostRpt.Click += new System.EventHandler(this.miCostRpt_Click);
            // 
            // miInvoiceRpt
            // 
            this.miInvoiceRpt.Name = "miInvoiceRpt";
            this.miInvoiceRpt.Size = new System.Drawing.Size(265, 22);
            this.miInvoiceRpt.Text = "&Invoice Report";
            this.miInvoiceRpt.Click += new System.EventHandler(this.miInvoiceRpt_Click);
            // 
            // miReportsSep1
            // 
            this.miReportsSep1.Name = "miReportsSep1";
            this.miReportsSep1.Size = new System.Drawing.Size(262, 6);
            // 
            // miExpenseRpt
            // 
            this.miExpenseRpt.Name = "miExpenseRpt";
            this.miExpenseRpt.Size = new System.Drawing.Size(265, 22);
            this.miExpenseRpt.Text = "&Expense Payment Report";
            this.miExpenseRpt.Click += new System.EventHandler(this.miExpenseRpt_Click);
            // 
            // miReportsSep2
            // 
            this.miReportsSep2.Name = "miReportsSep2";
            this.miReportsSep2.Size = new System.Drawing.Size(262, 6);
            // 
            // miMonthlySalRpt
            // 
            this.miMonthlySalRpt.Name = "miMonthlySalRpt";
            this.miMonthlySalRpt.Size = new System.Drawing.Size(265, 22);
            this.miMonthlySalRpt.Text = "&Monthly Salary Report";
            this.miMonthlySalRpt.Click += new System.EventHandler(this.miMonthlySalRpt_Click);
            // 
            // miPaidSalBalRpt
            // 
            this.miPaidSalBalRpt.Name = "miPaidSalBalRpt";
            this.miPaidSalBalRpt.Size = new System.Drawing.Size(265, 22);
            this.miPaidSalBalRpt.Text = "&Paid Salary Balance Report";
            this.miPaidSalBalRpt.Click += new System.EventHandler(this.miPaidSalBalRpt_Click);
            // 
            // miInvoiceBalRpt
            // 
            this.miInvoiceBalRpt.Name = "miInvoiceBalRpt";
            this.miInvoiceBalRpt.Size = new System.Drawing.Size(265, 22);
            this.miInvoiceBalRpt.Text = "&Invoice Balance Report";
            this.miInvoiceBalRpt.Click += new System.EventHandler(this.miInvoiceBalRpt_Click);
            // 
            // miReceiveRpt
            // 
            this.miReceiveRpt.Name = "miReceiveRpt";
            this.miReceiveRpt.Size = new System.Drawing.Size(265, 22);
            this.miReceiveRpt.Text = "&Receive Payment Balance Report";
            this.miReceiveRpt.Click += new System.EventHandler(this.miReceiveRpt_Click);
            // 
            // miCloseAllOpen
            // 
            this.miCloseAllOpen.Image = global::ChMME.Properties.Resources.Close;
            this.miCloseAllOpen.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.miCloseAllOpen.Name = "miCloseAllOpen";
            this.miCloseAllOpen.Size = new System.Drawing.Size(130, 28);
            this.miCloseAllOpen.Text = "Close All Open";
            this.miCloseAllOpen.Click += new System.EventHandler(this.miCloseAllOpen_Click);
            // 
            // mnuAbout
            // 
            this.mnuAbout.Image = ((System.Drawing.Image)(resources.GetObject("mnuAbout.Image")));
            this.mnuAbout.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.mnuAbout.Size = new System.Drawing.Size(79, 28);
            this.mnuAbout.Text = "About";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 720);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(1008, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // miReportsSep3
            // 
            this.miReportsSep3.Name = "miReportsSep3";
            this.miReportsSep3.Size = new System.Drawing.Size(262, 6);
            // 
            // mdiMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ChMME.Properties.Resources.chMME_Bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1008, 742);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "mdiMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Accounts Information System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.mdiMain_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem mnuEmployee;
        private System.Windows.Forms.ToolStripMenuItem miEmployee;
        private System.Windows.Forms.ToolStripMenuItem mnuProduction;
        private System.Windows.Forms.ToolStripMenuItem mnuBilling;
        private System.Windows.Forms.ToolStripMenuItem miProduction;
        private System.Windows.Forms.ToolStripMenuItem miExpensePmt;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem miCostRpt;
        private System.Windows.Forms.ToolStripMenuItem miProductionRpt;
        private System.Windows.Forms.ToolStripMenuItem miExpenseRpt;
        private System.Windows.Forms.ToolStripMenuItem miCostCalculation;
        private System.Windows.Forms.ToolStripMenuItem miPaidSalBalRpt;
        private System.Windows.Forms.ToolStripMenuItem miSalaryPmt;
        private System.Windows.Forms.ToolStripMenuItem miReceivePmt;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
        private System.Windows.Forms.ToolStripMenuItem orderToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem miOrder;
        private System.Windows.Forms.ToolStripMenuItem invoiceToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem miInvoice;
        private System.Windows.Forms.ToolStripMenuItem policyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem miPolicy;
        private System.Windows.Forms.ToolStripMenuItem miOrderRpt;
        private System.Windows.Forms.ToolStripMenuItem miInvoiceRpt;
        private System.Windows.Forms.ToolStripMenuItem miReceiveRpt;
        private System.Windows.Forms.ToolStripMenuItem mnuBalanceSheet;
        private System.Windows.Forms.ToolStripMenuItem miInvoiceBalSheet;
        private System.Windows.Forms.ToolStripMenuItem miPaidSalaryBalSheet;
        private System.Windows.Forms.ToolStripMenuItem miReceivingBalSheet;
        private System.Windows.Forms.ToolStripMenuItem miMonthlySalSheet;
        private System.Windows.Forms.ToolStripSeparator miReportsSep1;
        private System.Windows.Forms.ToolStripSeparator miReportsSep2;
        private System.Windows.Forms.ToolStripMenuItem miMonthlySalRpt;
        private System.Windows.Forms.ToolStripMenuItem miCloseAllOpen;
        private System.Windows.Forms.ToolStripMenuItem miInvoiceBalRpt;
        private System.Windows.Forms.ToolStripSeparator miReportsSep3;
    }
}



