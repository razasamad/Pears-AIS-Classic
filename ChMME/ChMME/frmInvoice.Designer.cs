namespace ChMME
{
    partial class frmInvoice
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
            System.Windows.Forms.Label orderNumberLabel;
            System.Windows.Forms.Label deliveredSuitsLabel;
            System.Windows.Forms.Label deliveryInFabricLengthLabel;
            System.Windows.Forms.Label invoiceAmountLabel;
            System.Windows.Forms.Label invoiceDateLabel;
            System.Windows.Forms.Label invoiceNumberLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInvoice));
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pkOrderIDComboBox = new System.Windows.Forms.ComboBox();
            this.invoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.deliveredSuitsTextBox = new System.Windows.Forms.TextBox();
            this.deliveryInFabricLengthTextBox = new System.Windows.Forms.TextBox();
            this.invoiceAmountTextBox = new System.Windows.Forms.TextBox();
            this.invoiceDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.invoiceNumberTextBox = new System.Windows.Forms.TextBox();
            orderNumberLabel = new System.Windows.Forms.Label();
            deliveredSuitsLabel = new System.Windows.Forms.Label();
            deliveryInFabricLengthLabel = new System.Windows.Forms.Label();
            invoiceAmountLabel = new System.Windows.Forms.Label();
            invoiceDateLabel = new System.Windows.Forms.Label();
            invoiceNumberLabel = new System.Windows.Forms.Label();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // orderNumberLabel
            // 
            orderNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderNumberLabel.Location = new System.Drawing.Point(356, 100);
            orderNumberLabel.Name = "orderNumberLabel";
            orderNumberLabel.Size = new System.Drawing.Size(130, 22);
            orderNumberLabel.TabIndex = 133;
            orderNumberLabel.Text = "Order Number:";
            orderNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // deliveredSuitsLabel
            // 
            deliveredSuitsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            deliveredSuitsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            deliveredSuitsLabel.Location = new System.Drawing.Point(356, 140);
            deliveredSuitsLabel.Name = "deliveredSuitsLabel";
            deliveredSuitsLabel.Size = new System.Drawing.Size(130, 22);
            deliveredSuitsLabel.TabIndex = 121;
            deliveredSuitsLabel.Text = "Delivered Suits:";
            deliveredSuitsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // deliveryInFabricLengthLabel
            // 
            deliveryInFabricLengthLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            deliveryInFabricLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            deliveryInFabricLengthLabel.Location = new System.Drawing.Point(325, 178);
            deliveryInFabricLengthLabel.Name = "deliveryInFabricLengthLabel";
            deliveryInFabricLengthLabel.Size = new System.Drawing.Size(161, 22);
            deliveryInFabricLengthLabel.TabIndex = 123;
            deliveryInFabricLengthLabel.Text = "Delivery In Fabric Length:";
            deliveryInFabricLengthLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceAmountLabel
            // 
            invoiceAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceAmountLabel.Location = new System.Drawing.Point(356, 216);
            invoiceAmountLabel.Name = "invoiceAmountLabel";
            invoiceAmountLabel.Size = new System.Drawing.Size(130, 22);
            invoiceAmountLabel.TabIndex = 127;
            invoiceAmountLabel.Text = "Invoice Amount:";
            invoiceAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceDateLabel
            // 
            invoiceDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceDateLabel.Location = new System.Drawing.Point(356, 62);
            invoiceDateLabel.Name = "invoiceDateLabel";
            invoiceDateLabel.Size = new System.Drawing.Size(130, 22);
            invoiceDateLabel.TabIndex = 129;
            invoiceDateLabel.Text = "Invoice Date:";
            invoiceDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceNumberLabel
            // 
            invoiceNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceNumberLabel.Location = new System.Drawing.Point(356, 24);
            invoiceNumberLabel.Name = "invoiceNumberLabel";
            invoiceNumberLabel.Size = new System.Drawing.Size(130, 22);
            invoiceNumberLabel.TabIndex = 131;
            invoiceNumberLabel.Text = "Invoice Number:";
            invoiceNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSearchResult.Location = new System.Drawing.Point(0, 306);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 396);
            this.gbSearchResult.TabIndex = 41;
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
            this.grdSearch.Size = new System.Drawing.Size(984, 357);
            this.grdSearch.TabIndex = 0;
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
            // 
            // tslblFormName
            // 
            this.tslblFormName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblFormName.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblFormName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblFormName.Name = "tslblFormName";
            this.tslblFormName.Size = new System.Drawing.Size(81, 41);
            this.tslblFormName.Text = "Invoice";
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
            // panel1
            // 
            this.panel1.Controls.Add(orderNumberLabel);
            this.panel1.Controls.Add(this.pkOrderIDComboBox);
            this.panel1.Controls.Add(deliveredSuitsLabel);
            this.panel1.Controls.Add(this.deliveredSuitsTextBox);
            this.panel1.Controls.Add(deliveryInFabricLengthLabel);
            this.panel1.Controls.Add(this.deliveryInFabricLengthTextBox);
            this.panel1.Controls.Add(invoiceAmountLabel);
            this.panel1.Controls.Add(this.invoiceAmountTextBox);
            this.panel1.Controls.Add(invoiceDateLabel);
            this.panel1.Controls.Add(this.invoiceDateDateTimePicker);
            this.panel1.Controls.Add(invoiceNumberLabel);
            this.panel1.Controls.Add(this.invoiceNumberTextBox);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 262);
            this.panel1.TabIndex = 43;
            // 
            // pkOrderIDComboBox
            // 
            this.pkOrderIDComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pkOrderIDComboBox.BackColor = System.Drawing.Color.Khaki;
            this.pkOrderIDComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.invoiceBindingSource, "FkOrderID", true));
            this.pkOrderIDComboBox.DataSource = this.orderBindingSource;
            this.pkOrderIDComboBox.DisplayMember = "OrderNumber";
            this.pkOrderIDComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pkOrderIDComboBox.FormattingEnabled = true;
            this.pkOrderIDComboBox.Location = new System.Drawing.Point(492, 100);
            this.pkOrderIDComboBox.Name = "pkOrderIDComboBox";
            this.pkOrderIDComboBox.Size = new System.Drawing.Size(160, 24);
            this.pkOrderIDComboBox.TabIndex = 134;
            this.pkOrderIDComboBox.ValueMember = "PkOrderID";
            // 
            // invoiceBindingSource
            // 
            this.invoiceBindingSource.DataSource = typeof(ChMME.BO.Invoice);
            // 
            // orderBindingSource
            // 
            this.orderBindingSource.DataSource = typeof(ChMME.BO.Order);
            // 
            // deliveredSuitsTextBox
            // 
            this.deliveredSuitsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.deliveredSuitsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DeliveredSuits", true));
            this.deliveredSuitsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deliveredSuitsTextBox.Location = new System.Drawing.Point(492, 140);
            this.deliveredSuitsTextBox.Name = "deliveredSuitsTextBox";
            this.deliveredSuitsTextBox.Size = new System.Drawing.Size(160, 22);
            this.deliveredSuitsTextBox.TabIndex = 122;
            // 
            // deliveryInFabricLengthTextBox
            // 
            this.deliveryInFabricLengthTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.deliveryInFabricLengthTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DeliveryInFabricLength", true));
            this.deliveryInFabricLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deliveryInFabricLengthTextBox.Location = new System.Drawing.Point(492, 178);
            this.deliveryInFabricLengthTextBox.Name = "deliveryInFabricLengthTextBox";
            this.deliveryInFabricLengthTextBox.Size = new System.Drawing.Size(160, 22);
            this.deliveryInFabricLengthTextBox.TabIndex = 124;
            // 
            // invoiceAmountTextBox
            // 
            this.invoiceAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceAmount", true));
            this.invoiceAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceAmountTextBox.Location = new System.Drawing.Point(492, 216);
            this.invoiceAmountTextBox.Name = "invoiceAmountTextBox";
            this.invoiceAmountTextBox.Size = new System.Drawing.Size(160, 22);
            this.invoiceAmountTextBox.TabIndex = 128;
            // 
            // invoiceDateDateTimePicker
            // 
            this.invoiceDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceDate", true));
            this.invoiceDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.invoiceDateDateTimePicker.Location = new System.Drawing.Point(492, 62);
            this.invoiceDateDateTimePicker.Name = "invoiceDateDateTimePicker";
            this.invoiceDateDateTimePicker.Size = new System.Drawing.Size(160, 22);
            this.invoiceDateDateTimePicker.TabIndex = 130;
            // 
            // invoiceNumberTextBox
            // 
            this.invoiceNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceNumberTextBox.BackColor = System.Drawing.Color.Khaki;
            this.invoiceNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceNumber", true));
            this.invoiceNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceNumberTextBox.Location = new System.Drawing.Point(492, 24);
            this.invoiceNumberTextBox.Name = "invoiceNumberTextBox";
            this.invoiceNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.invoiceNumberTextBox.TabIndex = 132;
            // 
            // frmInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInvoice";
            this.Text = "Invoice";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox pkOrderIDComboBox;
        private System.Windows.Forms.TextBox deliveredSuitsTextBox;
        private System.Windows.Forms.TextBox deliveryInFabricLengthTextBox;
        private System.Windows.Forms.TextBox invoiceAmountTextBox;
        private System.Windows.Forms.DateTimePicker invoiceDateDateTimePicker;
        private System.Windows.Forms.TextBox invoiceNumberTextBox;
        private System.Windows.Forms.BindingSource invoiceBindingSource;
        private System.Windows.Forms.BindingSource orderBindingSource;
    }
}