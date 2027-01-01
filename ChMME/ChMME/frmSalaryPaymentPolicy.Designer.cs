namespace ChMME
{
    partial class frmSalaryPaymentPolicy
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalaryPaymentPolicy));
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.policyNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EffectiveFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EffectiveTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.isImplementedDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.salaryPolicyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.policyNumberTextBox = new System.Windows.Forms.TextBox();
            this.grdEmployeeSalary = new System.Windows.Forms.DataGridView();
            this.EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeNameColumnView = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeSalaryColumnView = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryPolicyLineBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.tsSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSync = new System.Windows.Forms.ToolStripButton();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            policyNumberLabel = new System.Windows.Forms.Label();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdEmployeeSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyLineBindingSource)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // policyNumberLabel
            // 
            policyNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            policyNumberLabel.AutoSize = true;
            policyNumberLabel.Location = new System.Drawing.Point(350, 28);
            policyNumberLabel.Name = "policyNumberLabel";
            policyNumberLabel.Size = new System.Drawing.Size(99, 16);
            policyNumberLabel.TabIndex = 83;
            policyNumberLabel.Text = "Policy Number:";
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSearchResult.Location = new System.Drawing.Point(0, 354);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 348);
            this.gbSearchResult.TabIndex = 47;
            this.gbSearchResult.TabStop = false;
            this.gbSearchResult.Text = "Search Result";
            this.gbSearchResult.Visible = false;
            // 
            // grdSearch
            // 
            this.grdSearch.AllowUserToAddRows = false;
            this.grdSearch.AllowUserToDeleteRows = false;
            this.grdSearch.AutoGenerateColumns = false;
            this.grdSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.policyNumberDataGridViewTextBoxColumn,
            this.EffectiveFrom,
            this.EffectiveTo,
            this.isImplementedDataGridViewCheckBoxColumn});
            this.grdSearch.DataSource = this.salaryPolicyBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 309);
            this.grdSearch.TabIndex = 0;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // policyNumberDataGridViewTextBoxColumn
            // 
            this.policyNumberDataGridViewTextBoxColumn.DataPropertyName = "PolicyNumber";
            this.policyNumberDataGridViewTextBoxColumn.HeaderText = "PolicyNumber";
            this.policyNumberDataGridViewTextBoxColumn.Name = "policyNumberDataGridViewTextBoxColumn";
            this.policyNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // EffectiveFrom
            // 
            this.EffectiveFrom.DataPropertyName = "EffectiveFrom";
            this.EffectiveFrom.HeaderText = "EffectiveFrom";
            this.EffectiveFrom.Name = "EffectiveFrom";
            this.EffectiveFrom.ReadOnly = true;
            // 
            // EffectiveTo
            // 
            this.EffectiveTo.DataPropertyName = "EffectiveTo";
            this.EffectiveTo.HeaderText = "EffectiveTo";
            this.EffectiveTo.Name = "EffectiveTo";
            this.EffectiveTo.ReadOnly = true;
            // 
            // isImplementedDataGridViewCheckBoxColumn
            // 
            this.isImplementedDataGridViewCheckBoxColumn.DataPropertyName = "IsImplemented";
            this.isImplementedDataGridViewCheckBoxColumn.HeaderText = "IsImplemented";
            this.isImplementedDataGridViewCheckBoxColumn.Name = "isImplementedDataGridViewCheckBoxColumn";
            this.isImplementedDataGridViewCheckBoxColumn.ReadOnly = true;
            // 
            // salaryPolicyBindingSource
            // 
            this.salaryPolicyBindingSource.DataSource = typeof(ChMME.BO.SalaryPolicy);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.policyNumberTextBox);
            this.panel1.Controls.Add(this.grdEmployeeSalary);
            this.panel1.Controls.Add(policyNumberLabel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 310);
            this.panel1.TabIndex = 49;
            // 
            // policyNumberTextBox
            // 
            this.policyNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.policyNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.salaryPolicyBindingSource, "PolicyNumber", true));
            this.policyNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.policyNumberTextBox.Location = new System.Drawing.Point(473, 25);
            this.policyNumberTextBox.Name = "policyNumberTextBox";
            this.policyNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.policyNumberTextBox.TabIndex = 119;
            // 
            // grdEmployeeSalary
            // 
            this.grdEmployeeSalary.AllowUserToAddRows = false;
            this.grdEmployeeSalary.AllowUserToDeleteRows = false;
            this.grdEmployeeSalary.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grdEmployeeSalary.AutoGenerateColumns = false;
            this.grdEmployeeSalary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdEmployeeSalary.BackgroundColor = System.Drawing.Color.White;
            this.grdEmployeeSalary.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdEmployeeSalary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdEmployeeSalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdEmployeeSalary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EmployeeID,
            this.EmployeeNameColumnView,
            this.EmployeeSalaryColumnView});
            this.grdEmployeeSalary.DataSource = this.salaryPolicyLineBindingSource;
            this.grdEmployeeSalary.EnableHeadersVisualStyles = false;
            this.grdEmployeeSalary.Location = new System.Drawing.Point(222, 63);
            this.grdEmployeeSalary.MultiSelect = false;
            this.grdEmployeeSalary.Name = "grdEmployeeSalary";
            this.grdEmployeeSalary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdEmployeeSalary.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdEmployeeSalary.Size = new System.Drawing.Size(565, 223);
            this.grdEmployeeSalary.TabIndex = 85;
            this.grdEmployeeSalary.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.grdEmployeeSalary_DataError);
            // 
            // EmployeeID
            // 
            this.EmployeeID.DataPropertyName = "EmployeeID";
            this.EmployeeID.HeaderText = "EmployeeID";
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Visible = false;
            // 
            // EmployeeNameColumnView
            // 
            this.EmployeeNameColumnView.DataPropertyName = "EmployeeName";
            this.EmployeeNameColumnView.HeaderText = "EmployeeName";
            this.EmployeeNameColumnView.Name = "EmployeeNameColumnView";
            this.EmployeeNameColumnView.ReadOnly = true;
            // 
            // EmployeeSalaryColumnView
            // 
            this.EmployeeSalaryColumnView.DataPropertyName = "EmployeeSalary";
            this.EmployeeSalaryColumnView.HeaderText = "EmployeeSalary";
            this.EmployeeSalaryColumnView.Name = "EmployeeSalaryColumnView";
            // 
            // salaryPolicyLineBindingSource
            // 
            this.salaryPolicyLineBindingSource.DataMember = "SalaryPolicyLine";
            this.salaryPolicyLineBindingSource.DataSource = this.salaryPolicyBindingSource;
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
            this.tsbtnClear,
            this.tsSep2,
            this.tsbtnSync});
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Size = new System.Drawing.Size(1008, 44);
            this.tsStandardBar.TabIndex = 48;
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
            this.tslblFormName.Size = new System.Drawing.Size(221, 41);
            this.tslblFormName.Text = "Salary Payment Policy";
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
            // tsSep2
            // 
            this.tsSep2.Name = "tsSep2";
            this.tsSep2.Size = new System.Drawing.Size(6, 44);
            // 
            // tsbtnSync
            // 
            this.tsbtnSync.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tsbtnSync.Image = global::ChMME.Properties.Resources.sync;
            this.tsbtnSync.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtnSync.Name = "tsbtnSync";
            this.tsbtnSync.Padding = new System.Windows.Forms.Padding(10, 5, 10, 0);
            this.tsbtnSync.Size = new System.Drawing.Size(56, 41);
            this.tsbtnSync.Text = "&Sync";
            this.tsbtnSync.Visible = false;
            this.tsbtnSync.Click += new System.EventHandler(this.tsbtnSync_Click);
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // frmSalaryPaymentPolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSalaryPaymentPolicy";
            this.Text = "Salary Payment Policy";
            this.Load += new System.EventHandler(this.frmPolicy_Load);
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdEmployeeSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyLineBindingSource)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.DataGridView grdEmployeeSalary;
        private System.Windows.Forms.BindingSource salaryPolicyBindingSource;
        private System.Windows.Forms.TextBox policyNumberTextBox;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.BindingSource salaryPolicyLineBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn policyNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn EffectiveFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn EffectiveTo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isImplementedDataGridViewCheckBoxColumn;
        private System.Windows.Forms.ToolStripSeparator tsSep2;
        private System.Windows.Forms.ToolStripButton tsbtnSync;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeNameColumnView;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeSalaryColumnView;
    }
}