namespace ChMME
{
    partial class frmSalary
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
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label productionDateLabel;
            System.Windows.Forms.Label operatorNameLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalary));
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.salariedEmployeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salaryAmountTextBox = new System.Windows.Forms.TextBox();
            this.salaryDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.salariedEmployeeComboBox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            label1 = new System.Windows.Forms.Label();
            productionDateLabel = new System.Windows.Forms.Label();
            operatorNameLabel = new System.Windows.Forms.Label();
            this.tsStandardBar.SuspendLayout();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salariedEmployeeBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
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
            this.tsbtnDelete,
            this.tsbtnSave,
            this.tssep1,
            this.tsbtnSearch,
            this.tslblFormName,
            this.tsbtnClear});
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Size = new System.Drawing.Size(1008, 44);
            this.tsStandardBar.TabIndex = 43;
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
            // tsbtnDelete
            // 
            this.tsbtnDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnDelete.Image = global::ChMME.Properties.Resources.delete;
            this.tsbtnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnDelete.Name = "tsbtnDelete";
            this.tsbtnDelete.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnDelete.Size = new System.Drawing.Size(56, 41);
            this.tsbtnDelete.Text = "&Delete Selected Record";
            this.tsbtnDelete.Click += new System.EventHandler(this.tsbtnDelete_Click);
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
            this.tslblFormName.Size = new System.Drawing.Size(69, 41);
            this.tslblFormName.Text = "Salary";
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
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSearchResult.Location = new System.Drawing.Point(0, 208);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 494);
            this.gbSearchResult.TabIndex = 45;
            this.gbSearchResult.TabStop = false;
            this.gbSearchResult.Text = "Search Result";
            // 
            // grdSearch
            // 
            this.grdSearch.AllowUserToAddRows = false;
            this.grdSearch.AllowUserToDeleteRows = false;
            this.grdSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 455);
            this.grdSearch.TabIndex = 110;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // salariedEmployeeBindingSource
            // 
            this.salariedEmployeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // salaryAmountTextBox
            // 
            this.salaryAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryAmountTextBox.Location = new System.Drawing.Point(465, 110);
            this.salaryAmountTextBox.Name = "salaryAmountTextBox";
            this.salaryAmountTextBox.Size = new System.Drawing.Size(202, 22);
            this.salaryAmountTextBox.TabIndex = 52;
            // 
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(327, 110);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(122, 16);
            label1.TabIndex = 51;
            label1.Text = "Salary Amount:";
            label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryDateDateTimePicker
            // 
            this.salaryDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryDateDateTimePicker.CalendarMonthBackground = System.Drawing.Color.Khaki;
            this.salaryDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.salaryDateDateTimePicker.Location = new System.Drawing.Point(465, 32);
            this.salaryDateDateTimePicker.Name = "salaryDateDateTimePicker";
            this.salaryDateDateTimePicker.Size = new System.Drawing.Size(202, 22);
            this.salaryDateDateTimePicker.TabIndex = 50;
            // 
            // salariedEmployeeComboBox
            // 
            this.salariedEmployeeComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salariedEmployeeComboBox.DataSource = this.salariedEmployeeBindingSource;
            this.salariedEmployeeComboBox.DisplayMember = "EmployeeName";
            this.salariedEmployeeComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salariedEmployeeComboBox.FormattingEnabled = true;
            this.salariedEmployeeComboBox.Location = new System.Drawing.Point(465, 70);
            this.salariedEmployeeComboBox.Name = "salariedEmployeeComboBox";
            this.salariedEmployeeComboBox.Size = new System.Drawing.Size(202, 24);
            this.salariedEmployeeComboBox.TabIndex = 75;
            this.salariedEmployeeComboBox.ValueMember = "PkEmployeeId";
            // 
            // productionDateLabel
            // 
            productionDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            productionDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            productionDateLabel.Location = new System.Drawing.Point(342, 32);
            productionDateLabel.Name = "productionDateLabel";
            productionDateLabel.Size = new System.Drawing.Size(107, 16);
            productionDateLabel.TabIndex = 49;
            productionDateLabel.Text = "Salary Date:";
            productionDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // operatorNameLabel
            // 
            operatorNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            operatorNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            operatorNameLabel.Location = new System.Drawing.Point(294, 70);
            operatorNameLabel.Name = "operatorNameLabel";
            operatorNameLabel.Size = new System.Drawing.Size(155, 16);
            operatorNameLabel.TabIndex = 74;
            operatorNameLabel.Text = "Employee Name:";
            operatorNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(operatorNameLabel);
            this.panel1.Controls.Add(productionDateLabel);
            this.panel1.Controls.Add(this.salariedEmployeeComboBox);
            this.panel1.Controls.Add(this.salaryDateDateTimePicker);
            this.panel1.Controls.Add(label1);
            this.panel1.Controls.Add(this.salaryAmountTextBox);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 164);
            this.panel1.TabIndex = 46;
            // 
            // frmSalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSalary";
            this.Text = "frmSalary";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSalary_FormClosing);
            this.Load += new System.EventHandler(this.frmSalary_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salariedEmployeeBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.BindingSource salariedEmployeeBindingSource;
        private System.Windows.Forms.TextBox salaryAmountTextBox;
        private System.Windows.Forms.DateTimePicker salaryDateDateTimePicker;
        private System.Windows.Forms.ComboBox salariedEmployeeComboBox;
        private System.Windows.Forms.Panel panel1;
    }
}