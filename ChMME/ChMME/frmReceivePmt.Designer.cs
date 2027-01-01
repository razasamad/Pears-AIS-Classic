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
            System.Windows.Forms.Label bankNameLabel;
            System.Windows.Forms.Label checkNumberLabel;
            System.Windows.Forms.Label modeOfPaymentLabel;
            System.Windows.Forms.Label receivedAmountLabel;
            System.Windows.Forms.Label receivingDateLabel;
            System.Windows.Forms.Label receivingNumberLabel;
            System.Windows.Forms.Label lblPartyName;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReceivePmt));
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlInvoiceLines = new System.Windows.Forms.Panel();
            this.partyNameTextbox = new System.Windows.Forms.TextBox();
            this.btnGetInvoice = new System.Windows.Forms.Button();
            this.btnPaid = new System.Windows.Forms.Button();
            this.btnGet = new System.Windows.Forms.Button();
            this.bankNameTextBox = new System.Windows.Forms.TextBox();
            this.receivePaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.checkNumberTextBox = new System.Windows.Forms.TextBox();
            this.modeOfPaymentComboBox = new System.Windows.Forms.ComboBox();
            this.receivedAmountTextBox = new System.Windows.Forms.TextBox();
            this.receivingDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.receivingNumberTextBox = new System.Windows.Forms.TextBox();
            this.pnlPartyNames = new System.Windows.Forms.Panel();
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            bankNameLabel = new System.Windows.Forms.Label();
            checkNumberLabel = new System.Windows.Forms.Label();
            modeOfPaymentLabel = new System.Windows.Forms.Label();
            receivedAmountLabel = new System.Windows.Forms.Label();
            receivingDateLabel = new System.Windows.Forms.Label();
            receivingNumberLabel = new System.Windows.Forms.Label();
            lblPartyName = new System.Windows.Forms.Label();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.receivePaymentBindingSource)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // bankNameLabel
            // 
            bankNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            bankNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            bankNameLabel.Location = new System.Drawing.Point(490, 359);
            bankNameLabel.Name = "bankNameLabel";
            bankNameLabel.Size = new System.Drawing.Size(106, 22);
            bankNameLabel.TabIndex = 14;
            bankNameLabel.Text = "Bank Name:";
            bankNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // checkNumberLabel
            // 
            checkNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            checkNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            checkNumberLabel.Location = new System.Drawing.Point(490, 319);
            checkNumberLabel.Name = "checkNumberLabel";
            checkNumberLabel.Size = new System.Drawing.Size(106, 22);
            checkNumberLabel.TabIndex = 16;
            checkNumberLabel.Text = "Check Number:";
            checkNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // modeOfPaymentLabel
            // 
            modeOfPaymentLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            modeOfPaymentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            modeOfPaymentLabel.Location = new System.Drawing.Point(137, 319);
            modeOfPaymentLabel.Name = "modeOfPaymentLabel";
            modeOfPaymentLabel.Size = new System.Drawing.Size(160, 22);
            modeOfPaymentLabel.TabIndex = 20;
            modeOfPaymentLabel.Text = "Mode Of Payment:";
            modeOfPaymentLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // receivedAmountLabel
            // 
            receivedAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            receivedAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            receivedAmountLabel.Location = new System.Drawing.Point(137, 359);
            receivedAmountLabel.Name = "receivedAmountLabel";
            receivedAmountLabel.Size = new System.Drawing.Size(160, 22);
            receivedAmountLabel.TabIndex = 24;
            receivedAmountLabel.Text = "Received Amount:";
            receivedAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // receivingDateLabel
            // 
            receivingDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            receivingDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            receivingDateLabel.Location = new System.Drawing.Point(137, 61);
            receivingDateLabel.Name = "receivingDateLabel";
            receivingDateLabel.Size = new System.Drawing.Size(160, 22);
            receivingDateLabel.TabIndex = 26;
            receivingDateLabel.Text = "Receiving Date:";
            receivingDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // receivingNumberLabel
            // 
            receivingNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            receivingNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            receivingNumberLabel.Location = new System.Drawing.Point(137, 23);
            receivingNumberLabel.Name = "receivingNumberLabel";
            receivingNumberLabel.Size = new System.Drawing.Size(160, 22);
            receivingNumberLabel.TabIndex = 28;
            receivingNumberLabel.Text = "Receiving Number:";
            receivingNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblPartyName
            // 
            lblPartyName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            lblPartyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblPartyName.Location = new System.Drawing.Point(167, 99);
            lblPartyName.Name = "lblPartyName";
            lblPartyName.Size = new System.Drawing.Size(130, 22);
            lblPartyName.TabIndex = 162;
            lblPartyName.Text = "Party Name :";
            lblPartyName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSearchResult.Location = new System.Drawing.Point(0, 434);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 268);
            this.gbSearchResult.TabIndex = 44;
            this.gbSearchResult.TabStop = false;
            this.gbSearchResult.Text = "Search Result";
            this.gbSearchResult.Visible = false;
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
            this.grdSearch.Size = new System.Drawing.Size(984, 229);
            this.grdSearch.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pnlInvoiceLines);
            this.panel1.Controls.Add(lblPartyName);
            this.panel1.Controls.Add(this.partyNameTextbox);
            this.panel1.Controls.Add(this.btnGetInvoice);
            this.panel1.Controls.Add(this.btnPaid);
            this.panel1.Controls.Add(this.btnGet);
            this.panel1.Controls.Add(bankNameLabel);
            this.panel1.Controls.Add(this.bankNameTextBox);
            this.panel1.Controls.Add(checkNumberLabel);
            this.panel1.Controls.Add(this.checkNumberTextBox);
            this.panel1.Controls.Add(modeOfPaymentLabel);
            this.panel1.Controls.Add(this.modeOfPaymentComboBox);
            this.panel1.Controls.Add(receivedAmountLabel);
            this.panel1.Controls.Add(this.receivedAmountTextBox);
            this.panel1.Controls.Add(receivingDateLabel);
            this.panel1.Controls.Add(this.receivingDateDateTimePicker);
            this.panel1.Controls.Add(receivingNumberLabel);
            this.panel1.Controls.Add(this.receivingNumberTextBox);
            this.panel1.Controls.Add(this.pnlPartyNames);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 390);
            this.panel1.TabIndex = 0;
            // 
            // pnlInvoiceLines
            // 
            this.pnlInvoiceLines.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlInvoiceLines.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInvoiceLines.Location = new System.Drawing.Point(318, 174);
            this.pnlInvoiceLines.Name = "pnlInvoiceLines";
            this.pnlInvoiceLines.Size = new System.Drawing.Size(525, 127);
            this.pnlInvoiceLines.TabIndex = 163;
            // 
            // partyNameTextbox
            // 
            this.partyNameTextbox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partyNameTextbox.Location = new System.Drawing.Point(318, 99);
            this.partyNameTextbox.Name = "partyNameTextbox";
            this.partyNameTextbox.Size = new System.Drawing.Size(160, 22);
            this.partyNameTextbox.TabIndex = 2;
            // 
            // btnGetInvoice
            // 
            this.btnGetInvoice.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGetInvoice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetInvoice.Location = new System.Drawing.Point(395, 127);
            this.btnGetInvoice.Name = "btnGetInvoice";
            this.btnGetInvoice.Size = new System.Drawing.Size(83, 23);
            this.btnGetInvoice.TabIndex = 3;
            this.btnGetInvoice.Text = "Get Invoice";
            this.btnGetInvoice.UseVisualStyleBackColor = true;
            this.btnGetInvoice.Click += new System.EventHandler(this.btnGetInvoice_Click);
            // 
            // btnPaid
            // 
            this.btnPaid.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaid.Location = new System.Drawing.Point(778, 359);
            this.btnPaid.Name = "btnPaid";
            this.btnPaid.Size = new System.Drawing.Size(65, 23);
            this.btnPaid.TabIndex = 3;
            this.btnPaid.Text = "Paid";
            this.btnPaid.UseVisualStyleBackColor = true;
            this.btnPaid.Click += new System.EventHandler(this.btnPaid_Click);
            // 
            // btnGet
            // 
            this.btnGet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGet.Location = new System.Drawing.Point(318, 127);
            this.btnGet.Name = "btnGet";
            this.btnGet.Size = new System.Drawing.Size(71, 23);
            this.btnGet.TabIndex = 3;
            this.btnGet.Text = "Get Party";
            this.btnGet.UseVisualStyleBackColor = true;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            // 
            // bankNameTextBox
            // 
            this.bankNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.bankNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.receivePaymentBindingSource, "BankName", true));
            this.bankNameTextBox.Enabled = false;
            this.bankNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bankNameTextBox.Location = new System.Drawing.Point(612, 359);
            this.bankNameTextBox.Name = "bankNameTextBox";
            this.bankNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.bankNameTextBox.TabIndex = 8;
            // 
            // receivePaymentBindingSource
            // 
            this.receivePaymentBindingSource.DataSource = typeof(ChMME.BO.ReceivePayment);
            // 
            // checkNumberTextBox
            // 
            this.checkNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.checkNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.receivePaymentBindingSource, "CheckNumber", true));
            this.checkNumberTextBox.Enabled = false;
            this.checkNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkNumberTextBox.Location = new System.Drawing.Point(612, 319);
            this.checkNumberTextBox.Name = "checkNumberTextBox";
            this.checkNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.checkNumberTextBox.TabIndex = 6;
            // 
            // modeOfPaymentComboBox
            // 
            this.modeOfPaymentComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.modeOfPaymentComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.receivePaymentBindingSource, "ModeOfPayment", true));
            this.modeOfPaymentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeOfPaymentComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modeOfPaymentComboBox.FormattingEnabled = true;
            this.modeOfPaymentComboBox.Items.AddRange(new object[] {
            "Cash",
            "Check"});
            this.modeOfPaymentComboBox.Location = new System.Drawing.Point(318, 319);
            this.modeOfPaymentComboBox.Name = "modeOfPaymentComboBox";
            this.modeOfPaymentComboBox.Size = new System.Drawing.Size(160, 24);
            this.modeOfPaymentComboBox.TabIndex = 5;
            this.modeOfPaymentComboBox.SelectionChangeCommitted += new System.EventHandler(this.modeOfPaymentComboBox_SelectionChangeCommitted);
            // 
            // receivedAmountTextBox
            // 
            this.receivedAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.receivedAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.receivePaymentBindingSource, "ReceivedAmount", true));
            this.receivedAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivedAmountTextBox.Location = new System.Drawing.Point(318, 359);
            this.receivedAmountTextBox.Name = "receivedAmountTextBox";
            this.receivedAmountTextBox.Size = new System.Drawing.Size(160, 22);
            this.receivedAmountTextBox.TabIndex = 7;
            // 
            // receivingDateDateTimePicker
            // 
            this.receivingDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.receivingDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.receivingDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.receivePaymentBindingSource, "ReceivingDate", true));
            this.receivingDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivingDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.receivingDateDateTimePicker.Location = new System.Drawing.Point(318, 61);
            this.receivingDateDateTimePicker.Name = "receivingDateDateTimePicker";
            this.receivingDateDateTimePicker.Size = new System.Drawing.Size(160, 22);
            this.receivingDateDateTimePicker.TabIndex = 1;
            // 
            // receivingNumberTextBox
            // 
            this.receivingNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.receivingNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.receivePaymentBindingSource, "ReceivingNumber", true));
            this.receivingNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.receivingNumberTextBox.Location = new System.Drawing.Point(318, 23);
            this.receivingNumberTextBox.Name = "receivingNumberTextBox";
            this.receivingNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.receivingNumberTextBox.TabIndex = 0;
            // 
            // pnlPartyNames
            // 
            this.pnlPartyNames.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlPartyNames.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPartyNames.Location = new System.Drawing.Point(510, 23);
            this.pnlPartyNames.Name = "pnlPartyNames";
            this.pnlPartyNames.Size = new System.Drawing.Size(333, 127);
            this.pnlPartyNames.TabIndex = 4;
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
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.receivePaymentBindingSource)).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceBalanceDataGridViewTextBoxColumn;
        private System.Windows.Forms.Panel pnlPartyNames;
        private System.Windows.Forms.TextBox bankNameTextBox;
        private System.Windows.Forms.BindingSource receivePaymentBindingSource;
        private System.Windows.Forms.TextBox checkNumberTextBox;
        private System.Windows.Forms.ComboBox modeOfPaymentComboBox;
        private System.Windows.Forms.TextBox receivedAmountTextBox;
        private System.Windows.Forms.DateTimePicker receivingDateDateTimePicker;
        private System.Windows.Forms.TextBox receivingNumberTextBox;
        private System.Windows.Forms.TextBox partyNameTextbox;
        private System.Windows.Forms.Button btnGet;
        private System.Windows.Forms.Panel pnlInvoiceLines;
        private System.Windows.Forms.Button btnGetInvoice;
        private System.Windows.Forms.Button btnPaid;
    }
}