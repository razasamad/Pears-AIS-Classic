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
            System.Windows.Forms.Label zariLabel;
            System.Windows.Forms.Label totalYardLabel;
            System.Windows.Forms.Label totalStitchLabel;
            System.Windows.Forms.Label suitsLabel;
            System.Windows.Forms.Label stitchYardLabel;
            System.Windows.Forms.Label shiftLabel;
            System.Windows.Forms.Label sequenceLabel;
            System.Windows.Forms.Label previousStitchLabel;
            System.Windows.Forms.Label partyNameLabel;
            System.Windows.Forms.Label headOffLabel;
            System.Windows.Forms.Label fkOperatorIdLabel;
            System.Windows.Forms.Label fkHelperIdLabel;
            System.Windows.Forms.Label fabricNameLabel;
            System.Windows.Forms.Label designStitchLabel;
            System.Windows.Forms.Label designNameLabel;
            System.Windows.Forms.Label descriptionLabel;
            System.Windows.Forms.Label dateLabel;
            System.Windows.Forms.Label currentStitchLabel;
            System.Windows.Forms.Label colorCodeLabel;
            System.Windows.Forms.Label numberOfRoundsLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProduction));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.productionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.billingBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dsPartyName = new ChMME.dsPartyName();
            this.helperBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.operatorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gbSearchResult = new System.Windows.Forms.GroupBox();
            this.grdSearch = new System.Windows.Forms.DataGridView();
            this.newToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.openToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.saveToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.printToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.cutToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.copyToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.pasteToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.helpToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tsbtnAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbtnDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbtnSave = new System.Windows.Forms.ToolStripButton();
            this.tssep1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtnSearch = new System.Windows.Forms.ToolStripButton();
            this.tslblFormName = new System.Windows.Forms.ToolStripLabel();
            this.tsbtnClear = new System.Windows.Forms.ToolStripButton();
            this.billingTableAdapter = new ChMME.dsPartyNameTableAdapters.BillingTableAdapter();
            this.tableAdapterManager = new ChMME.dsPartyNameTableAdapters.TableAdapterManager();
            this.zariTextBox = new System.Windows.Forms.TextBox();
            this.totalYardTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.totalStitchTextBox = new System.Windows.Forms.TextBox();
            this.suitsTextBox = new System.Windows.Forms.TextBox();
            this.stitchYardTextBox = new System.Windows.Forms.TextBox();
            this.sequenceTextBox = new System.Windows.Forms.TextBox();
            this.previousStitchTextBox = new System.Windows.Forms.TextBox();
            this.numberOfRoundsTextBox = new System.Windows.Forms.TextBox();
            this.headOffTextBox = new System.Windows.Forms.TextBox();
            this.fabricNameTextBox = new System.Windows.Forms.TextBox();
            this.designStitchTextBox = new System.Windows.Forms.TextBox();
            this.designNameTextBox = new System.Windows.Forms.TextBox();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.dateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.currentStitchTextBox = new System.Windows.Forms.TextBox();
            this.colorCodeTextBox = new System.Windows.Forms.TextBox();
            this.cboOperator = new System.Windows.Forms.ComboBox();
            this.cboHelper = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.shiftRadioButton = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.partyNameCombobox = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCostPerXYZstitches = new System.Windows.Forms.Label();
            this.lblXYZ = new System.Windows.Forms.Label();
            this.dateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.designNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fabricNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalStitchDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.headOffDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.suitsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalYardDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Shift = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            zariLabel = new System.Windows.Forms.Label();
            totalYardLabel = new System.Windows.Forms.Label();
            totalStitchLabel = new System.Windows.Forms.Label();
            suitsLabel = new System.Windows.Forms.Label();
            stitchYardLabel = new System.Windows.Forms.Label();
            shiftLabel = new System.Windows.Forms.Label();
            sequenceLabel = new System.Windows.Forms.Label();
            previousStitchLabel = new System.Windows.Forms.Label();
            partyNameLabel = new System.Windows.Forms.Label();
            headOffLabel = new System.Windows.Forms.Label();
            fkOperatorIdLabel = new System.Windows.Forms.Label();
            fkHelperIdLabel = new System.Windows.Forms.Label();
            fabricNameLabel = new System.Windows.Forms.Label();
            designStitchLabel = new System.Windows.Forms.Label();
            designNameLabel = new System.Windows.Forms.Label();
            descriptionLabel = new System.Windows.Forms.Label();
            dateLabel = new System.Windows.Forms.Label();
            currentStitchLabel = new System.Windows.Forms.Label();
            colorCodeLabel = new System.Windows.Forms.Label();
            numberOfRoundsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPartyName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).BeginInit();
            this.gbSearchResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).BeginInit();
            this.tsStandardBar.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // zariLabel
            // 
            zariLabel.AutoSize = true;
            zariLabel.Location = new System.Drawing.Point(451, 238);
            zariLabel.Name = "zariLabel";
            zariLabel.Size = new System.Drawing.Size(28, 13);
            zariLabel.TabIndex = 82;
            zariLabel.Text = "Zari:";
            // 
            // totalYardLabel
            // 
            totalYardLabel.AutoSize = true;
            totalYardLabel.Location = new System.Drawing.Point(420, 291);
            totalYardLabel.Name = "totalYardLabel";
            totalYardLabel.Size = new System.Drawing.Size(59, 13);
            totalYardLabel.TabIndex = 80;
            totalYardLabel.Text = "Total Yard:";
            // 
            // totalStitchLabel
            // 
            totalStitchLabel.AutoSize = true;
            totalStitchLabel.Location = new System.Drawing.Point(126, 289);
            totalStitchLabel.Name = "totalStitchLabel";
            totalStitchLabel.Size = new System.Drawing.Size(64, 13);
            totalStitchLabel.TabIndex = 78;
            totalStitchLabel.Text = "Total Stitch:";
            // 
            // suitsLabel
            // 
            suitsLabel.AutoSize = true;
            suitsLabel.Location = new System.Drawing.Point(446, 263);
            suitsLabel.Name = "suitsLabel";
            suitsLabel.Size = new System.Drawing.Size(33, 13);
            suitsLabel.TabIndex = 76;
            suitsLabel.Text = "Suits:";
            // 
            // stitchYardLabel
            // 
            stitchYardLabel.AutoSize = true;
            stitchYardLabel.Location = new System.Drawing.Point(128, 261);
            stitchYardLabel.Name = "stitchYardLabel";
            stitchYardLabel.Size = new System.Drawing.Size(62, 13);
            stitchYardLabel.TabIndex = 74;
            stitchYardLabel.Text = "Stitch Yard:";
            // 
            // shiftLabel
            // 
            shiftLabel.AutoSize = true;
            shiftLabel.Location = new System.Drawing.Point(159, 74);
            shiftLabel.Name = "shiftLabel";
            shiftLabel.Size = new System.Drawing.Size(31, 13);
            shiftLabel.TabIndex = 73;
            shiftLabel.Text = "Shift:";
            // 
            // sequenceLabel
            // 
            sequenceLabel.AutoSize = true;
            sequenceLabel.Location = new System.Drawing.Point(131, 235);
            sequenceLabel.Name = "sequenceLabel";
            sequenceLabel.Size = new System.Drawing.Size(59, 13);
            sequenceLabel.TabIndex = 71;
            sequenceLabel.Text = "Sequence:";
            // 
            // previousStitchLabel
            // 
            previousStitchLabel.AutoSize = true;
            previousStitchLabel.Location = new System.Drawing.Point(398, 183);
            previousStitchLabel.Name = "previousStitchLabel";
            previousStitchLabel.Size = new System.Drawing.Size(81, 13);
            previousStitchLabel.TabIndex = 69;
            previousStitchLabel.Text = "Previous Stitch:";
            // 
            // partyNameLabel
            // 
            partyNameLabel.AutoSize = true;
            partyNameLabel.Location = new System.Drawing.Point(125, 103);
            partyNameLabel.Name = "partyNameLabel";
            partyNameLabel.Size = new System.Drawing.Size(65, 13);
            partyNameLabel.TabIndex = 67;
            partyNameLabel.Text = "Party Name:";
            // 
            // headOffLabel
            // 
            headOffLabel.AutoSize = true;
            headOffLabel.Location = new System.Drawing.Point(137, 208);
            headOffLabel.Name = "headOffLabel";
            headOffLabel.Size = new System.Drawing.Size(53, 13);
            headOffLabel.TabIndex = 64;
            headOffLabel.Text = "Head Off:";
            // 
            // fkOperatorIdLabel
            // 
            fkOperatorIdLabel.AutoSize = true;
            fkOperatorIdLabel.Location = new System.Drawing.Point(108, 47);
            fkOperatorIdLabel.Name = "fkOperatorIdLabel";
            fkOperatorIdLabel.Size = new System.Drawing.Size(82, 13);
            fkOperatorIdLabel.TabIndex = 63;
            fkOperatorIdLabel.Text = "Operator Name:";
            // 
            // fkHelperIdLabel
            // 
            fkHelperIdLabel.AutoSize = true;
            fkHelperIdLabel.Location = new System.Drawing.Point(407, 45);
            fkHelperIdLabel.Name = "fkHelperIdLabel";
            fkHelperIdLabel.Size = new System.Drawing.Size(72, 13);
            fkHelperIdLabel.TabIndex = 62;
            fkHelperIdLabel.Text = "Helper Name:";
            // 
            // fabricNameLabel
            // 
            fabricNameLabel.AutoSize = true;
            fabricNameLabel.Location = new System.Drawing.Point(408, 103);
            fabricNameLabel.Name = "fabricNameLabel";
            fabricNameLabel.Size = new System.Drawing.Size(70, 13);
            fabricNameLabel.TabIndex = 60;
            fabricNameLabel.Text = "Fabric Name:";
            // 
            // designStitchLabel
            // 
            designStitchLabel.AutoSize = true;
            designStitchLabel.Location = new System.Drawing.Point(406, 131);
            designStitchLabel.Name = "designStitchLabel";
            designStitchLabel.Size = new System.Drawing.Size(73, 13);
            designStitchLabel.TabIndex = 58;
            designStitchLabel.Text = "Design Stitch:";
            // 
            // designNameLabel
            // 
            designNameLabel.AutoSize = true;
            designNameLabel.Location = new System.Drawing.Point(116, 129);
            designNameLabel.Name = "designNameLabel";
            designNameLabel.Size = new System.Drawing.Size(74, 13);
            designNameLabel.TabIndex = 56;
            designNameLabel.Text = "Design Name:";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new System.Drawing.Point(416, 157);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(63, 13);
            descriptionLabel.TabIndex = 54;
            descriptionLabel.Text = "Description:";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Location = new System.Drawing.Point(157, 19);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new System.Drawing.Size(33, 13);
            dateLabel.TabIndex = 52;
            dateLabel.Text = "Date:";
            // 
            // currentStitchLabel
            // 
            currentStitchLabel.AutoSize = true;
            currentStitchLabel.Location = new System.Drawing.Point(116, 180);
            currentStitchLabel.Name = "currentStitchLabel";
            currentStitchLabel.Size = new System.Drawing.Size(74, 13);
            currentStitchLabel.TabIndex = 50;
            currentStitchLabel.Text = "Current Stitch:";
            // 
            // colorCodeLabel
            // 
            colorCodeLabel.AutoSize = true;
            colorCodeLabel.Location = new System.Drawing.Point(128, 155);
            colorCodeLabel.Name = "colorCodeLabel";
            colorCodeLabel.Size = new System.Drawing.Size(62, 13);
            colorCodeLabel.TabIndex = 48;
            colorCodeLabel.Text = "Color Code:";
            // 
            // numberOfRoundsLabel
            // 
            numberOfRoundsLabel.AutoSize = true;
            numberOfRoundsLabel.Location = new System.Drawing.Point(378, 209);
            numberOfRoundsLabel.Name = "numberOfRoundsLabel";
            numberOfRoundsLabel.Size = new System.Drawing.Size(101, 13);
            numberOfRoundsLabel.TabIndex = 88;
            numberOfRoundsLabel.Text = "Number Of Rounds:";
            // 
            // productionBindingSource
            // 
            this.productionBindingSource.DataSource = typeof(ChMME.BO.Production);
            // 
            // billingBindingSource
            // 
            this.billingBindingSource.DataMember = "Billing";
            this.billingBindingSource.DataSource = this.dsPartyName;
            // 
            // dsPartyName
            // 
            this.dsPartyName.DataSetName = "dsPartyName";
            this.dsPartyName.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // helperBindingSource
            // 
            this.helperBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // operatorBindingSource
            // 
            this.operatorBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // gbSearchResult
            // 
            this.gbSearchResult.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.gbSearchResult.BackColor = System.Drawing.Color.Transparent;
            this.gbSearchResult.Controls.Add(this.grdSearch);
            this.gbSearchResult.Location = new System.Drawing.Point(0, 405);
            this.gbSearchResult.Name = "gbSearchResult";
            this.gbSearchResult.Size = new System.Drawing.Size(792, 227);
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
            this.dateDataGridViewTextBoxColumn,
            this.designNameDataGridViewTextBoxColumn,
            this.fabricNameDataGridViewTextBoxColumn,
            this.totalStitchDataGridViewTextBoxColumn,
            this.headOffDataGridViewTextBoxColumn,
            this.suitsDataGridViewTextBoxColumn,
            this.totalYardDataGridViewTextBoxColumn,
            this.totalAmountDataGridViewTextBoxColumn,
            this.Shift});
            this.grdSearch.DataSource = this.productionBindingSource;
            this.grdSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdSearch.Location = new System.Drawing.Point(3, 16);
            this.grdSearch.MultiSelect = false;
            this.grdSearch.Name = "grdSearch";
            this.grdSearch.ReadOnly = true;
            this.grdSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdSearch.Size = new System.Drawing.Size(786, 208);
            this.grdSearch.TabIndex = 110;
            this.grdSearch.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdSearch_CellMouseClick);
            // 
            // newToolStripButton
            // 
            this.newToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.newToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("newToolStripButton.Image")));
            this.newToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.newToolStripButton.Name = "newToolStripButton";
            this.newToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.newToolStripButton.Text = "&New";
            // 
            // openToolStripButton
            // 
            this.openToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.openToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("openToolStripButton.Image")));
            this.openToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openToolStripButton.Name = "openToolStripButton";
            this.openToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.openToolStripButton.Text = "&Open";
            // 
            // saveToolStripButton
            // 
            this.saveToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.saveToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("saveToolStripButton.Image")));
            this.saveToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.saveToolStripButton.Name = "saveToolStripButton";
            this.saveToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.saveToolStripButton.Text = "&Save";
            // 
            // printToolStripButton
            // 
            this.printToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.printToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("printToolStripButton.Image")));
            this.printToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.printToolStripButton.Name = "printToolStripButton";
            this.printToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.printToolStripButton.Text = "&Print";
            // 
            // toolStripSeparator
            // 
            this.toolStripSeparator.Name = "toolStripSeparator";
            this.toolStripSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // cutToolStripButton
            // 
            this.cutToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.cutToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("cutToolStripButton.Image")));
            this.cutToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cutToolStripButton.Name = "cutToolStripButton";
            this.cutToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.cutToolStripButton.Text = "C&ut";
            // 
            // copyToolStripButton
            // 
            this.copyToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.copyToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("copyToolStripButton.Image")));
            this.copyToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.copyToolStripButton.Name = "copyToolStripButton";
            this.copyToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.copyToolStripButton.Text = "&Copy";
            // 
            // pasteToolStripButton
            // 
            this.pasteToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pasteToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("pasteToolStripButton.Image")));
            this.pasteToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pasteToolStripButton.Name = "pasteToolStripButton";
            this.pasteToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.pasteToolStripButton.Text = "&Paste";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // helpToolStripButton
            // 
            this.helpToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.helpToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("helpToolStripButton.Image")));
            this.helpToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.helpToolStripButton.Name = "helpToolStripButton";
            this.helpToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.helpToolStripButton.Text = "He&lp";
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
            this.tsStandardBar.Size = new System.Drawing.Size(792, 44);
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
            this.tslblFormName.Size = new System.Drawing.Size(114, 41);
            this.tslblFormName.Text = "Production";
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
            // billingTableAdapter
            // 
            this.billingTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.BillingTableAdapter = this.billingTableAdapter;
            this.tableAdapterManager.UpdateOrder = ChMME.dsPartyNameTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // zariTextBox
            // 
            this.zariTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "Zari", true));
            this.zariTextBox.Location = new System.Drawing.Point(487, 234);
            this.zariTextBox.MaxLength = 50;
            this.zariTextBox.Name = "zariTextBox";
            this.zariTextBox.Size = new System.Drawing.Size(158, 20);
            this.zariTextBox.TabIndex = 85;
            // 
            // totalYardTextBox
            // 
            this.totalYardTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalYard", true));
            this.totalYardTextBox.Location = new System.Drawing.Point(487, 287);
            this.totalYardTextBox.MaxLength = 5;
            this.totalYardTextBox.Name = "totalYardTextBox";
            this.totalYardTextBox.Size = new System.Drawing.Size(158, 20);
            this.totalYardTextBox.TabIndex = 105;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(90, 315);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 17);
            this.label1.TabIndex = 80;
            this.label1.Text = "Total Amount:";
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalAmount", true));
            this.lblTotalAmount.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(196, 315);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(0, 17);
            this.lblTotalAmount.TabIndex = 80;
            // 
            // totalStitchTextBox
            // 
            this.totalStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "TotalStitch", true));
            this.totalStitchTextBox.Location = new System.Drawing.Point(199, 285);
            this.totalStitchTextBox.MaxLength = 15;
            this.totalStitchTextBox.Name = "totalStitchTextBox";
            this.totalStitchTextBox.ReadOnly = true;
            this.totalStitchTextBox.Size = new System.Drawing.Size(158, 20);
            this.totalStitchTextBox.TabIndex = 100;
            // 
            // suitsTextBox
            // 
            this.suitsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "Suits", true));
            this.suitsTextBox.Location = new System.Drawing.Point(487, 259);
            this.suitsTextBox.MaxLength = 5;
            this.suitsTextBox.Name = "suitsTextBox";
            this.suitsTextBox.Size = new System.Drawing.Size(158, 20);
            this.suitsTextBox.TabIndex = 95;
            // 
            // stitchYardTextBox
            // 
            this.stitchYardTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "StitchYard", true));
            this.stitchYardTextBox.Location = new System.Drawing.Point(199, 257);
            this.stitchYardTextBox.MaxLength = 5;
            this.stitchYardTextBox.Name = "stitchYardTextBox";
            this.stitchYardTextBox.Size = new System.Drawing.Size(158, 20);
            this.stitchYardTextBox.TabIndex = 90;
            // 
            // sequenceTextBox
            // 
            this.sequenceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "Sequence", true));
            this.sequenceTextBox.Location = new System.Drawing.Point(199, 231);
            this.sequenceTextBox.MaxLength = 50;
            this.sequenceTextBox.Name = "sequenceTextBox";
            this.sequenceTextBox.Size = new System.Drawing.Size(158, 20);
            this.sequenceTextBox.TabIndex = 80;
            // 
            // previousStitchTextBox
            // 
            this.previousStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "PreviousStitch", true));
            this.previousStitchTextBox.Location = new System.Drawing.Point(487, 179);
            this.previousStitchTextBox.MaxLength = 12;
            this.previousStitchTextBox.Name = "previousStitchTextBox";
            this.previousStitchTextBox.Size = new System.Drawing.Size(158, 20);
            this.previousStitchTextBox.TabIndex = 65;
            this.previousStitchTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.previousStitchTextBox_Validating);
            // 
            // numberOfRoundsTextBox
            // 
            this.numberOfRoundsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "NumberOfRounds", true));
            this.numberOfRoundsTextBox.Location = new System.Drawing.Point(487, 205);
            this.numberOfRoundsTextBox.MaxLength = 5;
            this.numberOfRoundsTextBox.Name = "numberOfRoundsTextBox";
            this.numberOfRoundsTextBox.Size = new System.Drawing.Size(158, 20);
            this.numberOfRoundsTextBox.TabIndex = 75;
            // 
            // headOffTextBox
            // 
            this.headOffTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "HeadOff", true));
            this.headOffTextBox.Location = new System.Drawing.Point(199, 204);
            this.headOffTextBox.MaxLength = 50;
            this.headOffTextBox.Name = "headOffTextBox";
            this.headOffTextBox.Size = new System.Drawing.Size(158, 20);
            this.headOffTextBox.TabIndex = 70;
            // 
            // fabricNameTextBox
            // 
            this.fabricNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "FabricName", true));
            this.fabricNameTextBox.Location = new System.Drawing.Point(487, 99);
            this.fabricNameTextBox.MaxLength = 50;
            this.fabricNameTextBox.Name = "fabricNameTextBox";
            this.fabricNameTextBox.Size = new System.Drawing.Size(158, 20);
            this.fabricNameTextBox.TabIndex = 35;
            // 
            // designStitchTextBox
            // 
            this.designStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "DesignStitch", true));
            this.designStitchTextBox.Location = new System.Drawing.Point(487, 127);
            this.designStitchTextBox.MaxLength = 12;
            this.designStitchTextBox.Name = "designStitchTextBox";
            this.designStitchTextBox.Size = new System.Drawing.Size(158, 20);
            this.designStitchTextBox.TabIndex = 45;
            // 
            // designNameTextBox
            // 
            this.designNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "DesignName", true));
            this.designNameTextBox.Location = new System.Drawing.Point(199, 125);
            this.designNameTextBox.MaxLength = 50;
            this.designNameTextBox.Name = "designNameTextBox";
            this.designNameTextBox.Size = new System.Drawing.Size(158, 20);
            this.designNameTextBox.TabIndex = 40;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "Description", true));
            this.descriptionTextBox.Location = new System.Drawing.Point(487, 153);
            this.descriptionTextBox.MaxLength = 50;
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(158, 20);
            this.descriptionTextBox.TabIndex = 55;
            // 
            // dateDateTimePicker
            // 
            this.dateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.dateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.productionBindingSource, "Date", true));
            this.dateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateDateTimePicker.Location = new System.Drawing.Point(199, 15);
            this.dateDateTimePicker.Name = "dateDateTimePicker";
            this.dateDateTimePicker.Size = new System.Drawing.Size(158, 20);
            this.dateDateTimePicker.TabIndex = 5;
            // 
            // currentStitchTextBox
            // 
            this.currentStitchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "CurrentStitch", true));
            this.currentStitchTextBox.Location = new System.Drawing.Point(199, 176);
            this.currentStitchTextBox.MaxLength = 12;
            this.currentStitchTextBox.Name = "currentStitchTextBox";
            this.currentStitchTextBox.Size = new System.Drawing.Size(158, 20);
            this.currentStitchTextBox.TabIndex = 60;
            this.currentStitchTextBox.Validating += new System.ComponentModel.CancelEventHandler(this.currentStitchTextBox_Validating);
            // 
            // colorCodeTextBox
            // 
            this.colorCodeTextBox.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.colorCodeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.productionBindingSource, "ColorCode", true));
            this.colorCodeTextBox.Location = new System.Drawing.Point(199, 151);
            this.colorCodeTextBox.MaxLength = 50;
            this.colorCodeTextBox.Name = "colorCodeTextBox";
            this.colorCodeTextBox.Size = new System.Drawing.Size(158, 20);
            this.colorCodeTextBox.TabIndex = 50;
            // 
            // cboOperator
            // 
            this.cboOperator.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "FkOperatorId", true));
            this.cboOperator.DataSource = this.operatorBindingSource;
            this.cboOperator.DisplayMember = "EmployeeName";
            this.cboOperator.FormattingEnabled = true;
            this.cboOperator.Location = new System.Drawing.Point(199, 43);
            this.cboOperator.Name = "cboOperator";
            this.cboOperator.Size = new System.Drawing.Size(158, 21);
            this.cboOperator.TabIndex = 10;
            this.cboOperator.ValueMember = "PkEmployeeId";
            // 
            // cboHelper
            // 
            this.cboHelper.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "FkHelperId", true));
            this.cboHelper.DataSource = this.helperBindingSource;
            this.cboHelper.DisplayMember = "EmployeeName";
            this.cboHelper.FormattingEnabled = true;
            this.cboHelper.Location = new System.Drawing.Point(487, 41);
            this.cboHelper.Name = "cboHelper";
            this.cboHelper.Size = new System.Drawing.Size(158, 21);
            this.cboHelper.TabIndex = 15;
            this.cboHelper.ValueMember = "PkEmployeeId";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.shiftRadioButton);
            this.panel2.Controls.Add(this.radioButton1);
            this.panel2.Location = new System.Drawing.Point(199, 72);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(109, 19);
            this.panel2.TabIndex = 106;
            // 
            // shiftRadioButton
            // 
            this.shiftRadioButton.AutoSize = true;
            this.shiftRadioButton.Checked = true;
            this.shiftRadioButton.Location = new System.Drawing.Point(6, 1);
            this.shiftRadioButton.Name = "shiftRadioButton";
            this.shiftRadioButton.Size = new System.Drawing.Size(44, 17);
            this.shiftRadioButton.TabIndex = 20;
            this.shiftRadioButton.TabStop = true;
            this.shiftRadioButton.Text = "Day";
            this.shiftRadioButton.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.DataBindings.Add(new System.Windows.Forms.Binding("Checked", this.productionBindingSource, "Shift", true));
            this.radioButton1.Location = new System.Drawing.Point(56, 1);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(50, 17);
            this.radioButton1.TabIndex = 25;
            this.radioButton1.Text = "Night";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // partyNameCombobox
            // 
            this.partyNameCombobox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.productionBindingSource, "FkBillingId", true));
            this.partyNameCombobox.DataSource = this.billingBindingSource;
            this.partyNameCombobox.DisplayMember = "InvoiceTo";
            this.partyNameCombobox.FormattingEnabled = true;
            this.partyNameCombobox.Location = new System.Drawing.Point(199, 99);
            this.partyNameCombobox.Name = "partyNameCombobox";
            this.partyNameCombobox.Size = new System.Drawing.Size(158, 21);
            this.partyNameCombobox.TabIndex = 107;
            this.partyNameCombobox.ValueMember = "pkBillingId";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.partyNameCombobox);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(numberOfRoundsLabel);
            this.panel1.Controls.Add(this.cboHelper);
            this.panel1.Controls.Add(this.cboOperator);
            this.panel1.Controls.Add(colorCodeLabel);
            this.panel1.Controls.Add(this.colorCodeTextBox);
            this.panel1.Controls.Add(currentStitchLabel);
            this.panel1.Controls.Add(this.currentStitchTextBox);
            this.panel1.Controls.Add(dateLabel);
            this.panel1.Controls.Add(this.dateDateTimePicker);
            this.panel1.Controls.Add(descriptionLabel);
            this.panel1.Controls.Add(this.descriptionTextBox);
            this.panel1.Controls.Add(designNameLabel);
            this.panel1.Controls.Add(this.designNameTextBox);
            this.panel1.Controls.Add(designStitchLabel);
            this.panel1.Controls.Add(this.designStitchTextBox);
            this.panel1.Controls.Add(fabricNameLabel);
            this.panel1.Controls.Add(this.fabricNameTextBox);
            this.panel1.Controls.Add(fkHelperIdLabel);
            this.panel1.Controls.Add(fkOperatorIdLabel);
            this.panel1.Controls.Add(headOffLabel);
            this.panel1.Controls.Add(this.headOffTextBox);
            this.panel1.Controls.Add(this.numberOfRoundsTextBox);
            this.panel1.Controls.Add(partyNameLabel);
            this.panel1.Controls.Add(previousStitchLabel);
            this.panel1.Controls.Add(this.previousStitchTextBox);
            this.panel1.Controls.Add(sequenceLabel);
            this.panel1.Controls.Add(this.sequenceTextBox);
            this.panel1.Controls.Add(shiftLabel);
            this.panel1.Controls.Add(stitchYardLabel);
            this.panel1.Controls.Add(this.stitchYardTextBox);
            this.panel1.Controls.Add(suitsLabel);
            this.panel1.Controls.Add(this.suitsTextBox);
            this.panel1.Controls.Add(totalStitchLabel);
            this.panel1.Controls.Add(this.totalStitchTextBox);
            this.panel1.Controls.Add(this.lblTotalAmount);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(totalYardLabel);
            this.panel1.Controls.Add(this.totalYardTextBox);
            this.panel1.Controls.Add(zariLabel);
            this.panel1.Controls.Add(this.zariTextBox);
            this.panel1.Location = new System.Drawing.Point(11, 58);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(770, 341);
            this.panel1.TabIndex = 19;
            // 
            // lblCostPerXYZstitches
            // 
            this.lblCostPerXYZstitches.AutoSize = true;
            this.lblCostPerXYZstitches.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "CostPerXYZstitches", true));
            this.lblCostPerXYZstitches.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPerXYZstitches.Location = new System.Drawing.Point(614, 368);
            this.lblCostPerXYZstitches.Name = "lblCostPerXYZstitches";
            this.lblCostPerXYZstitches.Size = new System.Drawing.Size(156, 17);
            this.lblCostPerXYZstitches.TabIndex = 80;
            this.lblCostPerXYZstitches.Text = "[ CostPerXYZstitches ]";
            // 
            // lblXYZ
            // 
            this.lblXYZ.AutoSize = true;
            this.lblXYZ.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.billingBindingSource, "XYZ", true));
            this.lblXYZ.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXYZ.Location = new System.Drawing.Point(555, 368);
            this.lblXYZ.Name = "lblXYZ";
            this.lblXYZ.Size = new System.Drawing.Size(53, 17);
            this.lblXYZ.TabIndex = 80;
            this.lblXYZ.Text = "[ XYZ ]";
            // 
            // dateDataGridViewTextBoxColumn
            // 
            this.dateDataGridViewTextBoxColumn.DataPropertyName = "Date";
            this.dateDataGridViewTextBoxColumn.HeaderText = "Date";
            this.dateDataGridViewTextBoxColumn.Name = "dateDataGridViewTextBoxColumn";
            this.dateDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // designNameDataGridViewTextBoxColumn
            // 
            this.designNameDataGridViewTextBoxColumn.DataPropertyName = "DesignName";
            this.designNameDataGridViewTextBoxColumn.HeaderText = "DesignName";
            this.designNameDataGridViewTextBoxColumn.Name = "designNameDataGridViewTextBoxColumn";
            this.designNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // fabricNameDataGridViewTextBoxColumn
            // 
            this.fabricNameDataGridViewTextBoxColumn.DataPropertyName = "FabricName";
            this.fabricNameDataGridViewTextBoxColumn.HeaderText = "FabricName";
            this.fabricNameDataGridViewTextBoxColumn.Name = "fabricNameDataGridViewTextBoxColumn";
            this.fabricNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalStitchDataGridViewTextBoxColumn
            // 
            this.totalStitchDataGridViewTextBoxColumn.DataPropertyName = "TotalStitch";
            this.totalStitchDataGridViewTextBoxColumn.HeaderText = "TotalStitch";
            this.totalStitchDataGridViewTextBoxColumn.Name = "totalStitchDataGridViewTextBoxColumn";
            this.totalStitchDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // headOffDataGridViewTextBoxColumn
            // 
            this.headOffDataGridViewTextBoxColumn.DataPropertyName = "HeadOff";
            this.headOffDataGridViewTextBoxColumn.HeaderText = "HeadOff";
            this.headOffDataGridViewTextBoxColumn.Name = "headOffDataGridViewTextBoxColumn";
            this.headOffDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // suitsDataGridViewTextBoxColumn
            // 
            this.suitsDataGridViewTextBoxColumn.DataPropertyName = "Suits";
            this.suitsDataGridViewTextBoxColumn.HeaderText = "Suits";
            this.suitsDataGridViewTextBoxColumn.Name = "suitsDataGridViewTextBoxColumn";
            this.suitsDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalYardDataGridViewTextBoxColumn
            // 
            this.totalYardDataGridViewTextBoxColumn.DataPropertyName = "TotalYard";
            this.totalYardDataGridViewTextBoxColumn.HeaderText = "TotalYard";
            this.totalYardDataGridViewTextBoxColumn.Name = "totalYardDataGridViewTextBoxColumn";
            this.totalYardDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // totalAmountDataGridViewTextBoxColumn
            // 
            this.totalAmountDataGridViewTextBoxColumn.DataPropertyName = "TotalAmount";
            dataGridViewCellStyle1.Format = "N2";
            this.totalAmountDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.totalAmountDataGridViewTextBoxColumn.HeaderText = "TotalAmount";
            this.totalAmountDataGridViewTextBoxColumn.Name = "totalAmountDataGridViewTextBoxColumn";
            this.totalAmountDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // Shift
            // 
            this.Shift.DataPropertyName = "Shift";
            this.Shift.HeaderText = "Shift";
            this.Shift.Name = "Shift";
            this.Shift.ReadOnly = true;
            this.Shift.Visible = false;
            // 
            // frmProduction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(792, 644);
            this.Controls.Add(this.tsStandardBar);
            this.Controls.Add(this.gbSearchResult);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblXYZ);
            this.Controls.Add(this.lblCostPerXYZstitches);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmProduction";
            this.Text = "Production";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmProduction_FormClosing);
            this.Load += new System.EventHandler(this.frmProduction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.productionBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.billingBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dsPartyName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.helperBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.operatorBindingSource)).EndInit();
            this.gbSearchResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grdSearch)).EndInit();
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbSearchResult;
        private System.Windows.Forms.ToolStripButton newToolStripButton;
        private System.Windows.Forms.ToolStripButton openToolStripButton;
        private System.Windows.Forms.ToolStripButton saveToolStripButton;
        private System.Windows.Forms.ToolStripButton printToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripButton cutToolStripButton;
        private System.Windows.Forms.ToolStripButton copyToolStripButton;
        private System.Windows.Forms.ToolStripButton pasteToolStripButton;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton helpToolStripButton;
        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripButton tsbtnAdd;
        private System.Windows.Forms.ToolStripButton tsbtnDelete;
        private System.Windows.Forms.ToolStripButton tsbtnSave;
        private System.Windows.Forms.ToolStripSeparator tssep1;
        private System.Windows.Forms.ToolStripButton tsbtnSearch;
        private System.Windows.Forms.ToolStripLabel tslblFormName;
        private System.Windows.Forms.BindingSource productionBindingSource;
        private System.Windows.Forms.BindingSource helperBindingSource;
        private System.Windows.Forms.DataGridView grdSearch;
        private System.Windows.Forms.BindingSource operatorBindingSource;
        private System.Windows.Forms.ToolStripButton tsbtnClear;
        private dsPartyName dsPartyName;
        private System.Windows.Forms.BindingSource billingBindingSource;
        private dsPartyNameTableAdapters.BillingTableAdapter billingTableAdapter;
        private dsPartyNameTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox zariTextBox;
        private System.Windows.Forms.TextBox totalYardTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox totalStitchTextBox;
        private System.Windows.Forms.TextBox suitsTextBox;
        private System.Windows.Forms.TextBox stitchYardTextBox;
        private System.Windows.Forms.TextBox sequenceTextBox;
        private System.Windows.Forms.TextBox previousStitchTextBox;
        private System.Windows.Forms.TextBox numberOfRoundsTextBox;
        private System.Windows.Forms.TextBox headOffTextBox;
        private System.Windows.Forms.TextBox fabricNameTextBox;
        private System.Windows.Forms.TextBox designStitchTextBox;
        private System.Windows.Forms.TextBox designNameTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.DateTimePicker dateDateTimePicker;
        private System.Windows.Forms.TextBox currentStitchTextBox;
        private System.Windows.Forms.TextBox colorCodeTextBox;
        private System.Windows.Forms.ComboBox cboOperator;
        private System.Windows.Forms.ComboBox cboHelper;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton shiftRadioButton;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.ComboBox partyNameCombobox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCostPerXYZstitches;
        private System.Windows.Forms.Label lblXYZ;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn designNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fabricNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalStitchDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn headOffDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn suitsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalYardDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Shift;
    }
}