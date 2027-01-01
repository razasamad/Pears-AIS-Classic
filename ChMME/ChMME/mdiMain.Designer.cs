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
            this.mnuBilling = new System.Windows.Forms.ToolStripMenuItem();
            this.miBilling = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReports = new System.Windows.Forms.ToolStripMenuItem();
            this.miBillingRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miProductionRpt = new System.Windows.Forms.ToolStripMenuItem();
            this.miExpenseRpt = new System.Windows.Forms.ToolStripMenuItem();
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
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEmployee,
            this.mnuProduction,
            this.mnuBilling,
            this.mnuReports});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1008, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // mnuEmployee
            // 
            this.mnuEmployee.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miEmployee});
            this.mnuEmployee.Image = global::ChMME.Properties.Resources.employee;
            this.mnuEmployee.Name = "mnuEmployee";
            this.mnuEmployee.Size = new System.Drawing.Size(87, 20);
            this.mnuEmployee.Text = "&Employee";
            // 
            // miEmployee
            // 
            this.miEmployee.Name = "miEmployee";
            this.miEmployee.Size = new System.Drawing.Size(179, 22);
            this.miEmployee.Text = "Employee Accounts";
            this.miEmployee.Click += new System.EventHandler(this.miEmployee_Click);
            // 
            // mnuProduction
            // 
            this.mnuProduction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miProduction});
            this.mnuProduction.Image = global::ChMME.Properties.Resources.product;
            this.mnuProduction.Name = "mnuProduction";
            this.mnuProduction.Size = new System.Drawing.Size(94, 20);
            this.mnuProduction.Text = "&Production";
            // 
            // miProduction
            // 
            this.miProduction.Name = "miProduction";
            this.miProduction.Size = new System.Drawing.Size(186, 22);
            this.miProduction.Text = "Production Accounts";
            this.miProduction.Click += new System.EventHandler(this.miProduction_Click);
            // 
            // mnuBilling
            // 
            this.mnuBilling.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miBilling});
            this.mnuBilling.Image = global::ChMME.Properties.Resources.bill;
            this.mnuBilling.Name = "mnuBilling";
            this.mnuBilling.Size = new System.Drawing.Size(68, 20);
            this.mnuBilling.Text = "&Billing";
            // 
            // miBilling
            // 
            this.miBilling.Name = "miBilling";
            this.miBilling.Size = new System.Drawing.Size(160, 22);
            this.miBilling.Text = "Billing Accounts";
            this.miBilling.Click += new System.EventHandler(this.miBilling_Click);
            // 
            // mnuReports
            // 
            this.mnuReports.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miBillingRpt,
            this.miProductionRpt,
            this.miExpenseRpt});
            this.mnuReports.Image = global::ChMME.Properties.Resources.reports;
            this.mnuReports.Name = "mnuReports";
            this.mnuReports.Size = new System.Drawing.Size(75, 20);
            this.mnuReports.Text = "&Reports";
            // 
            // miBillingRpt
            // 
            this.miBillingRpt.Name = "miBillingRpt";
            this.miBillingRpt.Size = new System.Drawing.Size(171, 22);
            this.miBillingRpt.Text = "&Billing Report";
            this.miBillingRpt.Click += new System.EventHandler(this.miBillingRpt_Click);
            // 
            // miProductionRpt
            // 
            this.miProductionRpt.Name = "miProductionRpt";
            this.miProductionRpt.Size = new System.Drawing.Size(171, 22);
            this.miProductionRpt.Text = "&Production Report";
            this.miProductionRpt.Click += new System.EventHandler(this.miProductionRpt_Click);
            // 
            // miExpenseRpt
            // 
            this.miExpenseRpt.Name = "miExpenseRpt";
            this.miExpenseRpt.Size = new System.Drawing.Size(171, 22);
            this.miExpenseRpt.Text = "&Expense Report";
            this.miExpenseRpt.Click += new System.EventHandler(this.miExpenseRpt_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 708);
            this.statusStrip.Name = "statusStrip";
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
            // mdiMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::ChMME.Properties.Resources.chMME_Bg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1008, 730);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.Name = "mdiMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Accounts Information System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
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
    }
}



