namespace ChMME
{
    partial class frmOrder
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
            System.Windows.Forms.Label costPerMStitchesLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label6;
            System.Windows.Forms.Label label7;
            System.Windows.Forms.Label orderCostLabel;
            System.Windows.Forms.Label orderDateLabel;
            System.Windows.Forms.Label orderNumberLabel;
            System.Windows.Forms.Label label8;
            System.Windows.Forms.Label label9;
            System.Windows.Forms.Label label10;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label fabricColorQtyLabel;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOrder));
            this.panel1 = new System.Windows.Forms.Panel();
            this.orderNumberTextBox = new System.Windows.Forms.TextBox();
            this.partyNameTextBox = new System.Windows.Forms.TextBox();
            this.designNameTextBox = new System.Windows.Forms.TextBox();
            this.designNumberTextBox = new System.Windows.Forms.TextBox();
            this.fabricLengthTextBox = new System.Windows.Forms.TextBox();
            this.fabricNameTextBox = new System.Windows.Forms.TextBox();
            this.stitchQuantityTextBox = new System.Windows.Forms.TextBox();
            this.costPerRoundTextBox = new System.Windows.Forms.TextBox();
            this.costPerYardTextBox = new System.Windows.Forms.TextBox();
            this.totalRoundsTextBox = new System.Windows.Forms.TextBox();
            this.orderCostTextBox = new System.Windows.Forms.TextBox();
            this.orderDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.fabricColorQtyTextBox = new System.Windows.Forms.TextBox();
            this.galaCheckBox = new System.Windows.Forms.CheckBox();
            this.costPerMStitchesTextBox = new System.Windows.Forms.TextBox();
            this.dopattaCheckBox = new System.Windows.Forms.CheckBox();
            this.damanCheckBox = new System.Windows.Forms.CheckBox();
            this.backCheckBox = new System.Windows.Forms.CheckBox();
            this.frontCheckBox = new System.Windows.Forms.CheckBox();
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
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderCostDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            costPerMStitchesLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            orderCostLabel = new System.Windows.Forms.Label();
            orderDateLabel = new System.Windows.Forms.Label();
            orderNumberLabel = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            fabricColorQtyLabel = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // costPerMStitchesLabel
            // 
            costPerMStitchesLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            costPerMStitchesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            costPerMStitchesLabel.Location = new System.Drawing.Point(562, 128);
            costPerMStitchesLabel.Name = "costPerMStitchesLabel";
            costPerMStitchesLabel.Size = new System.Drawing.Size(130, 22);
            costPerMStitchesLabel.TabIndex = 11;
            costPerMStitchesLabel.Text = "Cost Per 1K Stitches:";
            costPerMStitchesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(157, 241);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(130, 22);
            label1.TabIndex = 17;
            label1.Text = "Design Description:";
            label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.Location = new System.Drawing.Point(562, 204);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(130, 22);
            label3.TabIndex = 13;
            label3.Text = "Cost Per Round:";
            label3.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label4
            // 
            label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(562, 166);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(130, 22);
            label4.TabIndex = 15;
            label4.Text = "Cost Per Yard:";
            label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label6
            // 
            label6.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label6.Location = new System.Drawing.Point(562, 52);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(130, 22);
            label6.TabIndex = 88;
            label6.Text = "Fabric Length:";
            label6.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label7
            // 
            label7.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label7.Location = new System.Drawing.Point(562, 14);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(130, 22);
            label7.TabIndex = 90;
            label7.Text = "Fabric Name:";
            label7.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // orderCostLabel
            // 
            orderCostLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderCostLabel.Location = new System.Drawing.Point(562, 278);
            orderCostLabel.Name = "orderCostLabel";
            orderCostLabel.Size = new System.Drawing.Size(130, 22);
            orderCostLabel.TabIndex = 98;
            orderCostLabel.Text = "Order Cost:";
            orderCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // orderDateLabel
            // 
            orderDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderDateLabel.Location = new System.Drawing.Point(157, 52);
            orderDateLabel.Name = "orderDateLabel";
            orderDateLabel.Size = new System.Drawing.Size(130, 22);
            orderDateLabel.TabIndex = 100;
            orderDateLabel.Text = "Order Date:";
            orderDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // orderNumberLabel
            // 
            orderNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderNumberLabel.Location = new System.Drawing.Point(149, 14);
            orderNumberLabel.Name = "orderNumberLabel";
            orderNumberLabel.Size = new System.Drawing.Size(130, 22);
            orderNumberLabel.TabIndex = 102;
            orderNumberLabel.Text = "Order Number:";
            orderNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label8.Location = new System.Drawing.Point(157, 90);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(130, 22);
            label8.TabIndex = 104;
            label8.Text = "Party Name:";
            label8.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label9
            // 
            label9.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label9.Location = new System.Drawing.Point(562, 90);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(130, 22);
            label9.TabIndex = 108;
            label9.Text = "Stitch Quantity:";
            label9.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label10
            // 
            label10.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label10.Location = new System.Drawing.Point(562, 241);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(130, 22);
            label10.TabIndex = 110;
            label10.Text = "Total Rounds:";
            label10.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(157, 166);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(130, 22);
            label2.TabIndex = 19;
            label2.Text = "Design Name:";
            label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // fabricColorQtyLabel
            // 
            fabricColorQtyLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            fabricColorQtyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            fabricColorQtyLabel.Location = new System.Drawing.Point(157, 204);
            fabricColorQtyLabel.Name = "fabricColorQtyLabel";
            fabricColorQtyLabel.Size = new System.Drawing.Size(130, 22);
            fabricColorQtyLabel.TabIndex = 86;
            fabricColorQtyLabel.Text = "Fabric Color Qty:";
            fabricColorQtyLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label5
            // 
            label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label5.Location = new System.Drawing.Point(157, 128);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(130, 22);
            label5.TabIndex = 84;
            label5.Text = "Design Number:";
            label5.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.orderNumberTextBox);
            this.panel1.Controls.Add(this.partyNameTextBox);
            this.panel1.Controls.Add(this.designNameTextBox);
            this.panel1.Controls.Add(this.designNumberTextBox);
            this.panel1.Controls.Add(this.fabricLengthTextBox);
            this.panel1.Controls.Add(this.fabricNameTextBox);
            this.panel1.Controls.Add(this.stitchQuantityTextBox);
            this.panel1.Controls.Add(this.costPerRoundTextBox);
            this.panel1.Controls.Add(this.costPerYardTextBox);
            this.panel1.Controls.Add(this.totalRoundsTextBox);
            this.panel1.Controls.Add(label9);
            this.panel1.Controls.Add(label10);
            this.panel1.Controls.Add(orderCostLabel);
            this.panel1.Controls.Add(this.orderCostTextBox);
            this.panel1.Controls.Add(orderDateLabel);
            this.panel1.Controls.Add(this.orderDateDateTimePicker);
            this.panel1.Controls.Add(orderNumberLabel);
            this.panel1.Controls.Add(label8);
            this.panel1.Controls.Add(label5);
            this.panel1.Controls.Add(fabricColorQtyLabel);
            this.panel1.Controls.Add(this.fabricColorQtyTextBox);
            this.panel1.Controls.Add(label6);
            this.panel1.Controls.Add(label7);
            this.panel1.Controls.Add(costPerMStitchesLabel);
            this.panel1.Controls.Add(this.galaCheckBox);
            this.panel1.Controls.Add(this.costPerMStitchesTextBox);
            this.panel1.Controls.Add(label1);
            this.panel1.Controls.Add(this.dopattaCheckBox);
            this.panel1.Controls.Add(this.damanCheckBox);
            this.panel1.Controls.Add(label2);
            this.panel1.Controls.Add(this.backCheckBox);
            this.panel1.Controls.Add(this.frontCheckBox);
            this.panel1.Controls.Add(label3);
            this.panel1.Controls.Add(label4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 310);
            this.panel1.TabIndex = 33;
            // 
            // orderNumberTextBox
            // 
            this.orderNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderNumberTextBox.BackColor = System.Drawing.Color.Khaki;
            this.orderNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "OrderNumber", true));
            this.orderNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderNumberTextBox.Location = new System.Drawing.Point(293, 14);
            this.orderNumberTextBox.Name = "orderNumberTextBox";
            this.orderNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.orderNumberTextBox.TabIndex = 0;
            // 
            // partyNameTextBox
            // 
            this.partyNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextBox.BackColor = System.Drawing.Color.Khaki;
            this.partyNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "FabricName", true));
            this.partyNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partyNameTextBox.Location = new System.Drawing.Point(293, 90);
            this.partyNameTextBox.Name = "partyNameTextBox";
            this.partyNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.partyNameTextBox.TabIndex = 4;
            // 
            // designNameTextBox
            // 
            this.designNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "DesignName", true));
            this.designNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNameTextBox.Location = new System.Drawing.Point(293, 166);
            this.designNameTextBox.Name = "designNameTextBox";
            this.designNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.designNameTextBox.TabIndex = 8;
            // 
            // designNumberTextBox
            // 
            this.designNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "DesignNumber", true));
            this.designNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNumberTextBox.Location = new System.Drawing.Point(293, 128);
            this.designNumberTextBox.Name = "designNumberTextBox";
            this.designNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.designNumberTextBox.TabIndex = 6;
            // 
            // fabricLengthTextBox
            // 
            this.fabricLengthTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fabricLengthTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "FabricLength", true));
            this.fabricLengthTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fabricLengthTextBox.Location = new System.Drawing.Point(700, 52);
            this.fabricLengthTextBox.Name = "fabricLengthTextBox";
            this.fabricLengthTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricLengthTextBox.TabIndex = 3;
            // 
            // fabricNameTextBox
            // 
            this.fabricNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fabricNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "FabricName", true));
            this.fabricNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fabricNameTextBox.Location = new System.Drawing.Point(700, 14);
            this.fabricNameTextBox.Name = "fabricNameTextBox";
            this.fabricNameTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricNameTextBox.TabIndex = 1;
            // 
            // stitchQuantityTextBox
            // 
            this.stitchQuantityTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.stitchQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "StitchQuantity", true));
            this.stitchQuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchQuantityTextBox.Location = new System.Drawing.Point(700, 90);
            this.stitchQuantityTextBox.Name = "stitchQuantityTextBox";
            this.stitchQuantityTextBox.Size = new System.Drawing.Size(160, 22);
            this.stitchQuantityTextBox.TabIndex = 5;
            // 
            // costPerRoundTextBox
            // 
            this.costPerRoundTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerRoundTextBox.BackColor = System.Drawing.Color.White;
            this.costPerRoundTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerRoundTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerRound", true));
            this.costPerRoundTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerRoundTextBox.Location = new System.Drawing.Point(700, 204);
            this.costPerRoundTextBox.Name = "costPerRoundTextBox";
            this.costPerRoundTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerRoundTextBox.TabIndex = 112;
            // 
            // costPerYardTextBox
            // 
            this.costPerYardTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerYardTextBox.BackColor = System.Drawing.Color.White;
            this.costPerYardTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerYardTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerYard", true));
            this.costPerYardTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerYardTextBox.Location = new System.Drawing.Point(700, 166);
            this.costPerYardTextBox.Name = "costPerYardTextBox";
            this.costPerYardTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerYardTextBox.TabIndex = 113;
            // 
            // totalRoundsTextBox
            // 
            this.totalRoundsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalRoundsTextBox.BackColor = System.Drawing.Color.White;
            this.totalRoundsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "TotalRounds", true));
            this.totalRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalRoundsTextBox.Location = new System.Drawing.Point(700, 241);
            this.totalRoundsTextBox.Name = "totalRoundsTextBox";
            this.totalRoundsTextBox.Size = new System.Drawing.Size(160, 15);
            this.totalRoundsTextBox.TabIndex = 111;
            // 
            // orderCostTextBox
            // 
            this.orderCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderCostTextBox.BackColor = System.Drawing.Color.White;
            this.orderCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.orderCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "OrderCost", true));
            this.orderCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderCostTextBox.Location = new System.Drawing.Point(700, 278);
            this.orderCostTextBox.Name = "orderCostTextBox";
            this.orderCostTextBox.Size = new System.Drawing.Size(160, 15);
            this.orderCostTextBox.TabIndex = 99;
            // 
            // orderDateDateTimePicker
            // 
            this.orderDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.orderBindingSource, "OrderDate", true));
            this.orderDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.orderDateDateTimePicker.Location = new System.Drawing.Point(293, 52);
            this.orderDateDateTimePicker.Name = "orderDateDateTimePicker";
            this.orderDateDateTimePicker.Size = new System.Drawing.Size(160, 22);
            this.orderDateDateTimePicker.TabIndex = 2;
            // 
            // fabricColorQtyTextBox
            // 
            this.fabricColorQtyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.fabricColorQtyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "FabricColorQty", true));
            this.fabricColorQtyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fabricColorQtyTextBox.Location = new System.Drawing.Point(293, 204);
            this.fabricColorQtyTextBox.Name = "fabricColorQtyTextBox";
            this.fabricColorQtyTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricColorQtyTextBox.TabIndex = 9;
            // 
            // galaCheckBox
            // 
            this.galaCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.galaCheckBox.AutoSize = true;
            this.galaCheckBox.Location = new System.Drawing.Point(293, 270);
            this.galaCheckBox.Name = "galaCheckBox";
            this.galaCheckBox.Size = new System.Drawing.Size(48, 17);
            this.galaCheckBox.TabIndex = 13;
            this.galaCheckBox.Text = "Gala";
            this.galaCheckBox.UseVisualStyleBackColor = true;
            // 
            // costPerMStitchesTextBox
            // 
            this.costPerMStitchesTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerMStitchesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerMStitches", true));
            this.costPerMStitchesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerMStitchesTextBox.Location = new System.Drawing.Point(700, 128);
            this.costPerMStitchesTextBox.Name = "costPerMStitchesTextBox";
            this.costPerMStitchesTextBox.Size = new System.Drawing.Size(160, 22);
            this.costPerMStitchesTextBox.TabIndex = 7;
            // 
            // dopattaCheckBox
            // 
            this.dopattaCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dopattaCheckBox.AutoSize = true;
            this.dopattaCheckBox.Location = new System.Drawing.Point(353, 270);
            this.dopattaCheckBox.Name = "dopattaCheckBox";
            this.dopattaCheckBox.Size = new System.Drawing.Size(64, 17);
            this.dopattaCheckBox.TabIndex = 14;
            this.dopattaCheckBox.Text = "Dopatta";
            this.dopattaCheckBox.UseVisualStyleBackColor = true;
            // 
            // damanCheckBox
            // 
            this.damanCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.damanCheckBox.AutoSize = true;
            this.damanCheckBox.Location = new System.Drawing.Point(410, 241);
            this.damanCheckBox.Name = "damanCheckBox";
            this.damanCheckBox.Size = new System.Drawing.Size(60, 17);
            this.damanCheckBox.TabIndex = 12;
            this.damanCheckBox.Text = "Daman";
            this.damanCheckBox.UseVisualStyleBackColor = true;
            // 
            // backCheckBox
            // 
            this.backCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.backCheckBox.AutoSize = true;
            this.backCheckBox.Location = new System.Drawing.Point(353, 241);
            this.backCheckBox.Name = "backCheckBox";
            this.backCheckBox.Size = new System.Drawing.Size(51, 17);
            this.backCheckBox.TabIndex = 11;
            this.backCheckBox.Text = "Back";
            this.backCheckBox.UseVisualStyleBackColor = true;
            // 
            // frontCheckBox
            // 
            this.frontCheckBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.frontCheckBox.AutoSize = true;
            this.frontCheckBox.Location = new System.Drawing.Point(293, 241);
            this.frontCheckBox.Name = "frontCheckBox";
            this.frontCheckBox.Size = new System.Drawing.Size(50, 17);
            this.frontCheckBox.TabIndex = 10;
            this.frontCheckBox.Text = "Front";
            this.frontCheckBox.UseVisualStyleBackColor = true;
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
            this.orderDateDataGridViewTextBoxColumn,
            this.orderNumberDataGridViewTextBoxColumn,
            this.dataGridViewTextBoxColumn10,
            this.orderCostDataGridViewTextBoxColumn});
            this.grdSearch.DataSource = this.orderBindingSource;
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
            this.tslblFormName.Size = new System.Drawing.Size(149, 41);
            this.tslblFormName.Text = "Place an Order";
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
            // orderBindingSource
            // 
            this.orderBindingSource.DataSource = typeof(ChMME.BO.Order);
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            this.orderDateDataGridViewTextBoxColumn.DataPropertyName = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.HeaderText = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            this.orderDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // orderNumberDataGridViewTextBoxColumn
            // 
            this.orderNumberDataGridViewTextBoxColumn.DataPropertyName = "OrderNumber";
            this.orderNumberDataGridViewTextBoxColumn.HeaderText = "OrderNumber";
            this.orderNumberDataGridViewTextBoxColumn.Name = "orderNumberDataGridViewTextBoxColumn";
            this.orderNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "PartyName";
            this.dataGridViewTextBoxColumn10.HeaderText = "PartyName";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            // 
            // orderCostDataGridViewTextBoxColumn
            // 
            this.orderCostDataGridViewTextBoxColumn.DataPropertyName = "OrderCost";
            dataGridViewCellStyle1.NullValue = null;
            this.orderCostDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.orderCostDataGridViewTextBoxColumn.HeaderText = "OrderCost";
            this.orderCostDataGridViewTextBoxColumn.Name = "orderCostDataGridViewTextBoxColumn";
            this.orderCostDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // frmOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order";
            this.Load += new System.EventHandler(this.frmOrder_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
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
        private System.Windows.Forms.TextBox costPerMStitchesTextBox;
        private System.Windows.Forms.BindingSource orderBindingSource;
        private System.Windows.Forms.DateTimePicker orderDateDateTimePicker;
        private System.Windows.Forms.TextBox fabricColorQtyTextBox;
        private System.Windows.Forms.TextBox orderCostTextBox;
        private System.Windows.Forms.TextBox totalRoundsTextBox;
        private System.Windows.Forms.TextBox costPerRoundTextBox;
        private System.Windows.Forms.TextBox costPerYardTextBox;
        private System.Windows.Forms.TextBox stitchQuantityTextBox;
        private System.Windows.Forms.TextBox fabricLengthTextBox;
        private System.Windows.Forms.TextBox fabricNameTextBox;
        private System.Windows.Forms.TextBox designNameTextBox;
        private System.Windows.Forms.TextBox designNumberTextBox;
        private System.Windows.Forms.TextBox orderNumberTextBox;
        private System.Windows.Forms.TextBox partyNameTextBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderCostDataGridViewTextBoxColumn;


    }
}