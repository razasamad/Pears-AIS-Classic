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
            System.Windows.Forms.Label billNumberLabel;
            System.Windows.Forms.Label costPerRoundLabel;
            System.Windows.Forms.Label costPerThousandStitchesLabel;
            System.Windows.Forms.Label costPerYardLabel;
            System.Windows.Forms.Label designColorLabel;
            System.Windows.Forms.Label designDescriptionLabel;
            System.Windows.Forms.Label designNameLabel;
            System.Windows.Forms.Label designNumberLabel;
            System.Windows.Forms.Label fabricLengthLabel;
            System.Windows.Forms.Label fabricNameLabel;
            System.Windows.Forms.Label partyNameLabel;
            System.Windows.Forms.Label stitchQuantityLabel;
            System.Windows.Forms.Label totalCostLabel;
            System.Windows.Forms.Label totalRoundsLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBilling));
            this.panel1 = new System.Windows.Forms.Panel();
            this.galaCheckBox = new System.Windows.Forms.CheckBox();
            this.dopattaCheckBox = new System.Windows.Forms.CheckBox();
            this.damanCheckBox = new System.Windows.Forms.CheckBox();
            this.backCheckBox = new System.Windows.Forms.CheckBox();
            this.frontCheckBox = new System.Windows.Forms.CheckBox();
            this.billingDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.billNumberTextBox = new System.Windows.Forms.TextBox();
            this.costPerRoundTextBox = new System.Windows.Forms.TextBox();
            this.costPerThousandStitchesTextBox = new System.Windows.Forms.TextBox();
            this.costPerYardTextBox = new System.Windows.Forms.TextBox();
            this.designColorTextBox = new System.Windows.Forms.TextBox();
            this.designNameTextBox = new System.Windows.Forms.TextBox();
            this.designNumberTextBox = new System.Windows.Forms.TextBox();
            this.fabricLengthTextBox = new System.Windows.Forms.TextBox();
            this.fabricNameTextBox = new System.Windows.Forms.TextBox();
            this.partyNameTextBox = new System.Windows.Forms.TextBox();
            this.stitchQuantityTextBox = new System.Windows.Forms.TextBox();
            this.totalCostTextBox = new System.Windows.Forms.TextBox();
            this.totalRoundsTextBox = new System.Windows.Forms.TextBox();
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
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.partyNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fabricNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.costPerThousandStitchesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalRoundsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalCostDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            billingDateLabel = new System.Windows.Forms.Label();
            billNumberLabel = new System.Windows.Forms.Label();
            costPerRoundLabel = new System.Windows.Forms.Label();
            costPerThousandStitchesLabel = new System.Windows.Forms.Label();
            costPerYardLabel = new System.Windows.Forms.Label();
            designColorLabel = new System.Windows.Forms.Label();
            designDescriptionLabel = new System.Windows.Forms.Label();
            designNameLabel = new System.Windows.Forms.Label();
            designNumberLabel = new System.Windows.Forms.Label();
            fabricLengthLabel = new System.Windows.Forms.Label();
            fabricNameLabel = new System.Windows.Forms.Label();
            partyNameLabel = new System.Windows.Forms.Label();
            stitchQuantityLabel = new System.Windows.Forms.Label();
            totalCostLabel = new System.Windows.Forms.Label();
            totalRoundsLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // billingDateLabel
            // 
            billingDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            billingDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            billingDateLabel.Location = new System.Drawing.Point(165, 52);
            billingDateLabel.Name = "billingDateLabel";
            billingDateLabel.Size = new System.Drawing.Size(79, 16);
            billingDateLabel.TabIndex = 33;
            billingDateLabel.Text = "Billing Date:";
            billingDateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // billNumberLabel
            // 
            billNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            billNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            billNumberLabel.Location = new System.Drawing.Point(106, 14);
            billNumberLabel.Name = "billNumberLabel";
            billNumberLabel.Size = new System.Drawing.Size(138, 16);
            billNumberLabel.TabIndex = 35;
            billNumberLabel.Text = "Bill Number:";
            billNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // costPerRoundLabel
            // 
            costPerRoundLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            costPerRoundLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            costPerRoundLabel.Location = new System.Drawing.Point(612, 204);
            costPerRoundLabel.Name = "costPerRoundLabel";
            costPerRoundLabel.Size = new System.Drawing.Size(105, 16);
            costPerRoundLabel.TabIndex = 37;
            costPerRoundLabel.Text = "Cost Per Round:";
            costPerRoundLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // costPerThousandStitchesLabel
            // 
            costPerThousandStitchesLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            costPerThousandStitchesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            costPerThousandStitchesLabel.Location = new System.Drawing.Point(541, 128);
            costPerThousandStitchesLabel.Name = "costPerThousandStitchesLabel";
            costPerThousandStitchesLabel.Size = new System.Drawing.Size(176, 16);
            costPerThousandStitchesLabel.TabIndex = 39;
            costPerThousandStitchesLabel.Text = "Cost Per Thousand Stitches:";
            costPerThousandStitchesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // costPerYardLabel
            // 
            costPerYardLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            costPerYardLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            costPerYardLabel.Location = new System.Drawing.Point(623, 166);
            costPerYardLabel.Name = "costPerYardLabel";
            costPerYardLabel.Size = new System.Drawing.Size(94, 16);
            costPerYardLabel.TabIndex = 41;
            costPerYardLabel.Text = "Cost Per Yard:";
            costPerYardLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // designColorLabel
            // 
            designColorLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designColorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designColorLabel.Location = new System.Drawing.Point(155, 204);
            designColorLabel.Name = "designColorLabel";
            designColorLabel.Size = new System.Drawing.Size(89, 16);
            designColorLabel.TabIndex = 43;
            designColorLabel.Text = "Design Color:";
            designColorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // designDescriptionLabel
            // 
            designDescriptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designDescriptionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designDescriptionLabel.Location = new System.Drawing.Point(119, 242);
            designDescriptionLabel.Name = "designDescriptionLabel";
            designDescriptionLabel.Size = new System.Drawing.Size(125, 16);
            designDescriptionLabel.TabIndex = 45;
            designDescriptionLabel.Text = "Design Description:";
            designDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // designNameLabel
            // 
            designNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designNameLabel.Location = new System.Drawing.Point(150, 128);
            designNameLabel.Name = "designNameLabel";
            designNameLabel.Size = new System.Drawing.Size(94, 16);
            designNameLabel.TabIndex = 47;
            designNameLabel.Text = "Design Name:";
            designNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // designNumberLabel
            // 
            designNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designNumberLabel.Location = new System.Drawing.Point(139, 166);
            designNumberLabel.Name = "designNumberLabel";
            designNumberLabel.Size = new System.Drawing.Size(105, 16);
            designNumberLabel.TabIndex = 49;
            designNumberLabel.Text = "Design Number:";
            designNumberLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // fabricLengthLabel
            // 
            fabricLengthLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            fabricLengthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fabricLengthLabel.Location = new System.Drawing.Point(625, 52);
            fabricLengthLabel.Name = "fabricLengthLabel";
            fabricLengthLabel.Size = new System.Drawing.Size(92, 16);
            fabricLengthLabel.TabIndex = 51;
            fabricLengthLabel.Text = "Fabric Length:";
            fabricLengthLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // fabricNameLabel
            // 
            fabricNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            fabricNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fabricNameLabel.Location = new System.Drawing.Point(624, 17);
            fabricNameLabel.Name = "fabricNameLabel";
            fabricNameLabel.Size = new System.Drawing.Size(89, 16);
            fabricNameLabel.TabIndex = 53;
            fabricNameLabel.Text = "Fabric Name:";
            fabricNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // partyNameLabel
            // 
            partyNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            partyNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            partyNameLabel.Location = new System.Drawing.Point(104, 90);
            partyNameLabel.Name = "partyNameLabel";
            partyNameLabel.Size = new System.Drawing.Size(140, 16);
            partyNameLabel.TabIndex = 55;
            partyNameLabel.Text = "Party Name:";
            partyNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // stitchQuantityLabel
            // 
            stitchQuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            stitchQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            stitchQuantityLabel.Location = new System.Drawing.Point(623, 90);
            stitchQuantityLabel.Name = "stitchQuantityLabel";
            stitchQuantityLabel.Size = new System.Drawing.Size(94, 16);
            stitchQuantityLabel.TabIndex = 59;
            stitchQuantityLabel.Text = "Stitch Quantity:";
            stitchQuantityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // totalCostLabel
            // 
            totalCostLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            totalCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            totalCostLabel.Location = new System.Drawing.Point(645, 280);
            totalCostLabel.Name = "totalCostLabel";
            totalCostLabel.Size = new System.Drawing.Size(72, 16);
            totalCostLabel.TabIndex = 61;
            totalCostLabel.Text = "Total Cost:";
            totalCostLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // totalRoundsLabel
            // 
            totalRoundsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            totalRoundsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            totalRoundsLabel.Location = new System.Drawing.Point(625, 242);
            totalRoundsLabel.Name = "totalRoundsLabel";
            totalRoundsLabel.Size = new System.Drawing.Size(92, 16);
            totalRoundsLabel.TabIndex = 63;
            totalRoundsLabel.Text = "Total Rounds:";
            totalRoundsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.galaCheckBox);
            this.panel1.Controls.Add(this.dopattaCheckBox);
            this.panel1.Controls.Add(this.damanCheckBox);
            this.panel1.Controls.Add(this.backCheckBox);
            this.panel1.Controls.Add(this.frontCheckBox);
            this.panel1.Controls.Add(billingDateLabel);
            this.panel1.Controls.Add(this.billingDateDateTimePicker);
            this.panel1.Controls.Add(billNumberLabel);
            this.panel1.Controls.Add(this.billNumberTextBox);
            this.panel1.Controls.Add(costPerRoundLabel);
            this.panel1.Controls.Add(this.costPerRoundTextBox);
            this.panel1.Controls.Add(costPerThousandStitchesLabel);
            this.panel1.Controls.Add(this.costPerThousandStitchesTextBox);
            this.panel1.Controls.Add(costPerYardLabel);
            this.panel1.Controls.Add(this.costPerYardTextBox);
            this.panel1.Controls.Add(designColorLabel);
            this.panel1.Controls.Add(this.designColorTextBox);
            this.panel1.Controls.Add(designDescriptionLabel);
            this.panel1.Controls.Add(designNameLabel);
            this.panel1.Controls.Add(this.designNameTextBox);
            this.panel1.Controls.Add(designNumberLabel);
            this.panel1.Controls.Add(this.designNumberTextBox);
            this.panel1.Controls.Add(fabricLengthLabel);
            this.panel1.Controls.Add(this.fabricLengthTextBox);
            this.panel1.Controls.Add(fabricNameLabel);
            this.panel1.Controls.Add(this.fabricNameTextBox);
            this.panel1.Controls.Add(partyNameLabel);
            this.panel1.Controls.Add(this.partyNameTextBox);
            this.panel1.Controls.Add(stitchQuantityLabel);
            this.panel1.Controls.Add(this.stitchQuantityTextBox);
            this.panel1.Controls.Add(totalCostLabel);
            this.panel1.Controls.Add(this.totalCostTextBox);
            this.panel1.Controls.Add(totalRoundsLabel);
            this.panel1.Controls.Add(this.totalRoundsTextBox);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 310);
            this.panel1.TabIndex = 33;
            // 
            // galaCheckBox
            // 
            this.galaCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.galaCheckBox.AutoSize = true;
            this.galaCheckBox.Location = new System.Drawing.Point(264, 271);
            this.galaCheckBox.Name = "galaCheckBox";
            this.galaCheckBox.Size = new System.Drawing.Size(48, 17);
            this.galaCheckBox.TabIndex = 82;
            this.galaCheckBox.Text = "Gala";
            this.galaCheckBox.UseVisualStyleBackColor = true;
            // 
            // dopattaCheckBox
            // 
            this.dopattaCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dopattaCheckBox.AutoSize = true;
            this.dopattaCheckBox.Location = new System.Drawing.Point(324, 271);
            this.dopattaCheckBox.Name = "dopattaCheckBox";
            this.dopattaCheckBox.Size = new System.Drawing.Size(64, 17);
            this.dopattaCheckBox.TabIndex = 83;
            this.dopattaCheckBox.Text = "Dopatta";
            this.dopattaCheckBox.UseVisualStyleBackColor = true;
            // 
            // damanCheckBox
            // 
            this.damanCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.damanCheckBox.AutoSize = true;
            this.damanCheckBox.Location = new System.Drawing.Point(381, 242);
            this.damanCheckBox.Name = "damanCheckBox";
            this.damanCheckBox.Size = new System.Drawing.Size(60, 17);
            this.damanCheckBox.TabIndex = 81;
            this.damanCheckBox.Text = "Daman";
            this.damanCheckBox.UseVisualStyleBackColor = true;
            // 
            // backCheckBox
            // 
            this.backCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.backCheckBox.AutoSize = true;
            this.backCheckBox.Location = new System.Drawing.Point(324, 242);
            this.backCheckBox.Name = "backCheckBox";
            this.backCheckBox.Size = new System.Drawing.Size(51, 17);
            this.backCheckBox.TabIndex = 79;
            this.backCheckBox.Text = "Back";
            this.backCheckBox.UseVisualStyleBackColor = true;
            // 
            // frontCheckBox
            // 
            this.frontCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.frontCheckBox.AutoSize = true;
            this.frontCheckBox.Location = new System.Drawing.Point(264, 242);
            this.frontCheckBox.Name = "frontCheckBox";
            this.frontCheckBox.Size = new System.Drawing.Size(50, 17);
            this.frontCheckBox.TabIndex = 80;
            this.frontCheckBox.Text = "Front";
            this.frontCheckBox.UseVisualStyleBackColor = true;
            // 
            // billingDateDateTimePicker
            // 
            this.billingDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.billingDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.billingBindingSource, "BillingDate", true));
            this.billingDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.billingDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.billingDateDateTimePicker.Location = new System.Drawing.Point(264, 49);
            this.billingDateDateTimePicker.Name = "billingDateDateTimePicker";
            this.billingDateDateTimePicker.Size = new System.Drawing.Size(160, 22);
            this.billingDateDateTimePicker.TabIndex = 34;
            // 
            // billNumberTextBox
            // 
            this.billNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.billNumberTextBox.BackColor = System.Drawing.Color.Khaki;
            this.billNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "BillNumber", true));
            this.billNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.billNumberTextBox.Location = new System.Drawing.Point(264, 11);
            this.billNumberTextBox.Name = "billNumberTextBox";
            this.billNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.billNumberTextBox.TabIndex = 36;
            // 
            // costPerRoundTextBox
            // 
            this.costPerRoundTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerRoundTextBox.BackColor = System.Drawing.Color.White;
            this.costPerRoundTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerRoundTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerRound", true));
            this.costPerRoundTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerRoundTextBox.Location = new System.Drawing.Point(733, 201);
            this.costPerRoundTextBox.Name = "costPerRoundTextBox";
            this.costPerRoundTextBox.ReadOnly = true;
            this.costPerRoundTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerRoundTextBox.TabIndex = 38;
            // 
            // costPerThousandStitchesTextBox
            // 
            this.costPerThousandStitchesTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerThousandStitchesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerThousandStitches", true));
            this.costPerThousandStitchesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerThousandStitchesTextBox.Location = new System.Drawing.Point(733, 125);
            this.costPerThousandStitchesTextBox.Name = "costPerThousandStitchesTextBox";
            this.costPerThousandStitchesTextBox.Size = new System.Drawing.Size(160, 22);
            this.costPerThousandStitchesTextBox.TabIndex = 40;
            // 
            // costPerYardTextBox
            // 
            this.costPerYardTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerYardTextBox.BackColor = System.Drawing.Color.White;
            this.costPerYardTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerYardTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerYard", true));
            this.costPerYardTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerYardTextBox.Location = new System.Drawing.Point(733, 163);
            this.costPerYardTextBox.Name = "costPerYardTextBox";
            this.costPerYardTextBox.ReadOnly = true;
            this.costPerYardTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerYardTextBox.TabIndex = 42;
            // 
            // designColorTextBox
            // 
            this.designColorTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designColorTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignColor", true));
            this.designColorTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designColorTextBox.Location = new System.Drawing.Point(264, 201);
            this.designColorTextBox.Name = "designColorTextBox";
            this.designColorTextBox.Size = new System.Drawing.Size(160, 22);
            this.designColorTextBox.TabIndex = 44;
            // 
            // designNameTextBox
            // 
            this.designNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignName", true));
            this.designNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNameTextBox.Location = new System.Drawing.Point(264, 125);
            this.designNameTextBox.Name = "designNameTextBox";
            this.designNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.designNameTextBox.TabIndex = 48;
            // 
            // designNumberTextBox
            // 
            this.designNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "DesignNumber", true));
            this.designNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNumberTextBox.Location = new System.Drawing.Point(264, 163);
            this.designNumberTextBox.Name = "designNumberTextBox";
            this.designNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.designNumberTextBox.TabIndex = 50;
            // 
            // fabricLengthTextBox
            // 
            this.fabricLengthTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fabricLengthTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "FabricLength", true));
            this.fabricLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fabricLengthTextBox.Location = new System.Drawing.Point(733, 49);
            this.fabricLengthTextBox.Name = "fabricLengthTextBox";
            this.fabricLengthTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricLengthTextBox.TabIndex = 52;
            // 
            // fabricNameTextBox
            // 
            this.fabricNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fabricNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "FabricName", true));
            this.fabricNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fabricNameTextBox.Location = new System.Drawing.Point(733, 14);
            this.fabricNameTextBox.Name = "fabricNameTextBox";
            this.fabricNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricNameTextBox.TabIndex = 54;
            // 
            // partyNameTextBox
            // 
            this.partyNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextBox.BackColor = System.Drawing.Color.Khaki;
            this.partyNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "PartyName", true));
            this.partyNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partyNameTextBox.Location = new System.Drawing.Point(264, 87);
            this.partyNameTextBox.Name = "partyNameTextBox";
            this.partyNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.partyNameTextBox.TabIndex = 56;
            // 
            // stitchQuantityTextBox
            // 
            this.stitchQuantityTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.stitchQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "StitchQuantity", true));
            this.stitchQuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchQuantityTextBox.Location = new System.Drawing.Point(733, 87);
            this.stitchQuantityTextBox.Name = "stitchQuantityTextBox";
            this.stitchQuantityTextBox.Size = new System.Drawing.Size(160, 22);
            this.stitchQuantityTextBox.TabIndex = 60;
            // 
            // totalCostTextBox
            // 
            this.totalCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalCostTextBox.BackColor = System.Drawing.Color.White;
            this.totalCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "TotalCost", true));
            this.totalCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalCostTextBox.Location = new System.Drawing.Point(733, 277);
            this.totalCostTextBox.Name = "totalCostTextBox";
            this.totalCostTextBox.ReadOnly = true;
            this.totalCostTextBox.Size = new System.Drawing.Size(160, 15);
            this.totalCostTextBox.TabIndex = 62;
            // 
            // totalRoundsTextBox
            // 
            this.totalRoundsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalRoundsTextBox.BackColor = System.Drawing.Color.White;
            this.totalRoundsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "TotalRounds", true));
            this.totalRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalRoundsTextBox.Location = new System.Drawing.Point(733, 239);
            this.totalRoundsTextBox.Name = "totalRoundsTextBox";
            this.totalRoundsTextBox.ReadOnly = true;
            this.totalRoundsTextBox.Size = new System.Drawing.Size(160, 15);
            this.totalRoundsTextBox.TabIndex = 64;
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
            this.dataGridViewTextBoxColumn6,
            this.billNumberDataGridViewTextBoxColumn,
            this.partyNameDataGridViewTextBoxColumn,
            this.fabricNameDataGridViewTextBoxColumn,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.costPerThousandStitchesDataGridViewTextBoxColumn,
            this.totalRoundsDataGridViewTextBoxColumn,
            this.totalCostDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.billingBindingSource;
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
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "BillingDate";
            this.dataGridViewTextBoxColumn6.HeaderText = "Billing Date";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // billNumberDataGridViewTextBoxColumn
            // 
            this.billNumberDataGridViewTextBoxColumn.DataPropertyName = "BillNumber";
            this.billNumberDataGridViewTextBoxColumn.HeaderText = "Bill #";
            this.billNumberDataGridViewTextBoxColumn.Name = "billNumberDataGridViewTextBoxColumn";
            this.billNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // partyNameDataGridViewTextBoxColumn
            // 
            this.partyNameDataGridViewTextBoxColumn.DataPropertyName = "PartyName";
            this.partyNameDataGridViewTextBoxColumn.HeaderText = "Party Name";
            this.partyNameDataGridViewTextBoxColumn.Name = "partyNameDataGridViewTextBoxColumn";
            this.partyNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fabricNameDataGridViewTextBoxColumn
            // 
            this.fabricNameDataGridViewTextBoxColumn.DataPropertyName = "FabricName";
            this.fabricNameDataGridViewTextBoxColumn.HeaderText = "Fabric Name";
            this.fabricNameDataGridViewTextBoxColumn.Name = "fabricNameDataGridViewTextBoxColumn";
            this.fabricNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "StitchQuantity";
            this.dataGridViewTextBoxColumn4.HeaderText = "Stitch Quantity";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "FabricLength";
            this.dataGridViewTextBoxColumn5.HeaderText = "FabricLength";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // costPerThousandStitchesDataGridViewTextBoxColumn
            // 
            this.costPerThousandStitchesDataGridViewTextBoxColumn.DataPropertyName = "CostPerThousandStitches";
            this.costPerThousandStitchesDataGridViewTextBoxColumn.HeaderText = "Stitch Cost";
            this.costPerThousandStitchesDataGridViewTextBoxColumn.Name = "costPerThousandStitchesDataGridViewTextBoxColumn";
            this.costPerThousandStitchesDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalRoundsDataGridViewTextBoxColumn
            // 
            this.totalRoundsDataGridViewTextBoxColumn.DataPropertyName = "TotalRounds";
            this.totalRoundsDataGridViewTextBoxColumn.HeaderText = "Total Rounds";
            this.totalRoundsDataGridViewTextBoxColumn.Name = "totalRoundsDataGridViewTextBoxColumn";
            this.totalRoundsDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalCostDataGridViewTextBoxColumn
            // 
            this.totalCostDataGridViewTextBoxColumn.DataPropertyName = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.HeaderText = "Total Cost";
            this.totalCostDataGridViewTextBoxColumn.Name = "totalCostDataGridViewTextBoxColumn";
            this.totalCostDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // billingBindingSource
            // 
            this.billingBindingSource.DataSource = typeof(ChMME.BO.Billing);
            // 
            // frmBilling
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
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
            this.panel1.PerformLayout();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).EndInit();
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
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private System.Windows.Forms.DataGridViewTextBoxColumn billCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceToDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designColorDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designDescriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stitchQuantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fabricLengthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn billingDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DateTimePicker billingDateDateTimePicker;
        private System.Windows.Forms.BindingSource billingBindingSource;
        private System.Windows.Forms.TextBox billNumberTextBox;
        private System.Windows.Forms.TextBox costPerRoundTextBox;
        private System.Windows.Forms.TextBox costPerThousandStitchesTextBox;
        private System.Windows.Forms.TextBox costPerYardTextBox;
        private System.Windows.Forms.TextBox designColorTextBox;
        private System.Windows.Forms.TextBox designNameTextBox;
        private System.Windows.Forms.TextBox designNumberTextBox;
        private System.Windows.Forms.TextBox fabricLengthTextBox;
        private System.Windows.Forms.TextBox fabricNameTextBox;
        private System.Windows.Forms.TextBox partyNameTextBox;
        private System.Windows.Forms.TextBox stitchQuantityTextBox;
        private System.Windows.Forms.TextBox totalCostTextBox;
        private System.Windows.Forms.TextBox totalRoundsTextBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn billNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn partyNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fabricNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn costPerThousandStitchesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalRoundsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalCostDataGridViewTextBoxColumn;
        private System.Windows.Forms.CheckBox galaCheckBox;
        private System.Windows.Forms.CheckBox dopattaCheckBox;
        private System.Windows.Forms.CheckBox damanCheckBox;
        private System.Windows.Forms.CheckBox backCheckBox;
        private System.Windows.Forms.CheckBox frontCheckBox;


    }
}