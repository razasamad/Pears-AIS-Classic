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
            this.mnuProduction = new System.Windows.Forms.ToolStripMenuItem();
            this.miProduction = new System.Windows.Forms.ToolStripMenuItem();
            this.miCostCalculation = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBilling = new System.Windows.Forms.ToolStripMenuItem();
            this.miBilling = new System.Windows.Forms.ToolStripMenuItem();
            this.miExpense = new System.Windows.Forms.ToolStripMenuItem();
            this.miSalary = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.miProductionRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miBillingRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miExpenseRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miSalaryRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.White;
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEmployee,
            this.mnuProduction,
            this.mnuBilling,
            this.mnuReports,
            this.mnuAbout});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(1344, 25);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // mnuEmployee
            // 
            this.mnuEmployee.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miEmployee});
            this.mnuEmployee.Image = global::ChMME.Properties.Resources.employee;
            this.mnuEmployee.Name = "mnuEmployee";
            this.mnuEmployee.Size = new System.Drawing.Size(93, 21);
            this.mnuEmployee.Text = "&Employee";
            // 
            // miEmployee
            // 
            this.miEmployee.Name = "miEmployee";
            this.miEmployee.Size = new System.Drawing.Size(146, 22);
            this.miEmployee.Text = "&Registration";
            this.miEmployee.Click += new System.EventHandler(this.miEmployee_Click);
            // 
            // mnuProduction
            // 
            this.mnuProduction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miProduction,
            this.miCostCalculation});
            this.mnuProduction.Image = global::ChMME.Properties.Resources.product;
            this.mnuProduction.Name = "mnuProduction";
            this.mnuProduction.Size = new System.Drawing.Size(99, 21);
            this.mnuProduction.Text = "&Production";
            // 
            // miProduction
            // 
            this.miProduction.Name = "miProduction";
            this.miProduction.Size = new System.Drawing.Size(185, 22);
            this.miProduction.Text = "&Production Record";
            this.miProduction.Click += new System.EventHandler(this.miProduction_Click);
            // 
            // miCostCalculation
            // 
            this.miCostCalculation.Name = "miCostCalculation";
            this.miCostCalculation.Size = new System.Drawing.Size(185, 22);
            this.miCostCalculation.Text = "Cost Calculation";
            this.miCostCalculation.Click += new System.EventHandler(this.miCostCalculation_Click);
            // 
            // mnuBilling
            // 
            this.mnuBilling.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miBilling,
            this.miExpense,
            this.miSalary});
            this.mnuBilling.Image = global::ChMME.Properties.Resources.bill;
            this.mnuBilling.Name = "mnuBilling";
            this.mnuBilling.Size = new System.Drawing.Size(88, 21);
            this.mnuBilling.Text = "&Accounts";
            // 
            // miBilling
            // 
            this.miBilling.Name = "miBilling";
            this.miBilling.Size = new System.Drawing.Size(125, 22);
            this.miBilling.Text = "&Party Bill";
            this.miBilling.Click += new System.EventHandler(this.miBilling_Click);
            // 
            // miExpense
            // 
            this.miExpense.Name = "miExpense";
            this.miExpense.Size = new System.Drawing.Size(125, 22);
            this.miExpense.Text = "&Expense";
            this.miExpense.Click += new System.EventHandler(this.miExpense_Click);
            // 
            // miSalary
            // 
            this.miSalary.Name = "miSalary";
            this.miSalary.Size = new System.Drawing.Size(125, 22);
            this.miSalary.Text = "&Salary";
            this.miSalary.Click += new System.EventHandler(this.miSalary_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miProductionRpt,
            this.miBillingRpt,
            this.miExpenseRpt,
            this.miSalaryRpt});
            this.mnuReports.Image = global::ChMME.Properties.Resources.reports;
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(82, 21);
            this.mnuReports.Text = "&Reports";
            // 
            // miProductionRpt
            // 
            this.miProductionRpt.Name = "miProductionRpt";
            this.miProductionRpt.Size = new System.Drawing.Size(183, 22);
            this.miProductionRpt.Text = "&Production Report";
            this.miProductionRpt.Click += new System.EventHandler(this.miProductionRpt_Click);
            // 
            // miBillingRpt
            // 
            this.miBillingRpt.Name = "miBillingRpt";
            this.miBillingRpt.Size = new System.Drawing.Size(183, 22);
            this.miBillingRpt.Text = "&Billing Report";
            this.miBillingRpt.Click += new System.EventHandler(this.miBillingRpt_Click);
            // 
            // miExpenseRpt
            // 
            this.miExpenseRpt.Name = "miExpenseRpt";
            this.miExpenseRpt.Size = new System.Drawing.Size(183, 22);
            this.miExpenseRpt.Text = "&Expense Report";
            this.miExpenseRpt.Click += new System.EventHandler(this.miExpenseRpt_Click);
            // 
            // miSalaryRpt
            // 
            this.miSalaryRpt.Name = "miSalaryRpt";
            this.miSalaryRpt.Size = new System.Drawing.Size(183, 22);
            this.miSalaryRpt.Text = "&Salary Report";
            this.miSalaryRpt.Click += new System.EventHandler(this.miSalaryRpt_Click);
            // 
            // mnuAbout
            // 
            this.mnuAbout.Name = "mnuAbout";
            this.mnuAbout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.mnuAbout.Size = new System.Drawing.Size(55, 21);
            this.mnuAbout.Text = "About";
            this.mnuAbout.Click += new System.EventHandler(this.mnuAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 728);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(1344, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(39, 17);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // mdiMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ChMME.Properties.Resources.chMME_Bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1344, 750);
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
        private System.Windows.Forms.ToolStripMenuItem miBilling;
        private System.Windows.Forms.ToolStripMenuItem mnuReports;
        private System.Windows.Forms.ToolStripMenuItem miBillingRpt;
        private System.Windows.Forms.ToolStripMenuItem miProductionRpt;
        private System.Windows.Forms.ToolStripMenuItem miExpenseRpt;
        private System.Windows.Forms.ToolStripMenuItem miCostCalculation;
        private System.Windows.Forms.ToolStripMenuItem miSalaryRpt;
        private System.Windows.Forms.ToolStripMenuItem miExpense;
        private System.Windows.Forms.ToolStripMenuItem miSalary;
        private System.Windows.Forms.ToolStripMenuItem mnuAbout;
    }
}



