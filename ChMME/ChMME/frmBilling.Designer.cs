namespace ChMME
{
    partial class frmBilling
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
            System.Windows.Forms.Label billingDateLabel;
            System.Windows.Forms.Label billCodeLabel;
            System.Windows.Forms.Label xYZLabel;
            System.Windows.Forms.Label stitchQuantityLabel;
            System.Windows.Forms.Label invoiceToLabel;
            System.Windows.Forms.Label designDescriptionLabel;
            System.Windows.Forms.Label fabricLengthLabel;
            System.Windows.Forms.Label designNameLabel;
            System.Windows.Forms.Label costPerXYZstitchesLabel;
            System.Windows.Forms.Label designColorLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label4;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBilling));
            this.panel1 = new System.Windows.Forms.Panel();
            this.ucPanel = new System.Windows.Forms.Panel();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.billingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.lblCostPerRound = new System.Windows.Forms.Label();
            this.lblCostPerYard = new System.Windows.Forms.Label();
            this.designColorTextBox = new System.Windows.Forms.TextBox();
            this.costPerXYZstitchesTextBox = new System.Windows.Forms.TextBox();
            this.billingDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.billCodeTextBox = new System.Windows.Forms.TextBox();
            this.xYZTextBox = new System.Windows.Forms.TextBox();
            this.stitchQuantityTextBox = new System.Windows.Forms.TextBox();
            this.invoiceToTextBox = new System.Windows.Forms.TextBox();
            this.fabricLengthTextBox = new System.Windows.Forms.TextBox();
            this.designDescriptionTextBox = new System.Windows.Forms.TextBox();
            this.designNameTextBox = new System.Windows.Forms.TextBox();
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
            this.billCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.invoiceToDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.designNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.designColorDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.designDescriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stitchQuantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fabricLengthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billingDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            billingDateLabel = new System.Windows.Forms.Label();
            billCodeLabel = new System.Windows.Forms.Label();
            xYZLabel = new System.Windows.Forms.Label();
            stitchQuantityLabel = new System.Windows.Forms.Label();
            invoiceToLabel = new System.Windows.Forms.Label();
            designDescriptionLabel = new System.Windows.Forms.Label();
            fabricLengthLabel = new System.Windows.Forms.Label();
            designNameLabel = new System.Windows.Forms.Label();
            costPerXYZstitchesLabel = new System.Windows.Forms.Label();
            designColorLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.ucPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).BeginInit();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // billingDateLabel
            // 
            billingDateLabel.AutoSize = true;
            billingDateLabel.Location = new System.Drawing.Point(372, 9);
            billingDateLabel.Name = "billingDateLabel";
            billingDateLabel.Size = new System.Drawing.Size(63, 13);
            billingDateLabel.TabIndex = 27;
            billingDateLabel.Text = "Billing Date:";
            // 
            // billCodeLabel
            // 
            billCodeLabel.AutoSize = true;
            billCodeLabel.Location = new System.Drawing.Point(57, 10);
            billCodeLabel.Name = "billCodeLabel";
            billCodeLabel.Size = new System.Drawing.Size(51, 13);
            billCodeLabel.TabIndex = 25;
            billCodeLabel.Text = "Bill Code:";
            // 
            // xYZLabel
            // 
            xYZLabel.AutoSize = true;
            xYZLabel.Location = new System.Drawing.Point(58, 150);
            xYZLabel.Name = "xYZLabel";
            xYZLabel.Size = new System.Drawing.Size(50, 13);
            xYZLabel.TabIndex = 45;
            xYZLabel.Text = "Cost Per:";
            // 
            // stitchQuantityLabel
            // 
            stitchQuantityLabel.AutoSize = true;
            stitchQuantityLabel.Location = new System.Drawing.Point(29, 94);
            stitchQuantityLabel.Name = "stitchQuantityLabel";
            stitchQuantityLabel.Size = new System.Drawing.Size(79, 13);
            stitchQuantityLabel.TabIndex = 43;
            stitchQuantityLabel.Text = "Stitch Quantity:";
            // 
            // invoiceToLabel
            // 
            invoiceToLabel.AutoSize = true;
            invoiceToLabel.Location = new System.Drawing.Point(47, 38);
            invoiceToLabel.Name = "invoiceToLabel";
            invoiceToLabel.Size = new System.Drawing.Size(61, 13);
            invoiceToLabel.TabIndex = 39;
            invoiceToLabel.Text = "Invoice To:";
            // 
            // designDescriptionLabel
            // 
            designDescriptionLabel.AutoSize = true;
            designDescriptionLabel.Location = new System.Drawing.Point(9, 120);
            designDescriptionLabel.Name = "designDescriptionLabel";
            designDescriptionLabel.Size = new System.Drawing.Size(99, 13);
            designDescriptionLabel.TabIndex = 33;
            designDescriptionLabel.Text = "Design Description:";
            // 
            // fabricLengthLabel
            // 
            fabricLengthLabel.AutoSize = true;
            fabricLengthLabel.Location = new System.Drawing.Point(360, 65);
            fabricLengthLabel.Name = "fabricLengthLabel";
            fabricLengthLabel.Size = new System.Drawing.Size(75, 13);
            fabricLengthLabel.TabIndex = 37;
            fabricLengthLabel.Text = "Fabric Length:";
            // 
            // designNameLabel
            // 
            designNameLabel.AutoSize = true;
            designNameLabel.Location = new System.Drawing.Point(34, 66);
            designNameLabel.Name = "designNameLabel";
            designNameLabel.Size = new System.Drawing.Size(74, 13);
            designNameLabel.TabIndex = 35;
            designNameLabel.Text = "Design Name:";
            // 
            // costPerXYZstitchesLabel
            // 
            costPerXYZstitchesLabel.AutoSize = true;
            costPerXYZstitchesLabel.Location = new System.Drawing.Point(195, 150);
            costPerXYZstitchesLabel.Name = "costPerXYZstitchesLabel";
            costPerXYZstitchesLabel.Size = new System.Drawing.Size(63, 13);
            costPerXYZstitchesLabel.TabIndex = 29;
            costPerXYZstitchesLabel.Text = "Stitches are";
            // 
            // designColorLabel
            // 
            designColorLabel.AutoSize = true;
            designColorLabel.Location = new System.Drawing.Point(365, 37);
            designColorLabel.Name = "designColorLabel";
            designColorLabel.Size = new System.Drawing.Size(70, 13);
            designColorLabel.TabIndex = 31;
            designColorLabel.Text = "Design Color:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(360, 93);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(101, 17);
            label1.TabIndex = 81;
            label1.Text = "Cost Per Yard:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(360, 121);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(112, 17);
            label2.TabIndex = 81;
            label2.Text = "Cost Per Round:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(360, 149);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(79, 17);
            label4.TabIndex = 81;
            label4.Text = "Total Cost:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ucPanel);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(784, 202);
            this.panel1.TabIndex = 33;
            // 
            // ucPanel
            // 
            this.ucPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ucPanel.BackColor = System.Drawing.Color.Transparent;
            this.ucPanel.Controls.Add(this.lblTotalCost);
            this.ucPanel.Controls.Add(this.lblCostPerRound);
            this.ucPanel.Controls.Add(this.lblCostPerYard);
            this.ucPanel.Controls.Add(label4);
            this.ucPanel.Controls.Add(label2);
            this.ucPanel.Controls.Add(label1);
            this.ucPanel.Controls.Add(designColorLabel);
            this.ucPanel.Controls.Add(costPerXYZstitchesLabel);
            this.ucPanel.Controls.Add(this.designColorTextBox);
            this.ucPanel.Controls.Add(billingDateLabel);
            this.ucPanel.Controls.Add(this.costPerXYZstitchesTextBox);
            this.ucPanel.Controls.Add(billCodeLabel);
            this.ucPanel.Controls.Add(this.billingDateDateTimePicker);
            this.ucPanel.Controls.Add(this.billCodeTextBox);
            this.ucPanel.Controls.Add(this.xYZTextBox);
            this.ucPanel.Controls.Add(xYZLabel);
            this.ucPanel.Controls.Add(this.stitchQuantityTextBox);
            this.ucPanel.Controls.Add(stitchQuantityLabel);
            this.ucPanel.Controls.Add(this.invoiceToTextBox);
            this.ucPanel.Controls.Add(invoiceToLabel);
            this.ucPanel.Controls.Add(this.fabricLengthTextBox);
            this.ucPanel.Controls.Add(designDescriptionLabel);
            this.ucPanel.Controls.Add(fabricLengthLabel);
            this.ucPanel.Controls.Add(this.designDescriptionTextBox);
            this.ucPanel.Controls.Add(this.designNameTextBox);
            this.ucPanel.Controls.Add(designNameLabel);
            this.ucPanel.Location = new System.Drawing.Point(54, 12);
            this.ucPanel.Name = "ucPanel";
            this.ucPanel.Size = new System.Drawing.Size(676, 178);
            this.ucPanel.TabIndex = 25;
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCost.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "TotalAmount", true));
            this.lblTotalCost.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.Location = new System.Drawing.Point(487, 149);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(173, 17);
            this.lblTotalCost.TabIndex = 82;
            this.lblTotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // billingBindingSource
            // 
            this.billingBindingSource.DataSource = typeof(ChMME.BO.Billing);
            // 
            // lblCostPerRound
            // 
            this.lblCostPerRound.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCostPerRound.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerRound", true));
            this.lblCostPerRound.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPerRound.Location = new System.Drawing.Point(487, 121);
            this.lblCostPerRound.Name = "lblCostPerRound";
            this.lblCostPerRound.Size = new System.Drawing.Size(173, 17);
            this.lblCostPerRound.TabIndex = 82;
            this.lblCostPerRound.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCostPerYard
            // 
            this.lblCostPerYard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCostPerYard.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerYard", true));
            this.lblCostPerYard.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPerYard.Location = new System.Drawing.Point(487, 93);
            this.lblCostPerYard.Name = "lblCostPerYard";
            this.lblCostPerYard.Size = new System.Drawing.Size(173, 17);
            this.lblCostPerYard.TabIndex = 82;
            this.lblCostPerYard.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // designColorTextBox
            // 
            this.designColorTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignColor", true));
            this.designColorTextBox.Location = new System.Drawing.Point(443, 33);
            this.designColorTextBox.MaxLength = 50;
            this.designColorTextBox.Name = "designColorTextBox";
            this.designColorTextBox.Size = new System.Drawing.Size(221, 20);
            this.designColorTextBox.TabIndex = 25;
            // 
            // costPerXYZstitchesTextBox
            // 
            this.costPerXYZstitchesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerXYZstitches", true));
            this.costPerXYZstitchesTextBox.Location = new System.Drawing.Point(264, 146);
            this.costPerXYZstitchesTextBox.MaxLength = 12;
            this.costPerXYZstitchesTextBox.Name = "costPerXYZstitchesTextBox";
            this.costPerXYZstitchesTextBox.Size = new System.Drawing.Size(71, 20);
            this.costPerXYZstitchesTextBox.TabIndex = 50;
            // 
            // billingDateDateTimePicker
            // 
            this.billingDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.billingBindingSource, "BillingDate", true));
            this.billingDateDateTimePicker.Location = new System.Drawing.Point(443, 5);
            this.billingDateDateTimePicker.Name = "billingDateDateTimePicker";
            this.billingDateDateTimePicker.Size = new System.Drawing.Size(221, 20);
            this.billingDateDateTimePicker.TabIndex = 15;
            // 
            // billCodeTextBox
            // 
            this.billCodeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "BillCode", true));
            this.billCodeTextBox.Location = new System.Drawing.Point(114, 6);
            this.billCodeTextBox.MaxLength = 8;
            this.billCodeTextBox.Name = "billCodeTextBox";
            this.billCodeTextBox.Size = new System.Drawing.Size(221, 20);
            this.billCodeTextBox.TabIndex = 5;
            // 
            // xYZTextBox
            // 
            this.xYZTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "XYZ", true));
            this.xYZTextBox.Location = new System.Drawing.Point(114, 146);
            this.xYZTextBox.MaxLength = 12;
            this.xYZTextBox.Name = "xYZTextBox";
            this.xYZTextBox.Size = new System.Drawing.Size(75, 20);
            this.xYZTextBox.TabIndex = 45;
            // 
            // stitchQuantityTextBox
            // 
            this.stitchQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "StitchQuantity", true));
            this.stitchQuantityTextBox.Location = new System.Drawing.Point(114, 90);
            this.stitchQuantityTextBox.MaxLength = 12;
            this.stitchQuantityTextBox.Name = "stitchQuantityTextBox";
            this.stitchQuantityTextBox.Size = new System.Drawing.Size(221, 20);
            this.stitchQuantityTextBox.TabIndex = 30;
            // 
            // invoiceToTextBox
            // 
            this.invoiceToTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "InvoiceTo", true));
            this.invoiceToTextBox.Location = new System.Drawing.Point(114, 34);
            this.invoiceToTextBox.MaxLength = 50;
            this.invoiceToTextBox.Name = "invoiceToTextBox";
            this.invoiceToTextBox.Size = new System.Drawing.Size(221, 20);
            this.invoiceToTextBox.TabIndex = 10;
            // 
            // fabricLengthTextBox
            // 
            this.fabricLengthTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "FabricLength", true));
            this.fabricLengthTextBox.Location = new System.Drawing.Point(443, 61);
            this.fabricLengthTextBox.MaxLength = 5;
            this.fabricLengthTextBox.Name = "fabricLengthTextBox";
            this.fabricLengthTextBox.Size = new System.Drawing.Size(221, 20);
            this.fabricLengthTextBox.TabIndex = 35;
            // 
            // designDescriptionTextBox
            // 
            this.designDescriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignDescription", true));
            this.designDescriptionTextBox.Location = new System.Drawing.Point(114, 118);
            this.designDescriptionTextBox.MaxLength = 250;
            this.designDescriptionTextBox.Name = "designDescriptionTextBox";
            this.designDescriptionTextBox.Size = new System.Drawing.Size(221, 20);
            this.designDescriptionTextBox.TabIndex = 40;
            // 
            // designNameTextBox
            // 
            this.designNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignName", true));
            this.designNameTextBox.Location = new System.Drawing.Point(114, 62);
            this.designNameTextBox.MaxLength = 250;
            this.designNameTextBox.Name = "designNameTextBox";
            this.designNameTextBox.Size = new System.Drawing.Size(221, 20);
            this.designNameTextBox.TabIndex = 20;
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Location = new System.Drawing.Point(0, 252);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Size = new System.Drawing.Size(784, 298);
            this.gbSearchResult.TabIndex = 39;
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
            this.billCodeDataGridViewTextBoxColumn,
            this.invoiceToDataGridViewTextBoxColumn,
            this.designNameDataGridViewTextBoxColumn,
            this.designColorDataGridViewTextBoxColumn,
            this.designDescriptionDataGridViewTextBoxColumn,
            this.stitchQuantityDataGridViewTextBoxColumn,
            this.fabricLengthDataGridViewTextBoxColumn,
            this.billingDateDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.billingBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(3, 16);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(778, 279);
            this.grdSearch.TabIndex = 0;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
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
            this.tsStandardBar.Size = new System.Drawing.Size(784, 44);
            this.tsStandardBar.TabIndex = 40;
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
            this.tslblFormName.Size = new System.Drawing.Size(71, 41);
            this.tslblFormName.Text = "Billing";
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
            // billCodeDataGridViewTextBoxColumn
            // 
            this.billCodeDataGridViewTextBoxColumn.DataPropertyName = "BillCode";
            this.billCodeDataGridViewTextBoxColumn.HeaderText = "Bill Code";
            this.billCodeDataGridViewTextBoxColumn.Name = "billCodeDataGridViewTextBoxColumn";
            this.billCodeDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // invoiceToDataGridViewTextBoxColumn
            // 
            this.invoiceToDataGridViewTextBoxColumn.DataPropertyName = "InvoiceTo";
            this.invoiceToDataGridViewTextBoxColumn.HeaderText = "Invoice To";
            this.invoiceToDataGridViewTextBoxColumn.Name = "invoiceToDataGridViewTextBoxColumn";
            this.invoiceToDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // designNameDataGridViewTextBoxColumn
            // 
            this.designNameDataGridViewTextBoxColumn.DataPropertyName = "DesignName";
            this.designNameDataGridViewTextBoxColumn.HeaderText = "Design Name";
            this.designNameDataGridViewTextBoxColumn.Name = "designNameDataGridViewTextBoxColumn";
            this.designNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // designColorDataGridViewTextBoxColumn
            // 
            this.designColorDataGridViewTextBoxColumn.DataPropertyName = "DesignColor";
            this.designColorDataGridViewTextBoxColumn.HeaderText = "Design Color";
            this.designColorDataGridViewTextBoxColumn.Name = "designColorDataGridViewTextBoxColumn";
            this.designColorDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // designDescriptionDataGridViewTextBoxColumn
            // 
            this.designDescriptionDataGridViewTextBoxColumn.DataPropertyName = "DesignDescription";
            this.designDescriptionDataGridViewTextBoxColumn.HeaderText = "Design Description";
            this.designDescriptionDataGridViewTextBoxColumn.Name = "designDescriptionDataGridViewTextBoxColumn";
            this.designDescriptionDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // stitchQuantityDataGridViewTextBoxColumn
            // 
            this.stitchQuantityDataGridViewTextBoxColumn.DataPropertyName = "StitchQuantity";
            this.stitchQuantityDataGridViewTextBoxColumn.HeaderText = "Stitch Quantity";
            this.stitchQuantityDataGridViewTextBoxColumn.Name = "stitchQuantityDataGridViewTextBoxColumn";
            this.stitchQuantityDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fabricLengthDataGridViewTextBoxColumn
            // 
            this.fabricLengthDataGridViewTextBoxColumn.DataPropertyName = "FabricLength";
            this.fabricLengthDataGridViewTextBoxColumn.HeaderText = "Fabric Length";
            this.fabricLengthDataGridViewTextBoxColumn.Name = "fabricLengthDataGridViewTextBoxColumn";
            this.fabricLengthDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingDateDataGridViewTextBoxColumn
            // 
            this.billingDateDataGridViewTextBoxColumn.DataPropertyName = "BillingDate";
            this.billingDateDataGridViewTextBoxColumn.HeaderText = "Billing Date";
            this.billingDateDataGridViewTextBoxColumn.Name = "billingDateDataGridViewTextBoxColumn";
            this.billingDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // frmBilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 562);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmBilling";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Billing";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmBilling_FormClosing);
            this.Load += new System.EventHandler(this.frmBilling_Load);
            this.panel1.ResumeLayout(false);
            this.ucPanel.ResumeLayout(false);
            this.ucPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).EndInit();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.Panel ucPanel;
        private System.Windows.Forms.BindingSource billingBindingSource;
        private System.Windows.Forms.TextBox costPerXYZstitchesTextBox;
        private System.Windows.Forms.DateTimePicker billingDateDateTimePicker;
        private System.Windows.Forms.TextBox billCodeTextBox;
        private System.Windows.Forms.TextBox xYZTextBox;
        private System.Windows.Forms.TextBox stitchQuantityTextBox;
        private System.Windows.Forms.TextBox invoiceToTextBox;
        private System.Windows.Forms.TextBox fabricLengthTextBox;
        private System.Windows.Forms.TextBox designDescriptionTextBox;
        private System.Windows.Forms.TextBox designNameTextBox;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.TextBox designColorTextBox;
        private System.Windows.Forms.Label lblCostPerYard;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblCostPerRound;
        private System.Windows.Forms.DataGridViewTextBoxColumn billCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceToDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designColorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designDescriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stitchQuantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fabricLengthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn billingDateDataGridViewTextBoxColumn;


    }
}