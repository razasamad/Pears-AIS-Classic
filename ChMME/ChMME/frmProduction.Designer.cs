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
            System.Windows.Forms.Label orderNumberLabel;
            System.Windows.Forms.Label designNumberLabel;
            System.Windows.Forms.Label stitchQuantityLabel;
            System.Windows.Forms.Label designNameLabel;
            System.Windows.Forms.Label partyNameLabel;
            System.Windows.Forms.Label currentStitchLabel;
            System.Windows.Forms.Label designDescriptionLabel;
            System.Windows.Forms.Label headOffLabel;
            System.Windows.Forms.Label machineNumberLabel;
            System.Windows.Forms.Label completedNumberOfRoundsLabel;
            System.Windows.Forms.Label numberOfSuitsLabel;
            System.Windows.Forms.Label productionDateLabel;
            System.Windows.Forms.Label sequenceLabel;
            System.Windows.Forms.Label shiftLabel;
            System.Windows.Forms.Label stitchPerYardLabel;
            System.Windows.Forms.Label totalYardLabel;
            System.Windows.Forms.Label zariLabel;
            System.Windows.Forms.Label productionNumberLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProduction));
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.productionDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productionNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OperatorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HelperName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PartyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.operatorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.helperBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.backRadBtn = new System.Windows.Forms.RadioButton();
            this.galaRadBtn = new System.Windows.Forms.RadioButton();
            this.dopattaRadBtn = new System.Windows.Forms.RadioButton();
            this.frontRadBtn = new System.Windows.Forms.RadioButton();
            this.damanRadBtn = new System.Windows.Forms.RadioButton();
            this.zariQtyTextBox = new System.Windows.Forms.TextBox();
            this.totalYardsPrintTextBox = new System.Windows.Forms.TextBox();
            this.totalStitchTextBox = new System.Windows.Forms.TextBox();
            this.extensionOfProduction = new System.Windows.Forms.TextBox();
            this.productionNumberTextBox = new System.Windows.Forms.TextBox();
            this.sequenceQtyTextBox = new System.Windows.Forms.TextBox();
            this.productionDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.numberOfSuitsTextBox = new System.Windows.Forms.TextBox();
            this.completedNumberOfRoundsTextBox = new System.Windows.Forms.TextBox();
            this.headOffTextBox = new System.Windows.Forms.TextBox();
            this.grdColorShades = new System.Windows.Forms.DataGridView();
            this.colorShadeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.conePurchasePriceTextBox = new System.Windows.Forms.TextBox();
            this.costCalculationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.zariPurchasePriceTextBox = new System.Windows.Forms.TextBox();
            this.sequncePurchasePriceTextBox = new System.Windows.Forms.TextBox();
            this.machineNumberComboBox = new System.Windows.Forms.ComboBox();
            this.helperComboBox = new System.Windows.Forms.ComboBox();
            this.operatorComboBox = new System.Windows.Forms.ComboBox();
            this.orderNumberComboBox = new System.Windows.Forms.ComboBox();
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.designNameTextBox = new System.Windows.Forms.TextBox();
            this.designNumberTextBox = new System.Windows.Forms.TextBox();
            this.partyNameTextBox = new System.Windows.Forms.TextBox();
            this.stitchQuantityTextBox = new System.Windows.Forms.TextBox();
            this.stitchPerYardTextBox = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dayRadioButton = new System.Windows.Forms.RadioButton();
            this.nightRadioButton = new System.Windows.Forms.RadioButton();
            this.ShadeNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShadeQtyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            helperNameLabel = new System.Windows.Forms.Label();
            operatorNameLabel = new System.Windows.Forms.Label();
            orderNumberLabel = new System.Windows.Forms.Label();
            designNumberLabel = new System.Windows.Forms.Label();
            stitchQuantityLabel = new System.Windows.Forms.Label();
            designNameLabel = new System.Windows.Forms.Label();
            partyNameLabel = new System.Windows.Forms.Label();
            currentStitchLabel = new System.Windows.Forms.Label();
            designDescriptionLabel = new System.Windows.Forms.Label();
            headOffLabel = new System.Windows.Forms.Label();
            machineNumberLabel = new System.Windows.Forms.Label();
            completedNumberOfRoundsLabel = new System.Windows.Forms.Label();
            numberOfSuitsLabel = new System.Windows.Forms.Label();
            productionDateLabel = new System.Windows.Forms.Label();
            sequenceLabel = new System.Windows.Forms.Label();
            shiftLabel = new System.Windows.Forms.Label();
            stitchPerYardLabel = new System.Windows.Forms.Label();
            totalYardLabel = new System.Windows.Forms.Label();
            zariLabel = new System.Windows.Forms.Label();
            productionNumberLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorShadeBindingSource)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.costCalculationBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // helperNameLabel
            // 
            helperNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            helperNameLabel.BackColor = System.Drawing.Color.White;
            helperNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            helperNameLabel.Location = new System.Drawing.Point(360, 82);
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
            operatorNameLabel.Location = new System.Drawing.Point(77, 82);
            operatorNameLabel.Name = "operatorNameLabel";
            operatorNameLabel.Size = new System.Drawing.Size(122, 24);
            operatorNameLabel.TabIndex = 74;
            operatorNameLabel.Text = "Operator Name:";
            operatorNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // orderNumberLabel
            // 
            orderNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderNumberLabel.BackColor = System.Drawing.Color.White;
            orderNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderNumberLabel.Location = new System.Drawing.Point(657, 82);
            orderNumberLabel.Name = "orderNumberLabel";
            orderNumberLabel.Size = new System.Drawing.Size(122, 24);
            orderNumberLabel.TabIndex = 62;
            orderNumberLabel.Text = "Order Number:";
            orderNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // designNumberLabel
            // 
            designNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designNumberLabel.Location = new System.Drawing.Point(674, 144);
            designNumberLabel.Name = "designNumberLabel";
            designNumberLabel.Size = new System.Drawing.Size(105, 16);
            designNumberLabel.TabIndex = 66;
            designNumberLabel.Text = "Design Number:";
            designNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // stitchQuantityLabel
            // 
            stitchQuantityLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            stitchQuantityLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            stitchQuantityLabel.Location = new System.Drawing.Point(685, 202);
            stitchQuantityLabel.Name = "stitchQuantityLabel";
            stitchQuantityLabel.Size = new System.Drawing.Size(94, 16);
            stitchQuantityLabel.TabIndex = 72;
            stitchQuantityLabel.Text = "Stitch Quantity:";
            stitchQuantityLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // designNameLabel
            // 
            designNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designNameLabel.Location = new System.Drawing.Point(685, 172);
            designNameLabel.Name = "designNameLabel";
            designNameLabel.Size = new System.Drawing.Size(94, 16);
            designNameLabel.TabIndex = 64;
            designNameLabel.Text = "Design Name:";
            designNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // partyNameLabel
            // 
            partyNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            partyNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            partyNameLabel.Location = new System.Drawing.Point(697, 114);
            partyNameLabel.Name = "partyNameLabel";
            partyNameLabel.Size = new System.Drawing.Size(82, 16);
            partyNameLabel.TabIndex = 70;
            partyNameLabel.Text = "Party Name:";
            partyNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // currentStitchLabel
            // 
            currentStitchLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            currentStitchLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            currentStitchLabel.Location = new System.Drawing.Point(111, 324);
            currentStitchLabel.Name = "currentStitchLabel";
            currentStitchLabel.Size = new System.Drawing.Size(88, 22);
            currentStitchLabel.TabIndex = 37;
            currentStitchLabel.Text = "Total Stitch:";
            currentStitchLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // designDescriptionLabel
            // 
            designDescriptionLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designDescriptionLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designDescriptionLabel.Location = new System.Drawing.Point(357, 114);
            designDescriptionLabel.Name = "designDescriptionLabel";
            designDescriptionLabel.Size = new System.Drawing.Size(125, 16);
            designDescriptionLabel.TabIndex = 39;
            designDescriptionLabel.Text = "Design Description:";
            designDescriptionLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // headOffLabel
            // 
            headOffLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            headOffLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headOffLabel.Location = new System.Drawing.Point(135, 172);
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
            machineNumberLabel.Location = new System.Drawing.Point(86, 202);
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
            completedNumberOfRoundsLabel.Location = new System.Drawing.Point(654, 294);
            completedNumberOfRoundsLabel.Name = "completedNumberOfRoundsLabel";
            completedNumberOfRoundsLabel.Size = new System.Drawing.Size(125, 16);
            completedNumberOfRoundsLabel.TabIndex = 45;
            completedNumberOfRoundsLabel.Text = "Number Of Rounds:";
            completedNumberOfRoundsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // numberOfSuitsLabel
            // 
            numberOfSuitsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            numberOfSuitsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            numberOfSuitsLabel.Location = new System.Drawing.Point(92, 234);
            numberOfSuitsLabel.Name = "numberOfSuitsLabel";
            numberOfSuitsLabel.Size = new System.Drawing.Size(107, 22);
            numberOfSuitsLabel.TabIndex = 47;
            numberOfSuitsLabel.Text = "Number Of Suits:";
            numberOfSuitsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // productionDateLabel
            // 
            productionDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            productionDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            productionDateLabel.Location = new System.Drawing.Point(92, 114);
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
            sequenceLabel.Location = new System.Drawing.Point(97, 264);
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
            shiftLabel.Location = new System.Drawing.Point(163, 144);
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
            stitchPerYardLabel.Location = new System.Drawing.Point(680, 264);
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
            totalYardLabel.Location = new System.Drawing.Point(705, 324);
            totalYardLabel.Name = "totalYardLabel";
            totalYardLabel.Size = new System.Drawing.Size(74, 16);
            totalYardLabel.TabIndex = 56;
            totalYardLabel.Text = "Total Yard:";
            totalYardLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // zariLabel
            // 
            zariLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            zariLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            zariLabel.Location = new System.Drawing.Point(139, 294);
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
            productionNumberLabel.Location = new System.Drawing.Point(114, 22);
            productionNumberLabel.Name = "productionNumberLabel";
            productionNumberLabel.Size = new System.Drawing.Size(85, 22);
            productionNumberLabel.TabIndex = 79;
            productionNumberLabel.Text = "Production #:";
            productionNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label1
            // 
            label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label1.BackColor = System.Drawing.Color.DarkGray;
            label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.Location = new System.Drawing.Point(17, 16);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(165, 25);
            label1.TabIndex = 0;
            label1.Text = "Cone Cost";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label2.BackColor = System.Drawing.Color.DarkGray;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(203, 16);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(165, 25);
            label2.TabIndex = 53;
            label2.Text = "Zari Cost";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label3.BackColor = System.Drawing.Color.DarkGray;
            label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.Location = new System.Drawing.Point(389, 16);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(165, 25);
            label3.TabIndex = 55;
            label3.Text = "Seq. Cost";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(25, 52);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(174, 22);
            label4.TabIndex = 43;
            label4.Text = "Continue From Production #:";
            label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbSearchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbSearchResult.Location = new System.Drawing.Point(0, 405);
            this.gbSearchResult.Margin = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Padding = new System.Windows.Forms.Padding(12);
            this.gbSearchResult.Size = new System.Drawing.Size(1008, 297);
            this.gbSearchResult.TabIndex = 38;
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
            this.productionDateDataGridViewTextBoxColumn,
            this.productionNumberDataGridViewTextBoxColumn,
            this.OperatorName,
            this.HelperName,
            this.PartyName});
            this.grdSearch.DataSource = this.productionBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(12, 27);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(984, 258);
            this.grdSearch.TabIndex = 110;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // productionDateDataGridViewTextBoxColumn
            // 
            this.productionDateDataGridViewTextBoxColumn.DataPropertyName = "ProductionDate";
            this.productionDateDataGridViewTextBoxColumn.HeaderText = "ProductionDate";
            this.productionDateDataGridViewTextBoxColumn.Name = "productionDateDataGridViewTextBoxColumn";
            this.productionDateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // productionNumberDataGridViewTextBoxColumn
            // 
            this.productionNumberDataGridViewTextBoxColumn.DataPropertyName = "ProductionNumber";
            this.productionNumberDataGridViewTextBoxColumn.HeaderText = "ProductionNumber";
            this.productionNumberDataGridViewTextBoxColumn.Name = "productionNumberDataGridViewTextBoxColumn";
            this.productionNumberDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // OperatorName
            // 
            this.OperatorName.DataPropertyName = "OperatorName";
            this.OperatorName.HeaderText = "OperatorName";
            this.OperatorName.Name = "OperatorName";
            this.OperatorName.ReadOnly = true;
            // 
            // HelperName
            // 
            this.HelperName.DataPropertyName = "HelperName";
            this.HelperName.HeaderText = "HelperName";
            this.HelperName.Name = "HelperName";
            this.HelperName.ReadOnly = true;
            // 
            // PartyName
            // 
            this.PartyName.DataPropertyName = "PartyName";
            this.PartyName.HeaderText = "PartyName";
            this.PartyName.Name = "PartyName";
            this.PartyName.ReadOnly = true;
            // 
            // productionBindingSource
            // 
            this.productionBindingSource.DataSource = typeof(ChMME.BO.Production);
            // 
            // operatorBindingSource
            // 
            this.operatorBindingSource.DataSource = typeof(ChMME.BO.Employee);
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
            this.tsStandardBar.TabIndex = 41;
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
            this.tslblFormName.Size = new System.Drawing.Size(187, 41);
            this.tslblFormName.Text = "Record Production";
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
            // helperBindingSource
            // 
            this.helperBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.zariQtyTextBox);
            this.panel1.Controls.Add(this.totalYardsPrintTextBox);
            this.panel1.Controls.Add(this.totalStitchTextBox);
            this.panel1.Controls.Add(this.extensionOfProduction);
            this.panel1.Controls.Add(this.productionNumberTextBox);
            this.panel1.Controls.Add(this.sequenceQtyTextBox);
            this.panel1.Controls.Add(this.productionDateDateTimePicker);
            this.panel1.Controls.Add(this.numberOfSuitsTextBox);
            this.panel1.Controls.Add(this.completedNumberOfRoundsTextBox);
            this.panel1.Controls.Add(this.headOffTextBox);
            this.panel1.Controls.Add(this.grdColorShades);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(productionNumberLabel);
            this.panel1.Controls.Add(operatorNameLabel);
            this.panel1.Controls.Add(orderNumberLabel);
            this.panel1.Controls.Add(partyNameLabel);
            this.panel1.Controls.Add(headOffLabel);
            this.panel1.Controls.Add(label4);
            this.panel1.Controls.Add(machineNumberLabel);
            this.panel1.Controls.Add(completedNumberOfRoundsLabel);
            this.panel1.Controls.Add(numberOfSuitsLabel);
            this.panel1.Controls.Add(productionDateLabel);
            this.panel1.Controls.Add(this.machineNumberComboBox);
            this.panel1.Controls.Add(this.helperComboBox);
            this.panel1.Controls.Add(this.operatorComboBox);
            this.panel1.Controls.Add(this.orderNumberComboBox);
            this.panel1.Controls.Add(helperNameLabel);
            this.panel1.Controls.Add(this.designNameTextBox);
            this.panel1.Controls.Add(designNumberLabel);
            this.panel1.Controls.Add(this.designNumberTextBox);
            this.panel1.Controls.Add(this.partyNameTextBox);
            this.panel1.Controls.Add(stitchQuantityLabel);
            this.panel1.Controls.Add(designNameLabel);
            this.panel1.Controls.Add(this.stitchQuantityTextBox);
            this.panel1.Controls.Add(currentStitchLabel);
            this.panel1.Controls.Add(designDescriptionLabel);
            this.panel1.Controls.Add(sequenceLabel);
            this.panel1.Controls.Add(shiftLabel);
            this.panel1.Controls.Add(stitchPerYardLabel);
            this.panel1.Controls.Add(this.stitchPerYardTextBox);
            this.panel1.Controls.Add(totalYardLabel);
            this.panel1.Controls.Add(zariLabel);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 44);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1008, 361);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.backRadBtn);
            this.panel2.Controls.Add(this.galaRadBtn);
            this.panel2.Controls.Add(this.dopattaRadBtn);
            this.panel2.Controls.Add(this.frontRadBtn);
            this.panel2.Controls.Add(this.damanRadBtn);
            this.panel2.Location = new System.Drawing.Point(490, 114);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(134, 80);
            this.panel2.TabIndex = 6;
            // 
            // backRadBtn
            // 
            this.backRadBtn.AutoSize = true;
            this.backRadBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backRadBtn.Location = new System.Drawing.Point(75, 3);
            this.backRadBtn.Name = "backRadBtn";
            this.backRadBtn.Size = new System.Drawing.Size(57, 20);
            this.backRadBtn.TabIndex = 1;
            this.backRadBtn.TabStop = true;
            this.backRadBtn.Text = "Back";
            this.backRadBtn.UseVisualStyleBackColor = true;
            // 
            // galaRadBtn
            // 
            this.galaRadBtn.AutoSize = true;
            this.galaRadBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.galaRadBtn.Location = new System.Drawing.Point(75, 31);
            this.galaRadBtn.Name = "galaRadBtn";
            this.galaRadBtn.Size = new System.Drawing.Size(55, 20);
            this.galaRadBtn.TabIndex = 3;
            this.galaRadBtn.TabStop = true;
            this.galaRadBtn.Text = "Gala";
            this.galaRadBtn.UseVisualStyleBackColor = true;
            // 
            // dopattaRadBtn
            // 
            this.dopattaRadBtn.AutoSize = true;
            this.dopattaRadBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dopattaRadBtn.Location = new System.Drawing.Point(3, 3);
            this.dopattaRadBtn.Name = "dopattaRadBtn";
            this.dopattaRadBtn.Size = new System.Drawing.Size(74, 20);
            this.dopattaRadBtn.TabIndex = 0;
            this.dopattaRadBtn.TabStop = true;
            this.dopattaRadBtn.Text = "Dopatta";
            this.dopattaRadBtn.UseVisualStyleBackColor = true;
            // 
            // frontRadBtn
            // 
            this.frontRadBtn.AutoSize = true;
            this.frontRadBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frontRadBtn.Location = new System.Drawing.Point(3, 31);
            this.frontRadBtn.Name = "frontRadBtn";
            this.frontRadBtn.Size = new System.Drawing.Size(56, 20);
            this.frontRadBtn.TabIndex = 2;
            this.frontRadBtn.TabStop = true;
            this.frontRadBtn.Text = "Front";
            this.frontRadBtn.UseVisualStyleBackColor = true;
            // 
            // damanRadBtn
            // 
            this.damanRadBtn.AutoSize = true;
            this.damanRadBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.damanRadBtn.Location = new System.Drawing.Point(3, 59);
            this.damanRadBtn.Name = "damanRadBtn";
            this.damanRadBtn.Size = new System.Drawing.Size(70, 20);
            this.damanRadBtn.TabIndex = 4;
            this.damanRadBtn.TabStop = true;
            this.damanRadBtn.Text = "Daman";
            this.damanRadBtn.UseVisualStyleBackColor = true;
            // 
            // zariQtyTextBox
            // 
            this.zariQtyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.zariQtyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ZariQty", true));
            this.zariQtyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zariQtyTextBox.Location = new System.Drawing.Point(207, 294);
            this.zariQtyTextBox.Name = "zariQtyTextBox";
            this.zariQtyTextBox.Size = new System.Drawing.Size(130, 22);
            this.zariQtyTextBox.TabIndex = 12;
            // 
            // totalYardsPrintTextBox
            // 
            this.totalYardsPrintTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalYardsPrintTextBox.BackColor = System.Drawing.Color.White;
            this.totalYardsPrintTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.totalYardsPrintTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalYardsPrint", true));
            this.totalYardsPrintTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalYardsPrintTextBox.Location = new System.Drawing.Point(787, 324);
            this.totalYardsPrintTextBox.Name = "totalYardsPrintTextBox";
            this.totalYardsPrintTextBox.Size = new System.Drawing.Size(124, 15);
            this.totalYardsPrintTextBox.TabIndex = 89;
            // 
            // totalStitchTextBox
            // 
            this.totalStitchTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.totalStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalStitch", true));
            this.totalStitchTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalStitchTextBox.Location = new System.Drawing.Point(207, 324);
            this.totalStitchTextBox.Name = "totalStitchTextBox";
            this.totalStitchTextBox.Size = new System.Drawing.Size(130, 22);
            this.totalStitchTextBox.TabIndex = 13;
            // 
            // extensionOfProduction
            // 
            this.extensionOfProduction.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.extensionOfProduction.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ExtensionOfProductionNumber", true));
            this.extensionOfProduction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.extensionOfProduction.Location = new System.Drawing.Point(207, 52);
            this.extensionOfProduction.Name = "extensionOfProduction";
            this.extensionOfProduction.Size = new System.Drawing.Size(130, 22);
            this.extensionOfProduction.TabIndex = 0;
            // 
            // productionNumberTextBox
            // 
            this.productionNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.productionNumberTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.productionNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ProductionNumber", true));
            this.productionNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionNumberTextBox.Location = new System.Drawing.Point(207, 22);
            this.productionNumberTextBox.Name = "productionNumberTextBox";
            this.productionNumberTextBox.Size = new System.Drawing.Size(130, 15);
            this.productionNumberTextBox.TabIndex = 86;
            // 
            // sequenceQtyTextBox
            // 
            this.sequenceQtyTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sequenceQtyTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "SequenceQty", true));
            this.sequenceQtyTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sequenceQtyTextBox.Location = new System.Drawing.Point(207, 264);
            this.sequenceQtyTextBox.Name = "sequenceQtyTextBox";
            this.sequenceQtyTextBox.Size = new System.Drawing.Size(130, 22);
            this.sequenceQtyTextBox.TabIndex = 11;
            // 
            // productionDateDateTimePicker
            // 
            this.productionDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.productionDateDateTimePicker.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productionBindingSource, "ProductionDate", true));
            this.productionDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productionDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.productionDateDateTimePicker.Location = new System.Drawing.Point(207, 114);
            this.productionDateDateTimePicker.Name = "productionDateDateTimePicker";
            this.productionDateDateTimePicker.Size = new System.Drawing.Size(130, 22);
            this.productionDateDateTimePicker.TabIndex = 5;
            // 
            // numberOfSuitsTextBox
            // 
            this.numberOfSuitsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.numberOfSuitsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "NumberOfSuits", true));
            this.numberOfSuitsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numberOfSuitsTextBox.Location = new System.Drawing.Point(207, 234);
            this.numberOfSuitsTextBox.Name = "numberOfSuitsTextBox";
            this.numberOfSuitsTextBox.Size = new System.Drawing.Size(130, 22);
            this.numberOfSuitsTextBox.TabIndex = 10;
            // 
            // completedNumberOfRoundsTextBox
            // 
            this.completedNumberOfRoundsTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.completedNumberOfRoundsTextBox.BackColor = System.Drawing.Color.White;
            this.completedNumberOfRoundsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.completedNumberOfRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "CompletedNumberOfRounds", true));
            this.completedNumberOfRoundsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.completedNumberOfRoundsTextBox.Location = new System.Drawing.Point(787, 294);
            this.completedNumberOfRoundsTextBox.Name = "completedNumberOfRoundsTextBox";
            this.completedNumberOfRoundsTextBox.Size = new System.Drawing.Size(124, 15);
            this.completedNumberOfRoundsTextBox.TabIndex = 82;
            // 
            // headOffTextBox
            // 
            this.headOffTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.headOffTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "HeadOff", true));
            this.headOffTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headOffTextBox.Location = new System.Drawing.Point(207, 172);
            this.headOffTextBox.Name = "headOffTextBox";
            this.headOffTextBox.Size = new System.Drawing.Size(130, 22);
            this.headOffTextBox.TabIndex = 8;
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
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdColorShades.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdColorShades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdColorShades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ShadeNameColumn,
            this.ShadeQtyColumn});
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
            this.grdColorShades.Location = new System.Drawing.Point(367, 202);
            this.grdColorShades.MultiSelect = false;
            this.grdColorShades.Name = "grdColorShades";
            this.grdColorShades.RowHeadersVisible = false;
            this.grdColorShades.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdColorShades.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdColorShades.Size = new System.Drawing.Size(257, 141);
            this.grdColorShades.TabIndex = 14;
            // 
            // colorShadeBindingSource
            // 
            this.colorShadeBindingSource.DataSource = typeof(ChMME.BO.ColorShade);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.conePurchasePriceTextBox);
            this.groupBox1.Controls.Add(this.zariPurchasePriceTextBox);
            this.groupBox1.Controls.Add(this.sequncePurchasePriceTextBox);
            this.groupBox1.Controls.Add(label3);
            this.groupBox1.Controls.Add(label2);
            this.groupBox1.Controls.Add(label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(357, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(627, 51);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Unit Cost";
            // 
            // conePurchasePriceTextBox
            // 
            this.conePurchasePriceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.conePurchasePriceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.conePurchasePriceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.costCalculationBindingSource, "ThreadPurchasePrice", true));
            this.conePurchasePriceTextBox.Location = new System.Drawing.Point(94, 17);
            this.conePurchasePriceTextBox.Name = "conePurchasePriceTextBox";
            this.conePurchasePriceTextBox.Size = new System.Drawing.Size(80, 22);
            this.conePurchasePriceTextBox.TabIndex = 0;
            // 
            // costCalculationBindingSource
            // 
            this.costCalculationBindingSource.DataSource = typeof(ChMME.BO.CostCalculation);
            // 
            // zariPurchasePriceTextBox
            // 
            this.zariPurchasePriceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.zariPurchasePriceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.zariPurchasePriceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.costCalculationBindingSource, "ZariPurchasePrice", true));
            this.zariPurchasePriceTextBox.Location = new System.Drawing.Point(280, 17);
            this.zariPurchasePriceTextBox.Name = "zariPurchasePriceTextBox";
            this.zariPurchasePriceTextBox.Size = new System.Drawing.Size(80, 22);
            this.zariPurchasePriceTextBox.TabIndex = 1;
            // 
            // sequncePurchasePriceTextBox
            // 
            this.sequncePurchasePriceTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.sequncePurchasePriceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sequncePurchasePriceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.costCalculationBindingSource, "SequencePurchasePrice", true));
            this.sequncePurchasePriceTextBox.Location = new System.Drawing.Point(466, 17);
            this.sequncePurchasePriceTextBox.Name = "sequncePurchasePriceTextBox";
            this.sequncePurchasePriceTextBox.Size = new System.Drawing.Size(80, 22);
            this.sequncePurchasePriceTextBox.TabIndex = 2;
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
            this.machineNumberComboBox.Location = new System.Drawing.Point(207, 202);
            this.machineNumberComboBox.Name = "machineNumberComboBox";
            this.machineNumberComboBox.Size = new System.Drawing.Size(130, 24);
            this.machineNumberComboBox.TabIndex = 9;
            // 
            // helperComboBox
            // 
            this.helperComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.helperComboBox.BackColor = System.Drawing.Color.Khaki;
            this.helperComboBox.DataSource = this.helperBindingSource;
            this.helperComboBox.DisplayMember = "EmployeeName";
            this.helperComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helperComboBox.FormattingEnabled = true;
            this.helperComboBox.Location = new System.Drawing.Point(490, 82);
            this.helperComboBox.Name = "helperComboBox";
            this.helperComboBox.Size = new System.Drawing.Size(124, 24);
            this.helperComboBox.TabIndex = 3;
            this.helperComboBox.ValueMember = "PkEmployeeId";
            // 
            // operatorComboBox
            // 
            this.operatorComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.operatorComboBox.BackColor = System.Drawing.Color.Khaki;
            this.operatorComboBox.DataSource = this.operatorBindingSource;
            this.operatorComboBox.DisplayMember = "EmployeeName";
            this.operatorComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operatorComboBox.FormattingEnabled = true;
            this.operatorComboBox.Location = new System.Drawing.Point(207, 82);
            this.operatorComboBox.Name = "operatorComboBox";
            this.operatorComboBox.Size = new System.Drawing.Size(130, 24);
            this.operatorComboBox.TabIndex = 2;
            this.operatorComboBox.ValueMember = "PkEmployeeId";
            // 
            // orderNumberComboBox
            // 
            this.orderNumberComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderNumberComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.orderNumberComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.AllSystemSources;
            this.orderNumberComboBox.BackColor = System.Drawing.Color.Khaki;
            this.orderNumberComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "FkOrderID", true));
            this.orderNumberComboBox.DataSource = this.orderBindingSource;
            this.orderNumberComboBox.DisplayMember = "OrderNumber";
            this.orderNumberComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderNumberComboBox.FormattingEnabled = true;
            this.orderNumberComboBox.Location = new System.Drawing.Point(787, 82);
            this.orderNumberComboBox.Name = "orderNumberComboBox";
            this.orderNumberComboBox.Size = new System.Drawing.Size(124, 24);
            this.orderNumberComboBox.TabIndex = 4;
            this.orderNumberComboBox.ValueMember = "PkOrderID";
            this.orderNumberComboBox.SelectionChangeCommitted += new System.EventHandler(this.billNumberComboBox_SelectionChangeCommitted);
            // 
            // orderBindingSource
            // 
            this.orderBindingSource.DataSource = typeof(ChMME.BO.Order);
            // 
            // designNameTextBox
            // 
            this.designNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNameTextBox.BackColor = System.Drawing.Color.White;
            this.designNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.designNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "DesignName", true));
            this.designNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNameTextBox.Location = new System.Drawing.Point(787, 172);
            this.designNameTextBox.Name = "designNameTextBox";
            this.designNameTextBox.ReadOnly = true;
            this.designNameTextBox.Size = new System.Drawing.Size(124, 15);
            this.designNameTextBox.TabIndex = 65;
            // 
            // designNumberTextBox
            // 
            this.designNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designNumberTextBox.BackColor = System.Drawing.Color.White;
            this.designNumberTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.designNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "DesignNumber", true));
            this.designNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designNumberTextBox.Location = new System.Drawing.Point(787, 145);
            this.designNumberTextBox.Name = "designNumberTextBox";
            this.designNumberTextBox.ReadOnly = true;
            this.designNumberTextBox.Size = new System.Drawing.Size(124, 15);
            this.designNumberTextBox.TabIndex = 67;
            // 
            // partyNameTextBox
            // 
            this.partyNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextBox.BackColor = System.Drawing.Color.White;
            this.partyNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.partyNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "PartyName", true));
            this.partyNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partyNameTextBox.Location = new System.Drawing.Point(787, 114);
            this.partyNameTextBox.Name = "partyNameTextBox";
            this.partyNameTextBox.ReadOnly = true;
            this.partyNameTextBox.Size = new System.Drawing.Size(124, 15);
            this.partyNameTextBox.TabIndex = 71;
            // 
            // stitchQuantityTextBox
            // 
            this.stitchQuantityTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.stitchQuantityTextBox.BackColor = System.Drawing.Color.White;
            this.stitchQuantityTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stitchQuantityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.orderBindingSource, "StitchQuantity", true));
            this.stitchQuantityTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchQuantityTextBox.Location = new System.Drawing.Point(787, 202);
            this.stitchQuantityTextBox.Name = "stitchQuantityTextBox";
            this.stitchQuantityTextBox.ReadOnly = true;
            this.stitchQuantityTextBox.Size = new System.Drawing.Size(124, 15);
            this.stitchQuantityTextBox.TabIndex = 73;
            this.stitchQuantityTextBox.TextChanged += new System.EventHandler(this.stitchQuantityTextBox_TextChanged);
            // 
            // stitchPerYardTextBox
            // 
            this.stitchPerYardTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.stitchPerYardTextBox.BackColor = System.Drawing.Color.White;
            this.stitchPerYardTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.stitchPerYardTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stitchPerYardTextBox.Location = new System.Drawing.Point(787, 264);
            this.stitchPerYardTextBox.Name = "stitchPerYardTextBox";
            this.stitchPerYardTextBox.ReadOnly = true;
            this.stitchPerYardTextBox.Size = new System.Drawing.Size(124, 15);
            this.stitchPerYardTextBox.TabIndex = 55;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.dayRadioButton);
            this.panel3.Controls.Add(this.nightRadioButton);
            this.panel3.Location = new System.Drawing.Point(207, 142);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(130, 25);
            this.panel3.TabIndex = 7;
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
            // ShadeNameColumn
            // 
            this.ShadeNameColumn.DataPropertyName = "ShadeNameColumn";
            this.ShadeNameColumn.HeaderText = "Shade Name";
            this.ShadeNameColumn.Name = "ShadeNameColumn";
            // 
            // ShadeQtyColumn
            // 
            this.ShadeQtyColumn.DataPropertyName = "ShadeNameQtyColumn";
            this.ShadeQtyColumn.HeaderText = "Shade %";
            this.ShadeQtyColumn.Name = "ShadeQtyColumn";
            // 
            // frmProduction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tsStandardBar);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmProduction";
            this.Text = "Production";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProduction_FormClosing);
            this.Load += new System.EventHandler(this.frmProduction_Load);
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colorShadeBindingSource)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.costCalculationBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fabricNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalStitchDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn headOffDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn suitsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalYardDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource operatorBindingSource;
        private System.Windows.Forms.BindingSource helperBindingSource;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox designNameTextBox;
        private System.Windows.Forms.TextBox designNumberTextBox;
        private System.Windows.Forms.TextBox partyNameTextBox;
        private System.Windows.Forms.TextBox stitchQuantityTextBox;
        private System.Windows.Forms.TextBox stitchPerYardTextBox;
        private System.Windows.Forms.ComboBox orderNumberComboBox;
        private System.Windows.Forms.ComboBox machineNumberComboBox;
        private System.Windows.Forms.ComboBox helperComboBox;
        private System.Windows.Forms.ComboBox operatorComboBox;
        private System.Windows.Forms.RadioButton dayRadioButton;
        private System.Windows.Forms.RadioButton nightRadioButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn fkOperatorIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fkHelperIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fkBillingIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView grdColorShades;
        private System.Windows.Forms.BindingSource productionBindingSource;
        private System.Windows.Forms.TextBox completedNumberOfRoundsTextBox;
        private System.Windows.Forms.TextBox headOffTextBox;
        private System.Windows.Forms.TextBox numberOfSuitsTextBox;
        private System.Windows.Forms.DateTimePicker productionDateDateTimePicker;
        private System.Windows.Forms.TextBox productionNumberTextBox;
        private System.Windows.Forms.TextBox sequenceQtyTextBox;
        private System.Windows.Forms.TextBox totalStitchTextBox;
        private System.Windows.Forms.TextBox totalYardsPrintTextBox;
        private System.Windows.Forms.TextBox zariQtyTextBox;
        private System.Windows.Forms.BindingSource orderBindingSource;
        private System.Windows.Forms.TextBox conePurchasePriceTextBox;
        private System.Windows.Forms.BindingSource costCalculationBindingSource;
        private System.Windows.Forms.TextBox zariPurchasePriceTextBox;
        private System.Windows.Forms.TextBox sequncePurchasePriceTextBox;
        private System.Windows.Forms.TextBox extensionOfProduction;
        private System.Windows.Forms.DataGridViewTextBoxColumn productionDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productionNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn OperatorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn HelperName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PartyName;
        private System.Windows.Forms.BindingSource colorShadeBindingSource;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton damanRadBtn;
        private System.Windows.Forms.RadioButton galaRadBtn;
        private System.Windows.Forms.RadioButton dopattaRadBtn;
        private System.Windows.Forms.RadioButton backRadBtn;
        private System.Windows.Forms.RadioButton frontRadBtn;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeQtyColumn;
    }
}