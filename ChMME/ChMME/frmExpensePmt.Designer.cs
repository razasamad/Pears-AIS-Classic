namespace ChMME
{
    partial class frmExpensePmt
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
            System.Windows.Forms.Label expensePaidAmountLabel;
            System.Windows.Forms.Label expensePaymentNameLabel;
            System.Windows.Forms.Label expensePaymentDateLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmExpensePmt));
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.expensePaidAmountTextBox = new System.Windows.Forms.TextBox();
            this.expensePaymentNameTextBox = new System.Windows.Forms.TextBox();
            this.expensePaymentDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.expensePaymentNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expensePaidAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expensePaymentDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.expensePaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            expensePaidAmountLabel = new System.Windows.Forms.Label();
            expensePaymentNameLabel = new System.Windows.Forms.Label();
            expensePaymentDateLabel = new System.Windows.Forms.Label();
            this.tsStandardBar.SuspendLayout();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expensePaymentBindingSource)).BeginInit();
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
            this.tslblFormName.Size = new System.Drawing.Size(178, 41);
            this.tslblFormName.Text = "Expense Payment";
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
            this.gbSearchResult.Location = new System.Drawing.Point(0, 170);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 532);
            this.gbSearchResult.TabIndex = 43;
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
            this.expensePaymentNameDataGridViewTextBoxColumn,
            this.expensePaidAmountDataGridViewTextBoxColumn,
            this.expensePaymentDateDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.expensePaymentBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 493);
            this.grdSearch.TabIndex = 110;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(expensePaidAmountLabel);
            this.panel1.Controls.Add(this.expensePaidAmountTextBox);
            this.panel1.Controls.Add(expensePaymentNameLabel);
            this.panel1.Controls.Add(this.expensePaymentNameTextBox);
            this.panel1.Controls.Add(expensePaymentDateLabel);
            this.panel1.Controls.Add(this.expensePaymentDateDateTimePicker);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 126);
            this.panel1.TabIndex = 44;
            // 
            // expensePaidAmountLabel
            // 
            expensePaidAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaidAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaidAmountLabel.Location = new System.Drawing.Point(328, 52);
            expensePaidAmountLabel.Name = "expensePaidAmountLabel";
            expensePaidAmountLabel.Size = new System.Drawing.Size(160, 22);
            expensePaidAmountLabel.TabIndex = 7;
            expensePaidAmountLabel.Text = "Expense Paid Amount:";
            expensePaidAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // expensePaidAmountTextBox
            // 
            this.expensePaidAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.expensePaymentBindingSource, "ExpensePaidAmount", true));
            this.expensePaidAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaidAmountTextBox.Location = new System.Drawing.Point(494, 52);
            this.expensePaidAmountTextBox.Name = "expensePaidAmountTextBox";
            this.expensePaidAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.expensePaidAmountTextBox.TabIndex = 8;
            // 
            // expensePaymentNameLabel
            // 
            expensePaymentNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaymentNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaymentNameLabel.Location = new System.Drawing.Point(317, 90);
            expensePaymentNameLabel.Name = "expensePaymentNameLabel";
            expensePaymentNameLabel.Size = new System.Drawing.Size(171, 22);
            expensePaymentNameLabel.TabIndex = 11;
            expensePaymentNameLabel.Text = "Expense Payment Name:";
            expensePaymentNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // expensePaymentNameTextBox
            // 
            this.expensePaymentNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.expensePaymentBindingSource, "ExpensePaymentName", true));
            this.expensePaymentNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaymentNameTextBox.Location = new System.Drawing.Point(494, 90);
            this.expensePaymentNameTextBox.Name = "expensePaymentNameTextBox";
            this.expensePaymentNameTextBox.Size = new System.Drawing.Size(200, 22);
            this.expensePaymentNameTextBox.TabIndex = 12;
            // 
            // expensePaymentDateLabel
            // 
            expensePaymentDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaymentDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaymentDateLabel.Location = new System.Drawing.Point(314, 14);
            expensePaymentDateLabel.Name = "expensePaymentDateLabel";
            expensePaymentDateLabel.Size = new System.Drawing.Size(174, 22);
            expensePaymentDateLabel.TabIndex = 9;
            expensePaymentDateLabel.Text = "Expense Payment Date:";
            expensePaymentDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // expensePaymentDateDateTimePicker
            // 
            this.expensePaymentDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.expensePaymentBindingSource, "ExpensePaymentDate", true));
            this.expensePaymentDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaymentDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.expensePaymentDateDateTimePicker.Location = new System.Drawing.Point(494, 14);
            this.expensePaymentDateDateTimePicker.Name = "expensePaymentDateDateTimePicker";
            this.expensePaymentDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.expensePaymentDateDateTimePicker.TabIndex = 10;
            // 
            // expensePaymentNameDataGridViewTextBoxColumn
            // 
            this.expensePaymentNameDataGridViewTextBoxColumn.DataPropertyName = "ExpensePaymentName";
            this.expensePaymentNameDataGridViewTextBoxColumn.HeaderText = "ExpensePaymentName";
            this.expensePaymentNameDataGridViewTextBoxColumn.Name = "expensePaymentNameDataGridViewTextBoxColumn";
            this.expensePaymentNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expensePaidAmountDataGridViewTextBoxColumn
            // 
            this.expensePaidAmountDataGridViewTextBoxColumn.DataPropertyName = "ExpensePaidAmount";
            this.expensePaidAmountDataGridViewTextBoxColumn.HeaderText = "ExpensePaidAmount";
            this.expensePaidAmountDataGridViewTextBoxColumn.Name = "expensePaidAmountDataGridViewTextBoxColumn";
            this.expensePaidAmountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expensePaymentDateDataGridViewTextBoxColumn
            // 
            this.expensePaymentDateDataGridViewTextBoxColumn.DataPropertyName = "ExpensePaymentDate";
            this.expensePaymentDateDataGridViewTextBoxColumn.HeaderText = "ExpensePaymentDate";
            this.expensePaymentDateDataGridViewTextBoxColumn.Name = "expensePaymentDateDataGridViewTextBoxColumn";
            this.expensePaymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // expensePaymentBindingSource
            // 
            this.expensePaymentBindingSource.DataSource = typeof(ChMME.BO.ExpensePayment);
            // 
            // frmExpensePmt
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
            this.Name = "frmExpensePmt";
            this.Text = "Expense Payment";
            this.Load += new System.EventHandler(this.frmExpense_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.expensePaymentBindingSource)).EndInit();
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
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox expensePaidAmountTextBox;
        private System.Windows.Forms.BindingSource expensePaymentBindingSource;
        private System.Windows.Forms.TextBox expensePaymentNameTextBox;
        private System.Windows.Forms.DateTimePicker expensePaymentDateDateTimePicker;
        private System.Windows.Forms.DataGridViewTextBoxColumn expensePaymentNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expensePaidAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn expensePaymentDateDataGridViewTextBoxColumn;
    }
}