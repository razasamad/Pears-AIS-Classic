namespace ChMME
{
    partial class frmProduction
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
            System.Windows.Forms.Label helperNameLabel;
            System.Windows.Forms.Label operatorNameLabel;
            System.Windows.Forms.Label currentStitchLabel;
            System.Windows.Forms.Label headOffLabel;
            System.Windows.Forms.Label machineNumberLabel;
            System.Windows.Forms.Label completedNumberOfRoundsLabel;
            System.Windows.Forms.Label productionDateLabel;
            System.Windows.Forms.Label sequenceLabel;
            System.Windows.Forms.Label shiftLabel;
            System.Windows.Forms.Label stitchPerYardLabel;
            System.Windows.Forms.Label totalYardLabel;
            System.Windows.Forms.Label zariLabel;
            System.Windows.Forms.Label productionNumberLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProduction));
            this.productionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.operatorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.helperBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlPartyNames = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dayRadioButton = new System.Windows.Forms.RadioButton();
            this.nightRadioButton = new System.Windows.Forms.RadioButton();
            this.pnlCalculatedValues = new System.Windows.Forms.Panel();
            this.stitchPerYardTextBox = new System.Windows.Forms.TextBox();
            this.completedNumberOfRoundsTextBox = new System.Windows.Forms.TextBox();
            this.totalStitchTextBox = new System.Windows.Forms.TextBox();
            this.totalYardsPrintTextBox = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pnlDesignDesc = new System.Windows.Forms.Panel();
            this.grdColorShades = new System.Windows.Forms.DataGridView();
            this.ShadeNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShadeQtyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.shadeNameColumnDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.shadeNameQtyColumnDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colorShadeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlPurchaseCost = new System.Windows.Forms.Panel();
            this.pnlOrderStitch = new System.Windows.Forms.Panel();
            this.pnlDesigns = new System.Windows.Forms.Panel();
            this.zariQtyTextBox = new System.Windows.Forms.TextBox();
            this.extensionOfProduction = new System.Windows.Forms.TextBox();
            this.productionNumberTextBox = new System.Windows.Forms.TextBox();
            this.sequenceQtyTextBox = new System.Windows.Forms.TextBox();
            this.productionDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.headOffTextBox = new System.Windows.Forms.TextBox();
            this.machineNumberComboBox = new System.Windows.Forms.ComboBox();
            this.helperComboBox = new System.Windows.Forms.ComboBox();
            this.operatorComboBox = new System.Windows.Forms.ComboBox();
            this.costCalculationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlTopControls = new System.Windows.Forms.Panel();
            helperNameLabel = new System.Windows.Forms.Label();
            operatorNameLabel = new System.Windows.Forms.Label();
            currentStitchLabel = new System.Windows.Forms.Label();
            headOffLabel = new System.Windows.Forms.Label();
            machineNumberLabel = new System.Windows.Forms.Label();
            completedNumberOfRoundsLabel = new System.Windows.Forms.Label();
            productionDateLabel = new System.Windows.Forms.Label();
            sequenceLabel = new System.Windows.Forms.Label();
            shiftLabel = new System.Windows.Forms.Label();
            stitchPerYardLabel = new System.Windows.Forms.Label();
            totalYardLabel = new System.Windows.Forms.Label();
            zariLabel = new System.Windows.Forms.Label();
            productionNumberLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlCalculatedValues.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorShadeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.costCalculationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // helperNameLabel
            // 
            helperNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            helperNameLabel.BackColor = System.Drawing.Color.White;
            helperNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            helperNameLabel.ForeColor = System.Drawing.Color.DimGray;
            helperNameLabel.Location = new System.Drawing.Point(730, 275);
            helperNameLabel.Name = "helperNameLabel";
            helperNameLabel.Size = new System.Drawing.Size(122, 24);
            helperNameLabel.TabIndex = 74;
            helperNameLabel.Text = "Helper Name:";
            helperNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // operatorNameLabel
            // 
            operatorNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            operatorNameLabel.BackColor = System.Drawing.Color.White;
            operatorNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            operatorNameLabel.ForeColor = System.Drawing.Color.DimGray;
            operatorNameLabel.Location = new System.Drawing.Point(431, 275);
            operatorNameLabel.Name = "operatorNameLabel";
            operatorNameLabel.Size = new System.Drawing.Size(122, 24);
            operatorNameLabel.TabIndex = 74;
            operatorNameLabel.Text = "Operator Name:";
            operatorNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // currentStitchLabel
            // 
            currentStitchLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            currentStitchLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            currentStitchLabel.Location = new System.Drawing.Point(10, 104);
            currentStitchLabel.Name = "currentStitchLabel";
            currentStitchLabel.Size = new System.Drawing.Size(99, 22);
            currentStitchLabel.TabIndex = 37;
            currentStitchLabel.Text = "Total Stitch:";
            currentStitchLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // headOffLabel
            // 
            headOffLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            headOffLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headOffLabel.Location = new System.Drawing.Point(127, 316);
            headOffLabel.Name = "headOffLabel";
            headOffLabel.Size = new System.Drawing.Size(64, 22);
            headOffLabel.TabIndex = 41;
            headOffLabel.Text = "Head Off:";
            headOffLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // machineNumberLabel
            // 
            machineNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            machineNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            machineNumberLabel.Location = new System.Drawing.Point(78, 354);
            machineNumberLabel.Name = "machineNumberLabel";
            machineNumberLabel.Size = new System.Drawing.Size(113, 24);
            machineNumberLabel.TabIndex = 43;
            machineNumberLabel.Text = "Machine Number:";
            machineNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // completedNumberOfRoundsLabel
            // 
            completedNumberOfRoundsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            completedNumberOfRoundsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            completedNumberOfRoundsLabel.Location = new System.Drawing.Point(10, 42);
            completedNumberOfRoundsLabel.Name = "completedNumberOfRoundsLabel";
            completedNumberOfRoundsLabel.Size = new System.Drawing.Size(99, 16);
            completedNumberOfRoundsLabel.TabIndex = 45;
            completedNumberOfRoundsLabel.Text = "No. Of Rounds:";
            completedNumberOfRoundsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // productionDateLabel
            // 
            productionDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            productionDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            productionDateLabel.Location = new System.Drawing.Point(84, 91);
            productionDateLabel.Name = "productionDateLabel";
            productionDateLabel.Size = new System.Drawing.Size(107, 22);
            productionDateLabel.TabIndex = 49;
            productionDateLabel.Text = "Production Date:";
            productionDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // sequenceLabel
            // 
            sequenceLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            sequenceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            sequenceLabel.Location = new System.Drawing.Point(89, 394);
            sequenceLabel.Name = "sequenceLabel";
            sequenceLabel.Size = new System.Drawing.Size(102, 22);
            sequenceLabel.TabIndex = 51;
            sequenceLabel.Text = "Sequence Qty:";
            sequenceLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // shiftLabel
            // 
            shiftLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            shiftLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            shiftLabel.Location = new System.Drawing.Point(155, 275);
            shiftLabel.Name = "shiftLabel";
            shiftLabel.Size = new System.Drawing.Size(36, 20);
            shiftLabel.TabIndex = 53;
            shiftLabel.Text = "Shift:";
            shiftLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // stitchPerYardLabel
            // 
            stitchPerYardLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            stitchPerYardLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            stitchPerYardLabel.Location = new System.Drawing.Point(10, 12);
            stitchPerYardLabel.Name = "stitchPerYardLabel";
            stitchPerYardLabel.Size = new System.Drawing.Size(99, 16);
            stitchPerYardLabel.TabIndex = 54;
            stitchPerYardLabel.Text = "Stitch Per Yard:";
            stitchPerYardLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // totalYardLabel
            // 
            totalYardLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            totalYardLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            totalYardLabel.Location = new System.Drawing.Point(10, 72);
            totalYardLabel.Name = "totalYardLabel";
            totalYardLabel.Size = new System.Drawing.Size(99, 16);
            totalYardLabel.TabIndex = 56;
            totalYardLabel.Text = "Total Yard:";
            totalYardLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // zariLabel
            // 
            zariLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            zariLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            zariLabel.Location = new System.Drawing.Point(131, 432);
            zariLabel.Name = "zariLabel";
            zariLabel.Size = new System.Drawing.Size(60, 22);
            zariLabel.TabIndex = 58;
            zariLabel.Text = "Zari %:";
            zariLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // productionNumberLabel
            // 
            productionNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            productionNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            productionNumberLabel.Location = new System.Drawing.Point(106, 18);
            productionNumberLabel.Name = "productionNumberLabel";
            productionNumberLabel.Size = new System.Drawing.Size(85, 22);
            productionNumberLabel.TabIndex = 79;
            productionNumberLabel.Text = "Production #:";
            productionNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label4
            // 
            label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(17, 53);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(174, 22);
            label4.TabIndex = 43;
            label4.Text = "Continue From Production #:";
            label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // productionBindingSource
            // 
            this.productionBindingSource.DataSource = typeof(ChMME.BO.Production);
            // 
            // operatorBindingSource
            // 
            this.operatorBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // helperBindingSource
            // 
            this.helperBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlBody.Controls.Add(this.pnlPartyNames);
            this.pnlBody.Controls.Add(this.panel3);
            this.pnlBody.Controls.Add(this.pnlCalculatedValues);
            this.pnlBody.Controls.Add(this.btnCalculate);
            this.pnlBody.Controls.Add(this.pnlDesignDesc);
            this.pnlBody.Controls.Add(this.grdColorShades);
            this.pnlBody.Controls.Add(this.pnlPurchaseCost);
            this.pnlBody.Controls.Add(this.pnlOrderStitch);
            this.pnlBody.Controls.Add(this.pnlDesigns);
            this.pnlBody.Controls.Add(this.zariQtyTextBox);
            this.pnlBody.Controls.Add(this.extensionOfProduction);
            this.pnlBody.Controls.Add(this.productionNumberTextBox);
            this.pnlBody.Controls.Add(this.sequenceQtyTextBox);
            this.pnlBody.Controls.Add(this.productionDateDateTimePicker);
            this.pnlBody.Controls.Add(this.headOffTextBox);
            this.pnlBody.Controls.Add(productionNumberLabel);
            this.pnlBody.Controls.Add(operatorNameLabel);
            this.pnlBody.Controls.Add(headOffLabel);
            this.pnlBody.Controls.Add(label4);
            this.pnlBody.Controls.Add(machineNumberLabel);
            this.pnlBody.Controls.Add(productionDateLabel);
            this.pnlBody.Controls.Add(this.machineNumberComboBox);
            this.pnlBody.Controls.Add(this.helperComboBox);
            this.pnlBody.Controls.Add(this.operatorComboBox);
            this.pnlBody.Controls.Add(helperNameLabel);
            this.pnlBody.Controls.Add(sequenceLabel);
            this.pnlBody.Controls.Add(shiftLabel);
            this.pnlBody.Controls.Add(zariLabel);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 503);
            this.pnlBody.TabIndex = 0;
            // 
            // pnlPartyNames
            // 
            this.pnlPartyNames.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlPartyNames.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPartyNames.Location = new System.Drawing.Point(722, 18);
            this.pnlPartyNames.Name = "pnlPartyNames";
            this.pnlPartyNames.Size = new System.Drawing.Size(262, 95);
            this.pnlPartyNames.TabIndex = 3;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dayRadioButton);
            this.panel3.Controls.Add(this.nightRadioButton);
            this.panel3.Location = new System.Drawing.Point(205, 275);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(130, 25);
            this.panel3.TabIndex = 6;
            // 
            // dayRadioButton
            // 
            this.dayRadioButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dayRadioButton.AutoSize = true;
            this.dayRadioButton.Checked = true;
            this.dayRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dayRadioButton.Location = new System.Drawing.Point(3, 2);
            this.dayRadioButton.Name = "dayRadioButton";
            this.dayRadioButton.Size = new System.Drawing.Size(51, 20);
            this.dayRadioButton.TabIndex = 0;
            this.dayRadioButton.TabStop = true;
            this.dayRadioButton.Text = "Day";
            this.dayRadioButton.UseVisualStyleBackColor = true;
            // 
            // nightRadioButton
            // 
            this.nightRadioButton.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nightRadioButton.AutoSize = true;
            this.nightRadioButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nightRadioButton.Location = new System.Drawing.Point(70, 2);
            this.nightRadioButton.Name = "nightRadioButton";
            this.nightRadioButton.Size = new System.Drawing.Size(57, 20);
            this.nightRadioButton.TabIndex = 1;
            this.nightRadioButton.Text = "Night";
            this.nightRadioButton.UseVisualStyleBackColor = true;
            // 
            // pnlCalculatedValues
            // 
            this.pnlCalculatedValues.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlCalculatedValues.Controls.Add(this.stitchPerYardTextBox);
            this.pnlCalculatedValues.Controls.Add(totalYardLabel);
            this.pnlCalculatedValues.Controls.Add(stitchPerYardLabel);
            this.pnlCalculatedValues.Controls.Add(currentStitchLabel);
            this.pnlCalculatedValues.Controls.Add(completedNumberOfRoundsLabel);
            this.pnlCalculatedValues.Controls.Add(this.completedNumberOfRoundsTextBox);
            this.pnlCalculatedValues.Controls.Add(this.totalStitchTextBox);
            this.pnlCalculatedValues.Controls.Add(this.totalYardsPrintTextBox);
            this.pnlCalculatedValues.Location = new System.Drawing.Point(725, 316);
            this.pnlCalculatedValues.Name = "pnlCalculatedValues";
            this.pnlCalculatedValues.Size = new System.Drawing.Size(259, 138);
            this.pnlCalculatedValues.TabIndex = 94;
            // 
            // stitchPerYardTextBox
            // 
            this.stitchPerYardTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.stitchPerYardTextBox.BackColor = System.Drawing.Color.White;
            this.stitchPerYardTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stitchPerYardTextBox.Enabled = false;
            this.stitchPerYardTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchPerYardTextBox.Location = new System.Drawing.Point(125, 12);
            this.stitchPerYardTextBox.Name = "stitchPerYardTextBox";
            this.stitchPerYardTextBox.ReadOnly = true;
            this.stitchPerYardTextBox.Size = new System.Drawing.Size(124, 15);
            this.stitchPerYardTextBox.TabIndex = 55;
            // 
            // completedNumberOfRoundsTextBox
            // 
            this.completedNumberOfRoundsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.completedNumberOfRoundsTextBox.BackColor = System.Drawing.Color.White;
            this.completedNumberOfRoundsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.completedNumberOfRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "CompletedNumberOfRounds", true));
            this.completedNumberOfRoundsTextBox.Enabled = false;
            this.completedNumberOfRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completedNumberOfRoundsTextBox.Location = new System.Drawing.Point(125, 42);
            this.completedNumberOfRoundsTextBox.Name = "completedNumberOfRoundsTextBox";
            this.completedNumberOfRoundsTextBox.Size = new System.Drawing.Size(124, 15);
            this.completedNumberOfRoundsTextBox.TabIndex = 82;
            // 
            // totalStitchTextBox
            // 
            this.totalStitchTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalStitchTextBox.BackColor = System.Drawing.Color.White;
            this.totalStitchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalStitch", true));
            this.totalStitchTextBox.Enabled = false;
            this.totalStitchTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalStitchTextBox.Location = new System.Drawing.Point(125, 104);
            this.totalStitchTextBox.Name = "totalStitchTextBox";
            this.totalStitchTextBox.ReadOnly = true;
            this.totalStitchTextBox.Size = new System.Drawing.Size(124, 15);
            this.totalStitchTextBox.TabIndex = 13;
            // 
            // totalYardsPrintTextBox
            // 
            this.totalYardsPrintTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalYardsPrintTextBox.BackColor = System.Drawing.Color.White;
            this.totalYardsPrintTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalYardsPrintTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalYardsPrint", true));
            this.totalYardsPrintTextBox.Enabled = false;
            this.totalYardsPrintTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalYardsPrintTextBox.Location = new System.Drawing.Point(125, 72);
            this.totalYardsPrintTextBox.Name = "totalYardsPrintTextBox";
            this.totalYardsPrintTextBox.ReadOnly = true;
            this.totalYardsPrintTextBox.Size = new System.Drawing.Size(124, 15);
            this.totalYardsPrintTextBox.TabIndex = 89;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(263, 470);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(72, 23);
            this.btnCalculate.TabIndex = 14;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // pnlDesignDesc
            // 
            this.pnlDesignDesc.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlDesignDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDesignDesc.Location = new System.Drawing.Point(561, 316);
            this.pnlDesignDesc.Name = "pnlDesignDesc";
            this.pnlDesignDesc.Size = new System.Drawing.Size(160, 138);
            this.pnlDesignDesc.TabIndex = 15;
            // 
            // grdColorShades
            // 
            this.grdColorShades.AllowUserToAddRows = false;
            this.grdColorShades.AllowUserToDeleteRows = false;
            this.grdColorShades.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grdColorShades.AutoGenerateColumns = false;
            this.grdColorShades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdColorShades.BackgroundColor = System.Drawing.Color.White;
            this.grdColorShades.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdColorShades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdColorShades.ColumnHeadersHeight = 28;
            this.grdColorShades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grdColorShades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ShadeNameColumn,
            this.ShadeQtyColumn,
            this.shadeNameColumnDataGridViewTextBoxColumn,
            this.shadeNameQtyColumnDataGridViewTextBoxColumn});
            this.grdColorShades.DataSource = this.colorShadeBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdColorShades.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdColorShades.EnableHeadersVisualStyles = false;
            this.grdColorShades.Location = new System.Drawing.Point(366, 316);
            this.grdColorShades.MultiSelect = false;
            this.grdColorShades.Name = "grdColorShades";
            this.grdColorShades.RowHeadersVisible = false;
            this.grdColorShades.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdColorShades.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdColorShades.Size = new System.Drawing.Size(187, 138);
            this.grdColorShades.TabIndex = 13;
            // 
            // ShadeNameColumn
            // 
            this.ShadeNameColumn.DataPropertyName = "ShadeNameColumn";
            this.ShadeNameColumn.HeaderText = "Shade";
            this.ShadeNameColumn.Name = "ShadeNameColumn";
            // 
            // ShadeQtyColumn
            // 
            this.ShadeQtyColumn.DataPropertyName = "ShadeNameQtyColumn";
            this.ShadeQtyColumn.HeaderText = "Qty (%)";
            this.ShadeQtyColumn.Name = "ShadeQtyColumn";
            // 
            // shadeNameColumnDataGridViewTextBoxColumn
            // 
            this.shadeNameColumnDataGridViewTextBoxColumn.DataPropertyName = "ShadeNameColumn";
            this.shadeNameColumnDataGridViewTextBoxColumn.HeaderText = "ShadeNameColumn";
            this.shadeNameColumnDataGridViewTextBoxColumn.Name = "shadeNameColumnDataGridViewTextBoxColumn";
            // 
            // shadeNameQtyColumnDataGridViewTextBoxColumn
            // 
            this.shadeNameQtyColumnDataGridViewTextBoxColumn.DataPropertyName = "ShadeNameQtyColumn";
            this.shadeNameQtyColumnDataGridViewTextBoxColumn.HeaderText = "ShadeNameQtyColumn";
            this.shadeNameQtyColumnDataGridViewTextBoxColumn.Name = "shadeNameQtyColumnDataGridViewTextBoxColumn";
            // 
            // colorShadeBindingSource
            // 
            this.colorShadeBindingSource.DataSource = typeof(ChMME.BO.ColorShade);
            // 
            // pnlPurchaseCost
            // 
            this.pnlPurchaseCost.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlPurchaseCost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPurchaseCost.Location = new System.Drawing.Point(366, 18);
            this.pnlPurchaseCost.Name = "pnlPurchaseCost";
            this.pnlPurchaseCost.Size = new System.Drawing.Size(340, 95);
            this.pnlPurchaseCost.TabIndex = 2;
            // 
            // pnlOrderStitch
            // 
            this.pnlOrderStitch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlOrderStitch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderStitch.Location = new System.Drawing.Point(604, 129);
            this.pnlOrderStitch.Name = "pnlOrderStitch";
            this.pnlOrderStitch.Size = new System.Drawing.Size(380, 130);
            this.pnlOrderStitch.TabIndex = 5;
            // 
            // pnlDesigns
            // 
            this.pnlDesigns.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlDesigns.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDesigns.Location = new System.Drawing.Point(205, 129);
            this.pnlDesigns.Name = "pnlDesigns";
            this.pnlDesigns.Size = new System.Drawing.Size(380, 130);
            this.pnlDesigns.TabIndex = 4;
            // 
            // zariQtyTextBox
            // 
            this.zariQtyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.zariQtyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ZariQty", true));
            this.zariQtyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zariQtyTextBox.Location = new System.Drawing.Point(205, 432);
            this.zariQtyTextBox.Name = "zariQtyTextBox";
            this.zariQtyTextBox.Size = new System.Drawing.Size(130, 22);
            this.zariQtyTextBox.TabIndex = 12;
            // 
            // extensionOfProduction
            // 
            this.extensionOfProduction.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.extensionOfProduction.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "MergedProductionNumber", true));
            this.extensionOfProduction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.extensionOfProduction.Location = new System.Drawing.Point(205, 53);
            this.extensionOfProduction.Name = "extensionOfProduction";
            this.extensionOfProduction.Size = new System.Drawing.Size(133, 22);
            this.extensionOfProduction.TabIndex = 0;
            // 
            // productionNumberTextBox
            // 
            this.productionNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.productionNumberTextBox.BackColor = System.Drawing.Color.White;
            this.productionNumberTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.productionNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ProductionNumber", true));
            this.productionNumberTextBox.Enabled = false;
            this.productionNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionNumberTextBox.Location = new System.Drawing.Point(208, 18);
            this.productionNumberTextBox.Name = "productionNumberTextBox";
            this.productionNumberTextBox.Size = new System.Drawing.Size(130, 15);
            this.productionNumberTextBox.TabIndex = 0;
            // 
            // sequenceQtyTextBox
            // 
            this.sequenceQtyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sequenceQtyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "SequenceQty", true));
            this.sequenceQtyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sequenceQtyTextBox.Location = new System.Drawing.Point(205, 394);
            this.sequenceQtyTextBox.Name = "sequenceQtyTextBox";
            this.sequenceQtyTextBox.Size = new System.Drawing.Size(130, 22);
            this.sequenceQtyTextBox.TabIndex = 11;
            // 
            // productionDateDateTimePicker
            // 
            this.productionDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.productionDateDateTimePicker.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.productionDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productionBindingSource, "ProductionDate", true));
            this.productionDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.productionDateDateTimePicker.Location = new System.Drawing.Point(205, 91);
            this.productionDateDateTimePicker.Name = "productionDateDateTimePicker";
            this.productionDateDateTimePicker.Size = new System.Drawing.Size(133, 22);
            this.productionDateDateTimePicker.TabIndex = 1;
            // 
            // headOffTextBox
            // 
            this.headOffTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.headOffTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "HeadOff", true));
            this.headOffTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headOffTextBox.Location = new System.Drawing.Point(205, 316);
            this.headOffTextBox.Name = "headOffTextBox";
            this.headOffTextBox.Size = new System.Drawing.Size(130, 22);
            this.headOffTextBox.TabIndex = 9;
            // 
            // machineNumberComboBox
            // 
            this.machineNumberComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.machineNumberComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.machineNumberComboBox.FormattingEnabled = true;
            this.machineNumberComboBox.Items.AddRange(new object[] {
            "[Select Machine]",
            "A (ZGM) - 21 Heads",
            "B (ZGM) - 21 Heads",
            "C (ZGM) - 21 Heads",
            "D (ZGM) - 21 Heads",
            "E (Seeing) - 42 Heads",
            "F (Seeing) - 42 Heads"});
            this.machineNumberComboBox.Location = new System.Drawing.Point(205, 354);
            this.machineNumberComboBox.Name = "machineNumberComboBox";
            this.machineNumberComboBox.Size = new System.Drawing.Size(130, 24);
            this.machineNumberComboBox.TabIndex = 10;
            // 
            // helperComboBox
            // 
            this.helperComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.helperComboBox.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.helperComboBox.DataSource = this.helperBindingSource;
            this.helperComboBox.DisplayMember = "EmployeeName";
            this.helperComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helperComboBox.ForeColor = System.Drawing.Color.White;
            this.helperComboBox.FormattingEnabled = true;
            this.helperComboBox.Location = new System.Drawing.Point(860, 275);
            this.helperComboBox.Name = "helperComboBox";
            this.helperComboBox.Size = new System.Drawing.Size(124, 24);
            this.helperComboBox.TabIndex = 8;
            this.helperComboBox.ValueMember = "PkEmployeeId";
            // 
            // operatorComboBox
            // 
            this.operatorComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.operatorComboBox.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.operatorComboBox.DataSource = this.operatorBindingSource;
            this.operatorComboBox.DisplayMember = "EmployeeName";
            this.operatorComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operatorComboBox.ForeColor = System.Drawing.Color.White;
            this.operatorComboBox.FormattingEnabled = true;
            this.operatorComboBox.Location = new System.Drawing.Point(561, 275);
            this.operatorComboBox.Name = "operatorComboBox";
            this.operatorComboBox.Size = new System.Drawing.Size(130, 24);
            this.operatorComboBox.TabIndex = 7;
            this.operatorComboBox.ValueMember = "PkEmployeeId";
            // 
            // costCalculationBindingSource
            // 
            this.costCalculationBindingSource.DataSource = typeof(ChMME.BO.CostCalculation);
            // 
            // orderBindingSource
            // 
            this.orderBindingSource.DataSource = typeof(ChMME.BO.Order);
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 49;
            // 
            // frmProduction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmProduction";
            this.Text = "Production";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProduction_FormClosing);
            this.Load += new System.EventHandler(this.frmProduction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlCalculatedValues.ResumeLayout(false);
            this.pnlCalculatedValues.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorShadeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.costCalculationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource operatorBindingSource;
        private System.Windows.Forms.BindingSource helperBindingSource;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TextBox stitchPerYardTextBox;
        private System.Windows.Forms.ComboBox machineNumberComboBox;
        private System.Windows.Forms.ComboBox helperComboBox;
        private System.Windows.Forms.ComboBox operatorComboBox;
        private System.Windows.Forms.RadioButton dayRadioButton;
        private System.Windows.Forms.RadioButton nightRadioButton;
        private System.Windows.Forms.DataGridView grdColorShades;
        private System.Windows.Forms.BindingSource productionBindingSource;
        private System.Windows.Forms.TextBox completedNumberOfRoundsTextBox;
        private System.Windows.Forms.TextBox headOffTextBox;
        private System.Windows.Forms.DateTimePicker productionDateDateTimePicker;
        private System.Windows.Forms.TextBox productionNumberTextBox;
        private System.Windows.Forms.TextBox sequenceQtyTextBox;
        private System.Windows.Forms.TextBox totalStitchTextBox;
        private System.Windows.Forms.TextBox totalYardsPrintTextBox;
        private System.Windows.Forms.TextBox zariQtyTextBox;
        private System.Windows.Forms.BindingSource orderBindingSource;
        private System.Windows.Forms.BindingSource costCalculationBindingSource;
        private System.Windows.Forms.TextBox extensionOfProduction;
        private System.Windows.Forms.BindingSource colorShadeBindingSource;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel pnlOrderStitch;
        private System.Windows.Forms.Panel pnlDesigns;
        private System.Windows.Forms.Panel pnlDesignDesc;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Panel pnlCalculatedValues;
        private System.Windows.Forms.Panel pnlPurchaseCost;
        private System.Windows.Forms.Panel pnlPartyNames;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeQtyColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn shadeNameColumnDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn shadeNameQtyColumnDataGridViewTextBoxColumn;
        private System.Windows.Forms.Panel pnlTopControls;
    }
}