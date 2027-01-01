namespace ChMME.UserControls
{
    partial class frmSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSearch));
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnReturn = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnPick = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsStandardBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSearch
            // 
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Location = new System.Drawing.Point(0, 44);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSearch.Size = new System.Drawing.Size(794, 528);
            this.pnlSearch.TabIndex = 5;
            // 
            // tsStandardBar
            // 
            this.tsStandardBar.BackColor = System.Drawing.Color.Transparent;
            this.tsStandardBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsStandardBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsStandardBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsStandardBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnReturn,
            this.tssep1,
            this.tslblFormName,
            this.tsbtnPick,
            this.tsbtnDelete});
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Size = new System.Drawing.Size(794, 44);
            this.tsStandardBar.TabIndex = 43;
            this.tsStandardBar.Text = "toolStrip1";
            // 
            // tsbtnReturn
            // 
            this.tsbtnReturn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnReturn.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnReturn.Image")));
            this.tsbtnReturn.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtnReturn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnReturn.Name = "tsbtnReturn";
            this.tsbtnReturn.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnReturn.Size = new System.Drawing.Size(48, 41);
            this.tsbtnReturn.Text = "&Close";
            this.tsbtnReturn.Click += new System.EventHandler(this.tsbtnReturn_Click);
            // 
            // tssep1
            // 
            this.tssep1.Name = "tssep1";
            this.tssep1.Size = new System.Drawing.Size(6, 44);
            // 
            // tslblFormName
            // 
            this.tslblFormName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblFormName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblFormName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblFormName.Name = "tslblFormName";
            this.tslblFormName.Size = new System.Drawing.Size(74, 41);
            this.tslblFormName.Text = "Search";
            // 
            // tsbtnPick
            // 
            this.tsbtnPick.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnPick.Image = ((System.Drawing.Image)(resources.GetObject("tsbtnPick.Image")));
            this.tsbtnPick.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnPick.Name = "tsbtnPick";
            this.tsbtnPick.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnPick.Size = new System.Drawing.Size(56, 41);
            this.tsbtnPick.Text = "&Search Record";
            this.tsbtnPick.Click += new System.EventHandler(this.tsbtnPick_Click);
            // 
            // tsbtnDelete
            // 
            this.tsbtnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsbtnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDelete.Image = global::ChMME.Properties.Resources.delete;
            this.tsbtnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDelete.Name = "tsbtnDelete";
            this.tsbtnDelete.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnDelete.Size = new System.Drawing.Size(56, 41);
            this.tsbtnDelete.Text = "&Delete Selected Record";
            this.tsbtnDelete.Click += new System.EventHandler(this.tsbtnDelete_Click);
            // 
            // frmSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(794, 572);
            this.ControlBox = false;
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.tsStandardBar);
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "frmSearch";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Search";
            this.Load += new System.EventHandler(this.frmSearch_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnReturn;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnPick;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;

    }
}