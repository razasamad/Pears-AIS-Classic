namespace ChMME.Forms.Screen
{
    partial class frmPurchasePrice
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
            System.Windows.Forms.Label threadPriceLabel;
            System.Windows.Forms.Label purchaseDateLabel;
            System.Windows.Forms.Label zariPriceLabel;
            System.Windows.Forms.Label sequencePriceLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPurchasePrice));
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.purchaseDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.threadCostTextBox = new System.Windows.Forms.TextBox();
            this.zariPriceTextBox = new System.Windows.Forms.TextBox();
            this.sequencePriceTextBox = new System.Windows.Forms.TextBox();
            threadPriceLabel = new System.Windows.Forms.Label();
            purchaseDateLabel = new System.Windows.Forms.Label();
            zariPriceLabel = new System.Windows.Forms.Label();
            sequencePriceLabel = new System.Windows.Forms.Label();
            this.tsStandardBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // tsStandardBar
            // 
            this.tsStandardBar.BackColor = System.Drawing.Color.Transparent;
            this.tsStandardBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsStandardBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsStandardBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsStandardBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtnAdd,
            this.tsbtnSave,
            this.tssep1,
            this.tsbtnSearch,
            this.tslblFormName,
            this.tsbtnClear});
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Size = new System.Drawing.Size(1008, 44);
            this.tsStandardBar.TabIndex = 42;
            this.tsStandardBar.Text = "toolStrip1";
            // 
            // tsbtnAdd
            // 
            this.tsbtnAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnAdd.Image = global::ChMME.Properties.Resources.add_new;
            this.tsbtnAdd.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnAdd.Name = "tsbtnAdd";
            this.tsbtnAdd.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnAdd.Size = new System.Drawing.Size(56, 41);
            this.tsbtnAdd.Text = "&Add New Record";
            this.tsbtnAdd.Click += new System.EventHandler(this.tsbtnAdd_Click);
            // 
            // tsbtnSave
            // 
            this.tsbtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSave.Image = global::ChMME.Properties.Resources.save_blue;
            this.tsbtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSave.Name = "tsbtnSave";
            this.tsbtnSave.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnSave.Size = new System.Drawing.Size(56, 41);
            this.tsbtnSave.Text = "&Save Record";
            this.tsbtnSave.Click += new System.EventHandler(this.tsbtnSave_Click);
            // 
            // tssep1
            // 
            this.tssep1.Name = "tssep1";
            this.tssep1.Size = new System.Drawing.Size(6, 44);
            // 
            // tsbtnSearch
            // 
            this.tsbtnSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSearch.Image = global::ChMME.Properties.Resources.search;
            this.tsbtnSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSearch.Name = "tsbtnSearch";
            this.tsbtnSearch.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnSearch.Size = new System.Drawing.Size(56, 41);
            this.tsbtnSearch.Text = "&Search Record";
            this.tsbtnSearch.Click += new System.EventHandler(this.tsbtnSearch_Click);
            // 
            // tslblFormName
            // 
            this.tslblFormName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblFormName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblFormName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblFormName.Name = "tslblFormName";
            this.tslblFormName.Size = new System.Drawing.Size(149, 41);
            this.tslblFormName.Text = "Purchase Price";
            // 
            // tsbtnClear
            // 
            this.tsbtnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnClear.Image = global::ChMME.Properties.Resources.clear;
            this.tsbtnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnClear.Name = "tsbtnClear";
            this.tsbtnClear.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnClear.Size = new System.Drawing.Size(56, 41);
            this.tsbtnClear.Text = "&Clear";
            this.tsbtnClear.Click += new System.EventHandler(this.tsbtnClear_Click);
            // 
            // purchaseDateDateTimePicker
            // 
            this.purchaseDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.purchaseDateDateTimePicker.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.purchaseDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.purchaseDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.purchaseDateDateTimePicker.Location = new System.Drawing.Point(498, 78);
            this.purchaseDateDateTimePicker.Name = "purchaseDateDateTimePicker";
            this.purchaseDateDateTimePicker.Size = new System.Drawing.Size(133, 22);
            this.purchaseDateDateTimePicker.TabIndex = 50;
            // 
            // threadCostTextBox
            // 
            this.threadCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.threadCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.threadCostTextBox.Location = new System.Drawing.Point(498, 116);
            this.threadCostTextBox.Name = "threadCostTextBox";
            this.threadCostTextBox.Size = new System.Drawing.Size(133, 22);
            this.threadCostTextBox.TabIndex = 51;
            // 
            // threadPriceLabel
            // 
            threadPriceLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            threadPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            threadPriceLabel.Location = new System.Drawing.Point(377, 116);
            threadPriceLabel.Name = "threadPriceLabel";
            threadPriceLabel.Size = new System.Drawing.Size(107, 22);
            threadPriceLabel.TabIndex = 52;
            threadPriceLabel.Text = "Head Off:";
            threadPriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // purchaseDateLabel
            // 
            purchaseDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            purchaseDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            purchaseDateLabel.Location = new System.Drawing.Point(377, 78);
            purchaseDateLabel.Name = "purchaseDateLabel";
            purchaseDateLabel.Size = new System.Drawing.Size(107, 22);
            purchaseDateLabel.TabIndex = 53;
            purchaseDateLabel.Text = "Purchase Date:";
            purchaseDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // zariPriceLabel
            // 
            zariPriceLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            zariPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            zariPriceLabel.Location = new System.Drawing.Point(377, 154);
            zariPriceLabel.Name = "zariPriceLabel";
            zariPriceLabel.Size = new System.Drawing.Size(107, 22);
            zariPriceLabel.TabIndex = 52;
            zariPriceLabel.Text = "Zari Price:";
            zariPriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // zariPriceTextBox
            // 
            this.zariPriceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.zariPriceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zariPriceTextBox.Location = new System.Drawing.Point(498, 154);
            this.zariPriceTextBox.Name = "zariPriceTextBox";
            this.zariPriceTextBox.Size = new System.Drawing.Size(133, 22);
            this.zariPriceTextBox.TabIndex = 51;
            // 
            // sequencePriceLabel
            // 
            sequencePriceLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            sequencePriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            sequencePriceLabel.Location = new System.Drawing.Point(377, 192);
            sequencePriceLabel.Name = "sequencePriceLabel";
            sequencePriceLabel.Size = new System.Drawing.Size(107, 22);
            sequencePriceLabel.TabIndex = 52;
            sequencePriceLabel.Text = "Sequence Price:";
            sequencePriceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // sequencePriceTextBox
            // 
            this.sequencePriceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sequencePriceTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sequencePriceTextBox.Location = new System.Drawing.Point(498, 192);
            this.sequencePriceTextBox.Name = "sequencePriceTextBox";
            this.sequencePriceTextBox.Size = new System.Drawing.Size(133, 22);
            this.sequencePriceTextBox.TabIndex = 51;
            // 
            // frmPurchasePrice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.purchaseDateDateTimePicker);
            this.Controls.Add(this.sequencePriceTextBox);
            this.Controls.Add(sequencePriceLabel);
            this.Controls.Add(this.zariPriceTextBox);
            this.Controls.Add(zariPriceLabel);
            this.Controls.Add(this.threadCostTextBox);
            this.Controls.Add(threadPriceLabel);
            this.Controls.Add(purchaseDateLabel);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPurchasePrice";
            this.ShowInTaskbar = false;
            this.Text = "Purchase Price";
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.DateTimePicker purchaseDateDateTimePicker;
        private System.Windows.Forms.TextBox threadCostTextBox;
        private System.Windows.Forms.TextBox zariPriceTextBox;
        private System.Windows.Forms.TextBox sequencePriceTextBox;
    }
}