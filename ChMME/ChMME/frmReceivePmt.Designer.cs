namespace ChMME
{
    partial class frmReceivePmt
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
            System.Windows.Forms.Label fkInvoiceIDLabel;
            System.Windows.Forms.Label receivedAmountLabel;
            System.Windows.Forms.Label receivingDateLabel;
            System.Windows.Forms.Label invoiceAmountLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReceivePmt));
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.invoiceNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receivingDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receivedAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receivingBalanceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.receivePaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.invoiceComboBox = new System.Windows.Forms.ComboBox();
            this.invoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.receivingDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.receivedAmountTextBox = new System.Windows.Forms.TextBox();
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.invoiceAmountTextBox = new System.Windows.Forms.TextBox();
            fkInvoiceIDLabel = new System.Windows.Forms.Label();
            receivedAmountLabel = new System.Windows.Forms.Label();
            receivingDateLabel = new System.Windows.Forms.Label();
            invoiceAmountLabel = new System.Windows.Forms.Label();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.receivePaymentBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // fkInvoiceIDLabel
            // 
            fkInvoiceIDLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fkInvoiceIDLabel.Location = new System.Drawing.Point(335, 13);
            fkInvoiceIDLabel.Name = "fkInvoiceIDLabel";
            fkInvoiceIDLabel.Size = new System.Drawing.Size(130, 22);
            fkInvoiceIDLabel.TabIndex = 12;
            fkInvoiceIDLabel.Text = "Invoice Number:";
            fkInvoiceIDLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // receivedAmountLabel
            // 
            receivedAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            receivedAmountLabel.Location = new System.Drawing.Point(335, 91);
            receivedAmountLabel.Name = "receivedAmountLabel";
            receivedAmountLabel.Size = new System.Drawing.Size(130, 22);
            receivedAmountLabel.TabIndex = 13;
            receivedAmountLabel.Text = "Received Amount:";
            receivedAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // receivingDateLabel
            // 
            receivingDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            receivingDateLabel.Location = new System.Drawing.Point(335, 53);
            receivingDateLabel.Name = "receivingDateLabel";
            receivingDateLabel.Size = new System.Drawing.Size(130, 22);
            receivingDateLabel.TabIndex = 15;
            receivingDateLabel.Text = "Receiving Date:";
            receivingDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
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
            this.gbSearchResult.TabIndex = 44;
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
            this.invoiceNumberDataGridViewTextBoxColumn,
            this.receivingDateDataGridViewTextBoxColumn,
            this.receivedAmountDataGridViewTextBoxColumn,
            this.receivingBalanceDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.receivePaymentBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 455);
            this.grdSearch.TabIndex = 0;
            // 
            // invoiceNumberDataGridViewTextBoxColumn
            // 
            this.invoiceNumberDataGridViewTextBoxColumn.DataPropertyName = "InvoiceNumber";
            this.invoiceNumberDataGridViewTextBoxColumn.HeaderText = "InvoiceNumber";
            this.invoiceNumberDataGridViewTextBoxColumn.Name = "invoiceNumberDataGridViewTextBoxColumn";
            this.invoiceNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receivingDateDataGridViewTextBoxColumn
            // 
            this.receivingDateDataGridViewTextBoxColumn.DataPropertyName = "ReceivingDate";
            this.receivingDateDataGridViewTextBoxColumn.HeaderText = "ReceivingDate";
            this.receivingDateDataGridViewTextBoxColumn.Name = "receivingDateDataGridViewTextBoxColumn";
            this.receivingDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receivedAmountDataGridViewTextBoxColumn
            // 
            this.receivedAmountDataGridViewTextBoxColumn.DataPropertyName = "ReceivedAmount";
            this.receivedAmountDataGridViewTextBoxColumn.HeaderText = "ReceivedAmount";
            this.receivedAmountDataGridViewTextBoxColumn.Name = "receivedAmountDataGridViewTextBoxColumn";
            this.receivedAmountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receivingBalanceDataGridViewTextBoxColumn
            // 
            this.receivingBalanceDataGridViewTextBoxColumn.DataPropertyName = "ReceivingBalance";
            this.receivingBalanceDataGridViewTextBoxColumn.HeaderText = "ReceivingBalance";
            this.receivingBalanceDataGridViewTextBoxColumn.Name = "receivingBalanceDataGridViewTextBoxColumn";
            this.receivingBalanceDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // receivePaymentBindingSource
            // 
            this.receivePaymentBindingSource.DataSource = typeof(ChMME.BO.ReceivePayment);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.invoiceAmountTextBox);
            this.panel1.Controls.Add(invoiceAmountLabel);
            this.panel1.Controls.Add(this.invoiceComboBox);
            this.panel1.Controls.Add(this.receivingDateDateTimePicker);
            this.panel1.Controls.Add(this.receivedAmountTextBox);
            this.panel1.Controls.Add(fkInvoiceIDLabel);
            this.panel1.Controls.Add(receivedAmountLabel);
            this.panel1.Controls.Add(receivingDateLabel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 164);
            this.panel1.TabIndex = 0;
            // 
            // invoiceComboBox
            // 
            this.invoiceComboBox.BackColor = System.Drawing.Color.Khaki;
            this.invoiceComboBox.DataSource = this.invoiceBindingSource;
            this.invoiceComboBox.DisplayMember = "InvoiceNumber";
            this.invoiceComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceComboBox.FormattingEnabled = true;
            this.invoiceComboBox.Location = new System.Drawing.Point(473, 13);
            this.invoiceComboBox.Name = "invoiceComboBox";
            this.invoiceComboBox.Size = new System.Drawing.Size(200, 24);
            this.invoiceComboBox.TabIndex = 1;
            this.invoiceComboBox.ValueMember = "PkInvoiceID";
            // 
            // invoiceBindingSource
            // 
            this.invoiceBindingSource.DataSource = typeof(ChMME.BO.Invoice);
            // 
            // receivingDateDateTimePicker
            // 
            this.receivingDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivingDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.receivingDateDateTimePicker.Location = new System.Drawing.Point(473, 53);
            this.receivingDateDateTimePicker.Name = "receivingDateDateTimePicker";
            this.receivingDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.receivingDateDateTimePicker.TabIndex = 2;
            // 
            // receivedAmountTextBox
            // 
            this.receivedAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivedAmountTextBox.Location = new System.Drawing.Point(473, 91);
            this.receivedAmountTextBox.Name = "receivedAmountTextBox";
            this.receivedAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.receivedAmountTextBox.TabIndex = 3;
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
            this.tsStandardBar.TabIndex = 45;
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
            this.tslblFormName.Size = new System.Drawing.Size(173, 41);
            this.tslblFormName.Text = "Receive Payment";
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
            // invoiceAmountTextBox
            // 
            this.invoiceAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceAmount", true));
            this.invoiceAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceAmountTextBox.Location = new System.Drawing.Point(473, 129);
            this.invoiceAmountTextBox.Name = "invoiceAmountTextBox";
            this.invoiceAmountTextBox.ReadOnly = true;
            this.invoiceAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.invoiceAmountTextBox.TabIndex = 16;
            // 
            // invoiceAmountLabel
            // 
            invoiceAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceAmountLabel.Location = new System.Drawing.Point(335, 129);
            invoiceAmountLabel.Name = "invoiceAmountLabel";
            invoiceAmountLabel.Size = new System.Drawing.Size(130, 22);
            invoiceAmountLabel.TabIndex = 17;
            invoiceAmountLabel.Text = "Invoice Amount:";
            invoiceAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // frmReceivePmt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmReceivePmt";
            this.Text = "Receive Payment";
            this.Load += new System.EventHandler(this.frmReceivePmt_Load);
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.receivePaymentBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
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
        private System.Windows.Forms.ComboBox invoiceComboBox;
        private System.Windows.Forms.TextBox receivedAmountTextBox;
        private System.Windows.Forms.DateTimePicker receivingDateDateTimePicker;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceBalanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource receivePaymentBindingSource;
        private System.Windows.Forms.BindingSource invoiceBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn receivingDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn receivedAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn receivingBalanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox invoiceAmountTextBox;
    }
}