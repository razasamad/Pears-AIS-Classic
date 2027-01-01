namespace ChMME
{
    partial class frmSalaryPmt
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
            System.Windows.Forms.Label policyNumberLabel;
            System.Windows.Forms.Label employeeNameLabel;
            System.Windows.Forms.Label employeeDesignationLabel;
            System.Windows.Forms.Label salaryPaymentDateLabel;
            System.Windows.Forms.Label salaryOfMonthLabel;
            System.Windows.Forms.Label paidSalaryAmountLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalaryPmt));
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
            this.employeeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryOfMonthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paidSalaryAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalBalanceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryPaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.policyNumberComboBox = new System.Windows.Forms.ComboBox();
            this.salaryPolicyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.employeeNameComboBox = new System.Windows.Forms.ComboBox();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.paidSalaryAmountTextBox = new System.Windows.Forms.TextBox();
            this.employeeDesignationTextBox = new System.Windows.Forms.TextBox();
            this.salaryOfMonthDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.salaryPaymentDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            policyNumberLabel = new System.Windows.Forms.Label();
            employeeNameLabel = new System.Windows.Forms.Label();
            employeeDesignationLabel = new System.Windows.Forms.Label();
            salaryPaymentDateLabel = new System.Windows.Forms.Label();
            salaryOfMonthLabel = new System.Windows.Forms.Label();
            paidSalaryAmountLabel = new System.Windows.Forms.Label();
            this.tsStandardBar.SuspendLayout();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPaymentBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // policyNumberLabel
            // 
            policyNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            policyNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            policyNumberLabel.Location = new System.Drawing.Point(354, 16);
            policyNumberLabel.Name = "policyNumberLabel";
            policyNumberLabel.Size = new System.Drawing.Size(130, 22);
            policyNumberLabel.TabIndex = 26;
            policyNumberLabel.Text = "Policy Number:";
            policyNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeNameLabel
            // 
            employeeNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeNameLabel.Location = new System.Drawing.Point(354, 91);
            employeeNameLabel.Name = "employeeNameLabel";
            employeeNameLabel.Size = new System.Drawing.Size(130, 22);
            employeeNameLabel.TabIndex = 19;
            employeeNameLabel.Text = "Employee Name:";
            employeeNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeDesignationLabel
            // 
            employeeDesignationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeDesignationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeDesignationLabel.Location = new System.Drawing.Point(321, 131);
            employeeDesignationLabel.Name = "employeeDesignationLabel";
            employeeDesignationLabel.Size = new System.Drawing.Size(163, 22);
            employeeDesignationLabel.TabIndex = 20;
            employeeDesignationLabel.Text = "Employee Designation:";
            employeeDesignationLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryPaymentDateLabel
            // 
            salaryPaymentDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            salaryPaymentDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            salaryPaymentDateLabel.Location = new System.Drawing.Point(318, 53);
            salaryPaymentDateLabel.Name = "salaryPaymentDateLabel";
            salaryPaymentDateLabel.Size = new System.Drawing.Size(166, 22);
            salaryPaymentDateLabel.TabIndex = 24;
            salaryPaymentDateLabel.Text = "Salary Payment Date:";
            salaryPaymentDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryOfMonthLabel
            // 
            salaryOfMonthLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            salaryOfMonthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            salaryOfMonthLabel.Location = new System.Drawing.Point(354, 207);
            salaryOfMonthLabel.Name = "salaryOfMonthLabel";
            salaryOfMonthLabel.Size = new System.Drawing.Size(130, 22);
            salaryOfMonthLabel.TabIndex = 22;
            salaryOfMonthLabel.Text = "Salary Of Month:";
            salaryOfMonthLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // paidSalaryAmountLabel
            // 
            paidSalaryAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            paidSalaryAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            paidSalaryAmountLabel.Location = new System.Drawing.Point(354, 169);
            paidSalaryAmountLabel.Name = "paidSalaryAmountLabel";
            paidSalaryAmountLabel.Size = new System.Drawing.Size(130, 22);
            paidSalaryAmountLabel.TabIndex = 20;
            paidSalaryAmountLabel.Text = "Paid Salary Amount:";
            paidSalaryAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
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
            this.tslblFormName.Size = new System.Drawing.Size(158, 41);
            this.tslblFormName.Text = "Salary Payment";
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
            this.gbSearchResult.Location = new System.Drawing.Point(0, 283);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 419);
            this.gbSearchResult.TabIndex = 45;
            this.gbSearchResult.TabStop = false;
            this.gbSearchResult.Text = "Search Result";
            // 
            // grdSearch
            // 
            this.grdSearch.AllowUserToAddRows = false;
            this.grdSearch.AllowUserToDeleteRows = false;
            this.grdSearch.AutoGenerateColumns = false;
            this.grdSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.employeeNameDataGridViewTextBoxColumn,
            this.salaryOfMonthDataGridViewTextBoxColumn,
            this.paidSalaryAmountDataGridViewTextBoxColumn,
            this.totalBalanceDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.salaryPaymentBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 380);
            this.grdSearch.TabIndex = 110;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // employeeNameDataGridViewTextBoxColumn
            // 
            this.employeeNameDataGridViewTextBoxColumn.DataPropertyName = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.HeaderText = "EmployeeName";
            this.employeeNameDataGridViewTextBoxColumn.Name = "employeeNameDataGridViewTextBoxColumn";
            this.employeeNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // salaryOfMonthDataGridViewTextBoxColumn
            // 
            this.salaryOfMonthDataGridViewTextBoxColumn.DataPropertyName = "SalaryOfMonth";
            this.salaryOfMonthDataGridViewTextBoxColumn.HeaderText = "SalaryOfMonth";
            this.salaryOfMonthDataGridViewTextBoxColumn.Name = "salaryOfMonthDataGridViewTextBoxColumn";
            this.salaryOfMonthDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // paidSalaryAmountDataGridViewTextBoxColumn
            // 
            this.paidSalaryAmountDataGridViewTextBoxColumn.DataPropertyName = "PaidSalaryAmount";
            this.paidSalaryAmountDataGridViewTextBoxColumn.HeaderText = "PaidSalaryAmount";
            this.paidSalaryAmountDataGridViewTextBoxColumn.Name = "paidSalaryAmountDataGridViewTextBoxColumn";
            this.paidSalaryAmountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalBalanceDataGridViewTextBoxColumn
            // 
            this.totalBalanceDataGridViewTextBoxColumn.DataPropertyName = "TotalBalance";
            this.totalBalanceDataGridViewTextBoxColumn.HeaderText = "TotalBalance";
            this.totalBalanceDataGridViewTextBoxColumn.Name = "totalBalanceDataGridViewTextBoxColumn";
            this.totalBalanceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // salaryPaymentBindingSource
            // 
            this.salaryPaymentBindingSource.DataSource = typeof(ChMME.BO.SalaryPayment);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(policyNumberLabel);
            this.panel1.Controls.Add(this.policyNumberComboBox);
            this.panel1.Controls.Add(this.employeeNameComboBox);
            this.panel1.Controls.Add(employeeNameLabel);
            this.panel1.Controls.Add(paidSalaryAmountLabel);
            this.panel1.Controls.Add(employeeDesignationLabel);
            this.panel1.Controls.Add(this.paidSalaryAmountTextBox);
            this.panel1.Controls.Add(salaryOfMonthLabel);
            this.panel1.Controls.Add(this.employeeDesignationTextBox);
            this.panel1.Controls.Add(this.salaryOfMonthDateTimePicker);
            this.panel1.Controls.Add(salaryPaymentDateLabel);
            this.panel1.Controls.Add(this.salaryPaymentDateDateTimePicker);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 239);
            this.panel1.TabIndex = 0;
            // 
            // policyNumberComboBox
            // 
            this.policyNumberComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.policyNumberComboBox.DataSource = this.salaryPolicyBindingSource;
            this.policyNumberComboBox.DisplayMember = "PolicyNumber";
            this.policyNumberComboBox.Enabled = false;
            this.policyNumberComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.policyNumberComboBox.FormattingEnabled = true;
            this.policyNumberComboBox.Location = new System.Drawing.Point(490, 13);
            this.policyNumberComboBox.Name = "policyNumberComboBox";
            this.policyNumberComboBox.Size = new System.Drawing.Size(200, 24);
            this.policyNumberComboBox.TabIndex = 0;
            this.policyNumberComboBox.ValueMember = "PkSalaryPolicy";
            // 
            // salaryPolicyBindingSource
            // 
            this.salaryPolicyBindingSource.DataSource = typeof(ChMME.BO.SalaryPolicy);
            // 
            // employeeNameComboBox
            // 
            this.employeeNameComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeNameComboBox.BackColor = System.Drawing.Color.Khaki;
            this.employeeNameComboBox.DataSource = this.employeeBindingSource;
            this.employeeNameComboBox.DisplayMember = "EmployeeName";
            this.employeeNameComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeNameComboBox.FormattingEnabled = true;
            this.employeeNameComboBox.Location = new System.Drawing.Point(490, 91);
            this.employeeNameComboBox.Name = "employeeNameComboBox";
            this.employeeNameComboBox.Size = new System.Drawing.Size(200, 24);
            this.employeeNameComboBox.TabIndex = 2;
            this.employeeNameComboBox.ValueMember = "PkEmployeeId";
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // paidSalaryAmountTextBox
            // 
            this.paidSalaryAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.paidSalaryAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paidSalaryAmountTextBox.Location = new System.Drawing.Point(490, 169);
            this.paidSalaryAmountTextBox.Name = "paidSalaryAmountTextBox";
            this.paidSalaryAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.paidSalaryAmountTextBox.TabIndex = 3;
            // 
            // employeeDesignationTextBox
            // 
            this.employeeDesignationTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeDesignationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "Designation", true));
            this.employeeDesignationTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeDesignationTextBox.Location = new System.Drawing.Point(490, 131);
            this.employeeDesignationTextBox.Name = "employeeDesignationTextBox";
            this.employeeDesignationTextBox.ReadOnly = true;
            this.employeeDesignationTextBox.Size = new System.Drawing.Size(200, 22);
            this.employeeDesignationTextBox.TabIndex = 3;
            // 
            // salaryOfMonthDateTimePicker
            // 
            this.salaryOfMonthDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryOfMonthDateTimePicker.CustomFormat = "MMM yyyy";
            this.salaryOfMonthDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryOfMonthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.salaryOfMonthDateTimePicker.Location = new System.Drawing.Point(490, 207);
            this.salaryOfMonthDateTimePicker.Name = "salaryOfMonthDateTimePicker";
            this.salaryOfMonthDateTimePicker.ShowUpDown = true;
            this.salaryOfMonthDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.salaryOfMonthDateTimePicker.TabIndex = 4;
            // 
            // salaryPaymentDateDateTimePicker
            // 
            this.salaryPaymentDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryPaymentDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryPaymentDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.salaryPaymentDateDateTimePicker.Location = new System.Drawing.Point(490, 53);
            this.salaryPaymentDateDateTimePicker.Name = "salaryPaymentDateDateTimePicker";
            this.salaryPaymentDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.salaryPaymentDateDateTimePicker.TabIndex = 1;
            // 
            // frmSalaryPmt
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
            this.Name = "frmSalaryPmt";
            this.Text = "Salary Payment";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSalary_FormClosing);
            this.Load += new System.EventHandler(this.frmSalary_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPaymentBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox policyNumberComboBox;
        private System.Windows.Forms.BindingSource salaryPolicyBindingSource;
        private System.Windows.Forms.ComboBox employeeNameComboBox;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.BindingSource salaryPaymentBindingSource;
        private System.Windows.Forms.TextBox employeeDesignationTextBox;
        private System.Windows.Forms.DateTimePicker salaryPaymentDateDateTimePicker;
        private System.Windows.Forms.DataGridViewTextBoxColumn employeeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn salaryOfMonthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paidSalaryAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalBalanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox paidSalaryAmountTextBox;
        private System.Windows.Forms.DateTimePicker salaryOfMonthDateTimePicker;
    }
}