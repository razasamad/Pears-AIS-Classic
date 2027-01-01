namespace ChMME
{
    partial class frmPaidSalaryBalanceSheet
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPaidSalaryBalanceSheet));
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnFind = new System.Windows.Forms.Button();
            this.lblNoRecord = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.salaryMonthDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.grdSearchResult = new System.Windows.Forms.DataGridView();
            this.tsStandardBar.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearchResult)).BeginInit();
            this.SuspendLayout();
            // 
            // tsStandardBar
            // 
            this.tsStandardBar.BackColor = System.Drawing.Color.Transparent;
            this.tsStandardBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsStandardBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsStandardBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsStandardBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblFormName,
            this.tsbtnClear});
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsStandardBar.Size = new System.Drawing.Size(1008, 36);
            this.tsStandardBar.TabIndex = 45;
            this.tsStandardBar.Text = "toolStrip1";
            // 
            // tslblFormName
            // 
            this.tslblFormName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblFormName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblFormName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblFormName.Name = "tslblFormName";
            this.tslblFormName.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tslblFormName.Size = new System.Drawing.Size(276, 28);
            this.tslblFormName.Text = "Paid Salary Balance Sheet";
            // 
            // tsbtnClear
            // 
            this.tsbtnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnClear.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnClear.Name = "tsbtnClear";
            this.tsbtnClear.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnClear.Size = new System.Drawing.Size(24, 28);
            this.tsbtnClear.Text = "&Clear";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.panel1.Controls.Add(this.btnFind);
            this.panel1.Controls.Add(this.lblNoRecord);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.salaryMonthDateTimePicker);
            this.panel1.Location = new System.Drawing.Point(92, 93);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(825, 58);
            this.panel1.TabIndex = 50;
            // 
            // btnFind
            // 
            this.btnFind.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnFind.Location = new System.Drawing.Point(288, 17);
            this.btnFind.Name = "btnFind";
            this.btnFind.Size = new System.Drawing.Size(50, 22);
            this.btnFind.TabIndex = 1;
            this.btnFind.Text = "Find!";
            this.btnFind.UseVisualStyleBackColor = true;
            this.btnFind.Click += new System.EventHandler(this.btnFind_Click);
            // 
            // lblNoRecord
            // 
            this.lblNoRecord.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblNoRecord.BackColor = System.Drawing.Color.White;
            this.lblNoRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoRecord.ForeColor = System.Drawing.Color.Maroon;
            this.lblNoRecord.Location = new System.Drawing.Point(622, 20);
            this.lblNoRecord.Name = "lblNoRecord";
            this.lblNoRecord.Size = new System.Drawing.Size(140, 16);
            this.lblNoRecord.TabIndex = 0;
            this.lblNoRecord.Text = "No Record Found!";
            this.lblNoRecord.Visible = false;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(56, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "Salary Month";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // salaryMonthDateTimePicker
            // 
            this.salaryMonthDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryMonthDateTimePicker.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryMonthDateTimePicker.CustomFormat = "MMM yyyy";
            this.salaryMonthDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryMonthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.salaryMonthDateTimePicker.Location = new System.Drawing.Point(173, 18);
            this.salaryMonthDateTimePicker.Name = "salaryMonthDateTimePicker";
            this.salaryMonthDateTimePicker.ShowUpDown = true;
            this.salaryMonthDateTimePicker.Size = new System.Drawing.Size(109, 22);
            this.salaryMonthDateTimePicker.TabIndex = 10;
            // 
            // grdSearchResult
            // 
            this.grdSearchResult.AllowUserToAddRows = false;
            this.grdSearchResult.AllowUserToDeleteRows = false;
            this.grdSearchResult.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grdSearchResult.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdSearchResult.BackgroundColor = System.Drawing.Color.White;
            this.grdSearchResult.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdSearchResult.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdSearchResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdSearchResult.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdSearchResult.EnableHeadersVisualStyles = false;
            this.grdSearchResult.Location = new System.Drawing.Point(92, 177);
            this.grdSearchResult.MultiSelect = false;
            this.grdSearchResult.Name = "grdSearchResult";
            this.grdSearchResult.ReadOnly = true;
            this.grdSearchResult.RowHeadersVisible = false;
            this.grdSearchResult.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdSearchResult.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdSearchResult.Size = new System.Drawing.Size(825, 351);
            this.grdSearchResult.TabIndex = 51;
            // 
            // frmPaidSalaryBalanceSheet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.grdSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmPaidSalaryBalanceSheet";
            this.Text = "SalaryBalanceSheet";
            this.Load += new System.EventHandler(this.frmSalaryBalanceSheet_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearchResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnFind;
        private System.Windows.Forms.Label lblNoRecord;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker salaryMonthDateTimePicker;
        private System.Windows.Forms.DataGridView grdSearchResult;

    }
}