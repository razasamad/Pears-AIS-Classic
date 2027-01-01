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
            System.Windows.Forms.Label label1;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOrder));
            this.pnlBody = new System.Windows.Forms.Panel();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlDesignDesc = new System.Windows.Forms.Panel();
            this.orderNumberTextBox = new System.Windows.Forms.TextBox();
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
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
            this.costPerMStitchesTextBox = new System.Windows.Forms.TextBox();
            this.pnlTopControls = new System.Windows.Forms.Panel();
            costPerMStitchesLabel = new System.Windows.Forms.Label();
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
            label1 = new System.Windows.Forms.Label();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // costPerMStitchesLabel
            // 
            costPerMStitchesLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            costPerMStitchesLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            costPerMStitchesLabel.Location = new System.Drawing.Point(562, 90);
            costPerMStitchesLabel.Name = "costPerMStitchesLabel";
            costPerMStitchesLabel.Size = new System.Drawing.Size(130, 22);
            costPerMStitchesLabel.TabIndex = 11;
            costPerMStitchesLabel.Text = "Cost Per 1K Stitches:";
            costPerMStitchesLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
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
            orderNumberLabel.ForeColor = System.Drawing.Color.DimGray;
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
            label8.ForeColor = System.Drawing.Color.DimGray;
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
            label9.Location = new System.Drawing.Point(562, 316);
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
            fabricColorQtyLabel.Location = new System.Drawing.Point(564, 125);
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
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(157, 204);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(130, 22);
            label1.TabIndex = 17;
            label1.Text = "Design Description:";
            label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.btnCalculate);
            this.pnlBody.Controls.Add(this.pnlDesignDesc);
            this.pnlBody.Controls.Add(this.orderNumberTextBox);
            this.pnlBody.Controls.Add(this.partyNameTextBox);
            this.pnlBody.Controls.Add(this.designNameTextBox);
            this.pnlBody.Controls.Add(this.designNumberTextBox);
            this.pnlBody.Controls.Add(this.fabricLengthTextBox);
            this.pnlBody.Controls.Add(this.fabricNameTextBox);
            this.pnlBody.Controls.Add(this.stitchQuantityTextBox);
            this.pnlBody.Controls.Add(this.costPerRoundTextBox);
            this.pnlBody.Controls.Add(this.costPerYardTextBox);
            this.pnlBody.Controls.Add(this.totalRoundsTextBox);
            this.pnlBody.Controls.Add(label9);
            this.pnlBody.Controls.Add(label10);
            this.pnlBody.Controls.Add(orderCostLabel);
            this.pnlBody.Controls.Add(this.orderCostTextBox);
            this.pnlBody.Controls.Add(orderDateLabel);
            this.pnlBody.Controls.Add(this.orderDateDateTimePicker);
            this.pnlBody.Controls.Add(orderNumberLabel);
            this.pnlBody.Controls.Add(label8);
            this.pnlBody.Controls.Add(label5);
            this.pnlBody.Controls.Add(fabricColorQtyLabel);
            this.pnlBody.Controls.Add(this.fabricColorQtyTextBox);
            this.pnlBody.Controls.Add(label6);
            this.pnlBody.Controls.Add(label7);
            this.pnlBody.Controls.Add(costPerMStitchesLabel);
            this.pnlBody.Controls.Add(this.costPerMStitchesTextBox);
            this.pnlBody.Controls.Add(label1);
            this.pnlBody.Controls.Add(label2);
            this.pnlBody.Controls.Add(label3);
            this.pnlBody.Controls.Add(label4);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 382);
            this.pnlBody.TabIndex = 0;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(381, 337);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(72, 23);
            this.btnCalculate.TabIndex = 114;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // pnlDesignDesc
            // 
            this.pnlDesignDesc.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlDesignDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDesignDesc.Location = new System.Drawing.Point(293, 204);
            this.pnlDesignDesc.Name = "pnlDesignDesc";
            this.pnlDesignDesc.Size = new System.Drawing.Size(160, 127);
            this.pnlDesignDesc.TabIndex = 9;
            // 
            // orderNumberTextBox
            // 
            this.orderNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderNumberTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.orderNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "OrderNumber", true));
            this.orderNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderNumberTextBox.Location = new System.Drawing.Point(293, 14);
            this.orderNumberTextBox.Name = "orderNumberTextBox";
            this.orderNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.orderNumberTextBox.TabIndex = 0;
            // 
            // orderBindingSource
            // 
            this.orderBindingSource.DataSource = typeof(ChMME.BO.Order);
            // 
            // partyNameTextBox
            // 
            this.partyNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.partyNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "PartyName", true));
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
            this.stitchQuantityTextBox.BackColor = System.Drawing.Color.White;
            this.stitchQuantityTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stitchQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "StitchQuantity", true));
            this.stitchQuantityTextBox.Enabled = false;
            this.stitchQuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchQuantityTextBox.Location = new System.Drawing.Point(700, 316);
            this.stitchQuantityTextBox.Name = "stitchQuantityTextBox";
            this.stitchQuantityTextBox.ReadOnly = true;
            this.stitchQuantityTextBox.Size = new System.Drawing.Size(160, 15);
            this.stitchQuantityTextBox.TabIndex = 5;
            // 
            // costPerRoundTextBox
            // 
            this.costPerRoundTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerRoundTextBox.BackColor = System.Drawing.Color.White;
            this.costPerRoundTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerRoundTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerRound", true));
            this.costPerRoundTextBox.Enabled = false;
            this.costPerRoundTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerRoundTextBox.Location = new System.Drawing.Point(700, 204);
            this.costPerRoundTextBox.Name = "costPerRoundTextBox";
            this.costPerRoundTextBox.ReadOnly = true;
            this.costPerRoundTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerRoundTextBox.TabIndex = 112;
            // 
            // costPerYardTextBox
            // 
            this.costPerYardTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerYardTextBox.BackColor = System.Drawing.Color.White;
            this.costPerYardTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.costPerYardTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerYard", true));
            this.costPerYardTextBox.Enabled = false;
            this.costPerYardTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerYardTextBox.Location = new System.Drawing.Point(700, 166);
            this.costPerYardTextBox.Name = "costPerYardTextBox";
            this.costPerYardTextBox.ReadOnly = true;
            this.costPerYardTextBox.Size = new System.Drawing.Size(160, 15);
            this.costPerYardTextBox.TabIndex = 113;
            // 
            // totalRoundsTextBox
            // 
            this.totalRoundsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalRoundsTextBox.BackColor = System.Drawing.Color.White;
            this.totalRoundsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "TotalRounds", true));
            this.totalRoundsTextBox.Enabled = false;
            this.totalRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalRoundsTextBox.Location = new System.Drawing.Point(700, 241);
            this.totalRoundsTextBox.Name = "totalRoundsTextBox";
            this.totalRoundsTextBox.ReadOnly = true;
            this.totalRoundsTextBox.Size = new System.Drawing.Size(160, 15);
            this.totalRoundsTextBox.TabIndex = 111;
            // 
            // orderCostTextBox
            // 
            this.orderCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderCostTextBox.BackColor = System.Drawing.Color.White;
            this.orderCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.orderCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "OrderCost", true));
            this.orderCostTextBox.Enabled = false;
            this.orderCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderCostTextBox.Location = new System.Drawing.Point(700, 278);
            this.orderCostTextBox.Name = "orderCostTextBox";
            this.orderCostTextBox.ReadOnly = true;
            this.orderCostTextBox.Size = new System.Drawing.Size(160, 15);
            this.orderCostTextBox.TabIndex = 99;
            // 
            // orderDateDateTimePicker
            // 
            this.orderDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.orderDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.orderBindingSource, "OrderDate", true));
            this.orderDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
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
            this.fabricColorQtyTextBox.Location = new System.Drawing.Point(700, 125);
            this.fabricColorQtyTextBox.Name = "fabricColorQtyTextBox";
            this.fabricColorQtyTextBox.Size = new System.Drawing.Size(160, 22);
            this.fabricColorQtyTextBox.TabIndex = 7;
            // 
            // costPerMStitchesTextBox
            // 
            this.costPerMStitchesTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.costPerMStitchesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "CostPerMStitches", true));
            this.costPerMStitchesTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.costPerMStitchesTextBox.Location = new System.Drawing.Point(700, 90);
            this.costPerMStitchesTextBox.Name = "costPerMStitchesTextBox";
            this.costPerMStitchesTextBox.Size = new System.Drawing.Size(160, 22);
            this.costPerMStitchesTextBox.TabIndex = 5;
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 50;
            // 
            // frmOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order";
            this.Load += new System.EventHandler(this.frmOrder_Load);
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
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
        private System.Windows.Forms.Panel pnlDesignDesc;
        private System.Windows.Forms.Panel pnlTopControls;
        private System.Windows.Forms.Button btnCalculate;


    }
}