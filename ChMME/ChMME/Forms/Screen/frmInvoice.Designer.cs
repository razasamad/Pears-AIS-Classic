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
            System.Windows.Forms.Label invoiceNumberLabel;
            System.Windows.Forms.Label backDeliveredYardsLabel;
            System.Windows.Forms.Label damanDeliveredYardsLabel;
            System.Windows.Forms.Label dopattaDeliveredYardsLabel;
            System.Windows.Forms.Label frontDeliveredYardsLabel;
            System.Windows.Forms.Label galaDeliveredYardsLabel;
            System.Windows.Forms.Label invoiceAmountLabel;
            System.Windows.Forms.Label invoiceDateLabel;
            System.Windows.Forms.Label lblPartyName;
            System.Windows.Forms.Label orderCostLabel;
            System.Windows.Forms.Label prevInvoiceTotalLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInvoice));
            this.invoiceBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlOrderStitch = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.backCPYTextBox = new System.Windows.Forms.TextBox();
            this.lblDeliveryHeading = new System.Windows.Forms.Label();
            this.backTextBox = new System.Windows.Forms.TextBox();
            this.backDeliveredYardsTextBox = new System.Windows.Forms.TextBox();
            this.backDeliveredCostTextBox = new System.Windows.Forms.TextBox();
            this.damanCPYTextBox = new System.Windows.Forms.TextBox();
            this.damanDeliveredCostTextBox = new System.Windows.Forms.TextBox();
            this.damanTextBox = new System.Windows.Forms.TextBox();
            this.damanDeliveredYardsTextBox = new System.Windows.Forms.TextBox();
            this.dopattaCPYTextBox = new System.Windows.Forms.TextBox();
            this.dopattaDeliveredCostTextBox = new System.Windows.Forms.TextBox();
            this.dopattaTextBox = new System.Windows.Forms.TextBox();
            this.dopattaDeliveredYardsTextBox = new System.Windows.Forms.TextBox();
            this.frontCPYTextBox = new System.Windows.Forms.TextBox();
            this.frontDeliveredCostTextBox = new System.Windows.Forms.TextBox();
            this.frontTextBox = new System.Windows.Forms.TextBox();
            this.frontDeliveredYardsTextBox = new System.Windows.Forms.TextBox();
            this.galaCPYTextBox = new System.Windows.Forms.TextBox();
            this.galaDeliveredCostTextBox = new System.Windows.Forms.TextBox();
            this.galaTextBox = new System.Windows.Forms.TextBox();
            this.galaDeliveredYardsTextBox = new System.Windows.Forms.TextBox();
            this.partyNameTextbox = new System.Windows.Forms.TextBox();
            this.prevInvoiceTotalTextbox = new System.Windows.Forms.TextBox();
            this.orderCostTextBox = new System.Windows.Forms.TextBox();
            this.invoiceAmountTextBox = new System.Windows.Forms.TextBox();
            this.invoiceDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnPick = new System.Windows.Forms.Button();
            this.btnGet = new System.Windows.Forms.Button();
            this.pnlInvoiceItem = new System.Windows.Forms.Panel();
            this.invoiceNumberTextBox = new System.Windows.Forms.TextBox();
            this.orderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlTopControls = new System.Windows.Forms.Panel();
            invoiceNumberLabel = new System.Windows.Forms.Label();
            backDeliveredYardsLabel = new System.Windows.Forms.Label();
            damanDeliveredYardsLabel = new System.Windows.Forms.Label();
            dopattaDeliveredYardsLabel = new System.Windows.Forms.Label();
            frontDeliveredYardsLabel = new System.Windows.Forms.Label();
            galaDeliveredYardsLabel = new System.Windows.Forms.Label();
            invoiceAmountLabel = new System.Windows.Forms.Label();
            invoiceDateLabel = new System.Windows.Forms.Label();
            lblPartyName = new System.Windows.Forms.Label();
            orderCostLabel = new System.Windows.Forms.Label();
            prevInvoiceTotalLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).BeginInit();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // invoiceNumberLabel
            // 
            invoiceNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceNumberLabel.ForeColor = System.Drawing.Color.DimGray;
            invoiceNumberLabel.Location = new System.Drawing.Point(92, 17);
            invoiceNumberLabel.Name = "invoiceNumberLabel";
            invoiceNumberLabel.Size = new System.Drawing.Size(130, 22);
            invoiceNumberLabel.TabIndex = 131;
            invoiceNumberLabel.Text = "Invoice Number:";
            invoiceNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // backDeliveredYardsLabel
            // 
            backDeliveredYardsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            backDeliveredYardsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            backDeliveredYardsLabel.Location = new System.Drawing.Point(100, 253);
            backDeliveredYardsLabel.Name = "backDeliveredYardsLabel";
            backDeliveredYardsLabel.Size = new System.Drawing.Size(130, 22);
            backDeliveredYardsLabel.TabIndex = 137;
            backDeliveredYardsLabel.Text = "Back :";
            backDeliveredYardsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // damanDeliveredYardsLabel
            // 
            damanDeliveredYardsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            damanDeliveredYardsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            damanDeliveredYardsLabel.Location = new System.Drawing.Point(100, 329);
            damanDeliveredYardsLabel.Name = "damanDeliveredYardsLabel";
            damanDeliveredYardsLabel.Size = new System.Drawing.Size(130, 22);
            damanDeliveredYardsLabel.TabIndex = 143;
            damanDeliveredYardsLabel.Text = "Daman :";
            damanDeliveredYardsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dopattaDeliveredYardsLabel
            // 
            dopattaDeliveredYardsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            dopattaDeliveredYardsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dopattaDeliveredYardsLabel.Location = new System.Drawing.Point(100, 367);
            dopattaDeliveredYardsLabel.Name = "dopattaDeliveredYardsLabel";
            dopattaDeliveredYardsLabel.Size = new System.Drawing.Size(130, 22);
            dopattaDeliveredYardsLabel.TabIndex = 147;
            dopattaDeliveredYardsLabel.Text = "Dopatta :";
            dopattaDeliveredYardsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // frontDeliveredYardsLabel
            // 
            frontDeliveredYardsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            frontDeliveredYardsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            frontDeliveredYardsLabel.Location = new System.Drawing.Point(100, 215);
            frontDeliveredYardsLabel.Name = "frontDeliveredYardsLabel";
            frontDeliveredYardsLabel.Size = new System.Drawing.Size(130, 22);
            frontDeliveredYardsLabel.TabIndex = 153;
            frontDeliveredYardsLabel.Text = "Front :";
            frontDeliveredYardsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // galaDeliveredYardsLabel
            // 
            galaDeliveredYardsLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            galaDeliveredYardsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            galaDeliveredYardsLabel.Location = new System.Drawing.Point(100, 291);
            galaDeliveredYardsLabel.Name = "galaDeliveredYardsLabel";
            galaDeliveredYardsLabel.Size = new System.Drawing.Size(130, 22);
            galaDeliveredYardsLabel.TabIndex = 157;
            galaDeliveredYardsLabel.Text = "Gala :";
            galaDeliveredYardsLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceAmountLabel
            // 
            invoiceAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceAmountLabel.Location = new System.Drawing.Point(598, 405);
            invoiceAmountLabel.Name = "invoiceAmountLabel";
            invoiceAmountLabel.Size = new System.Drawing.Size(130, 22);
            invoiceAmountLabel.TabIndex = 159;
            invoiceAmountLabel.Text = "Invoice Amount :";
            invoiceAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceDateLabel
            // 
            invoiceDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            invoiceDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            invoiceDateLabel.Location = new System.Drawing.Point(92, 55);
            invoiceDateLabel.Name = "invoiceDateLabel";
            invoiceDateLabel.Size = new System.Drawing.Size(130, 22);
            invoiceDateLabel.TabIndex = 161;
            invoiceDateLabel.Text = "Invoice Date:";
            invoiceDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblPartyName
            // 
            lblPartyName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            lblPartyName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblPartyName.Location = new System.Drawing.Point(92, 93);
            lblPartyName.Name = "lblPartyName";
            lblPartyName.Size = new System.Drawing.Size(130, 22);
            lblPartyName.TabIndex = 159;
            lblPartyName.Text = "Party Name :";
            lblPartyName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // orderCostLabel
            // 
            orderCostLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            orderCostLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            orderCostLabel.ForeColor = System.Drawing.Color.DimGray;
            orderCostLabel.Location = new System.Drawing.Point(598, 436);
            orderCostLabel.Name = "orderCostLabel";
            orderCostLabel.Size = new System.Drawing.Size(130, 22);
            orderCostLabel.TabIndex = 159;
            orderCostLabel.Text = "Order Cost :";
            orderCostLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // prevInvoiceTotalLabel
            // 
            prevInvoiceTotalLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            prevInvoiceTotalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            prevInvoiceTotalLabel.ForeColor = System.Drawing.Color.DimGray;
            prevInvoiceTotalLabel.Location = new System.Drawing.Point(571, 467);
            prevInvoiceTotalLabel.Name = "prevInvoiceTotalLabel";
            prevInvoiceTotalLabel.Size = new System.Drawing.Size(157, 22);
            prevInvoiceTotalLabel.TabIndex = 159;
            prevInvoiceTotalLabel.Text = "Prev. InvoiceTotal :";
            prevInvoiceTotalLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // invoiceBindingSource
            // 
            this.invoiceBindingSource.DataSource = typeof(ChMME.BO.Invoice);
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.pnlOrderStitch);
            this.pnlBody.Controls.Add(this.label1);
            this.pnlBody.Controls.Add(this.label3);
            this.pnlBody.Controls.Add(this.label2);
            this.pnlBody.Controls.Add(this.backCPYTextBox);
            this.pnlBody.Controls.Add(this.lblDeliveryHeading);
            this.pnlBody.Controls.Add(this.backTextBox);
            this.pnlBody.Controls.Add(backDeliveredYardsLabel);
            this.pnlBody.Controls.Add(this.backDeliveredYardsTextBox);
            this.pnlBody.Controls.Add(this.backDeliveredCostTextBox);
            this.pnlBody.Controls.Add(this.damanCPYTextBox);
            this.pnlBody.Controls.Add(this.damanDeliveredCostTextBox);
            this.pnlBody.Controls.Add(this.damanTextBox);
            this.pnlBody.Controls.Add(damanDeliveredYardsLabel);
            this.pnlBody.Controls.Add(this.damanDeliveredYardsTextBox);
            this.pnlBody.Controls.Add(this.dopattaCPYTextBox);
            this.pnlBody.Controls.Add(this.dopattaDeliveredCostTextBox);
            this.pnlBody.Controls.Add(this.dopattaTextBox);
            this.pnlBody.Controls.Add(dopattaDeliveredYardsLabel);
            this.pnlBody.Controls.Add(this.dopattaDeliveredYardsTextBox);
            this.pnlBody.Controls.Add(this.frontCPYTextBox);
            this.pnlBody.Controls.Add(this.frontDeliveredCostTextBox);
            this.pnlBody.Controls.Add(this.frontTextBox);
            this.pnlBody.Controls.Add(frontDeliveredYardsLabel);
            this.pnlBody.Controls.Add(this.frontDeliveredYardsTextBox);
            this.pnlBody.Controls.Add(this.galaCPYTextBox);
            this.pnlBody.Controls.Add(this.galaDeliveredCostTextBox);
            this.pnlBody.Controls.Add(this.galaTextBox);
            this.pnlBody.Controls.Add(galaDeliveredYardsLabel);
            this.pnlBody.Controls.Add(this.galaDeliveredYardsTextBox);
            this.pnlBody.Controls.Add(lblPartyName);
            this.pnlBody.Controls.Add(orderCostLabel);
            this.pnlBody.Controls.Add(prevInvoiceTotalLabel);
            this.pnlBody.Controls.Add(invoiceAmountLabel);
            this.pnlBody.Controls.Add(this.partyNameTextbox);
            this.pnlBody.Controls.Add(this.prevInvoiceTotalTextbox);
            this.pnlBody.Controls.Add(this.orderCostTextBox);
            this.pnlBody.Controls.Add(this.invoiceAmountTextBox);
            this.pnlBody.Controls.Add(invoiceDateLabel);
            this.pnlBody.Controls.Add(this.invoiceDateDateTimePicker);
            this.pnlBody.Controls.Add(this.btnCalculate);
            this.pnlBody.Controls.Add(this.btnPick);
            this.pnlBody.Controls.Add(this.btnGet);
            this.pnlBody.Controls.Add(this.pnlInvoiceItem);
            this.pnlBody.Controls.Add(invoiceNumberLabel);
            this.pnlBody.Controls.Add(this.invoiceNumberTextBox);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlBody.ForeColor = System.Drawing.Color.Black;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 502);
            this.pnlBody.TabIndex = 0;
            // 
            // pnlOrderStitch
            // 
            this.pnlOrderStitch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlOrderStitch.Location = new System.Drawing.Point(685, 17);
            this.pnlOrderStitch.Name = "pnlOrderStitch";
            this.pnlOrderStitch.Size = new System.Drawing.Size(280, 130);
            this.pnlOrderStitch.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(742, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 16);
            this.label1.TabIndex = 163;
            this.label1.Text = "Delivery Amount";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(588, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 16);
            this.label3.TabIndex = 163;
            this.label3.Text = "Cost Per Yard";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(253, 183);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 163;
            this.label2.Text = "Stitches";
            // 
            // backCPYTextBox
            // 
            this.backCPYTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.backCPYTextBox.BackColor = System.Drawing.Color.White;
            this.backCPYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.backCPYTextBox.Enabled = false;
            this.backCPYTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backCPYTextBox.ForeColor = System.Drawing.Color.Black;
            this.backCPYTextBox.Location = new System.Drawing.Point(588, 253);
            this.backCPYTextBox.Name = "backCPYTextBox";
            this.backCPYTextBox.ReadOnly = true;
            this.backCPYTextBox.Size = new System.Drawing.Size(130, 15);
            this.backCPYTextBox.TabIndex = 138;
            // 
            // lblDeliveryHeading
            // 
            this.lblDeliveryHeading.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblDeliveryHeading.AutoSize = true;
            this.lblDeliveryHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryHeading.Location = new System.Drawing.Point(420, 183);
            this.lblDeliveryHeading.Name = "lblDeliveryHeading";
            this.lblDeliveryHeading.Size = new System.Drawing.Size(121, 16);
            this.lblDeliveryHeading.TabIndex = 163;
            this.lblDeliveryHeading.Text = "Delivered Yards";
            // 
            // backTextBox
            // 
            this.backTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.backTextBox.BackColor = System.Drawing.Color.White;
            this.backTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.backTextBox.Enabled = false;
            this.backTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backTextBox.ForeColor = System.Drawing.Color.Black;
            this.backTextBox.Location = new System.Drawing.Point(253, 253);
            this.backTextBox.Name = "backTextBox";
            this.backTextBox.ReadOnly = true;
            this.backTextBox.Size = new System.Drawing.Size(130, 15);
            this.backTextBox.TabIndex = 138;
            // 
            // backDeliveredYardsTextBox
            // 
            this.backDeliveredYardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "BackDeliveredYards", true));
            this.backDeliveredYardsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backDeliveredYardsTextBox.Location = new System.Drawing.Point(420, 253);
            this.backDeliveredYardsTextBox.Name = "backDeliveredYardsTextBox";
            this.backDeliveredYardsTextBox.Size = new System.Drawing.Size(130, 22);
            this.backDeliveredYardsTextBox.TabIndex = 7;
            // 
            // backDeliveredCostTextBox
            // 
            this.backDeliveredCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.backDeliveredCostTextBox.BackColor = System.Drawing.Color.White;
            this.backDeliveredCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.backDeliveredCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "BackDeliveredCost", true));
            this.backDeliveredCostTextBox.Enabled = false;
            this.backDeliveredCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backDeliveredCostTextBox.ForeColor = System.Drawing.Color.Black;
            this.backDeliveredCostTextBox.Location = new System.Drawing.Point(742, 253);
            this.backDeliveredCostTextBox.Name = "backDeliveredCostTextBox";
            this.backDeliveredCostTextBox.ReadOnly = true;
            this.backDeliveredCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.backDeliveredCostTextBox.TabIndex = 140;
            // 
            // damanCPYTextBox
            // 
            this.damanCPYTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.damanCPYTextBox.BackColor = System.Drawing.Color.White;
            this.damanCPYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.damanCPYTextBox.Enabled = false;
            this.damanCPYTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.damanCPYTextBox.ForeColor = System.Drawing.Color.Black;
            this.damanCPYTextBox.Location = new System.Drawing.Point(588, 329);
            this.damanCPYTextBox.Name = "damanCPYTextBox";
            this.damanCPYTextBox.ReadOnly = true;
            this.damanCPYTextBox.Size = new System.Drawing.Size(130, 15);
            this.damanCPYTextBox.TabIndex = 144;
            // 
            // damanDeliveredCostTextBox
            // 
            this.damanDeliveredCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.damanDeliveredCostTextBox.BackColor = System.Drawing.Color.White;
            this.damanDeliveredCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.damanDeliveredCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DamanDeliveredCost", true));
            this.damanDeliveredCostTextBox.Enabled = false;
            this.damanDeliveredCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.damanDeliveredCostTextBox.ForeColor = System.Drawing.Color.Black;
            this.damanDeliveredCostTextBox.Location = new System.Drawing.Point(742, 329);
            this.damanDeliveredCostTextBox.Name = "damanDeliveredCostTextBox";
            this.damanDeliveredCostTextBox.ReadOnly = true;
            this.damanDeliveredCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.damanDeliveredCostTextBox.TabIndex = 142;
            // 
            // damanTextBox
            // 
            this.damanTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.damanTextBox.BackColor = System.Drawing.Color.White;
            this.damanTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.damanTextBox.Enabled = false;
            this.damanTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.damanTextBox.ForeColor = System.Drawing.Color.Black;
            this.damanTextBox.Location = new System.Drawing.Point(253, 329);
            this.damanTextBox.Name = "damanTextBox";
            this.damanTextBox.ReadOnly = true;
            this.damanTextBox.Size = new System.Drawing.Size(130, 15);
            this.damanTextBox.TabIndex = 144;
            // 
            // damanDeliveredYardsTextBox
            // 
            this.damanDeliveredYardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DamanDeliveredYards", true));
            this.damanDeliveredYardsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.damanDeliveredYardsTextBox.Location = new System.Drawing.Point(420, 329);
            this.damanDeliveredYardsTextBox.Name = "damanDeliveredYardsTextBox";
            this.damanDeliveredYardsTextBox.Size = new System.Drawing.Size(130, 22);
            this.damanDeliveredYardsTextBox.TabIndex = 9;
            // 
            // dopattaCPYTextBox
            // 
            this.dopattaCPYTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dopattaCPYTextBox.BackColor = System.Drawing.Color.White;
            this.dopattaCPYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dopattaCPYTextBox.Enabled = false;
            this.dopattaCPYTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dopattaCPYTextBox.ForeColor = System.Drawing.Color.Black;
            this.dopattaCPYTextBox.Location = new System.Drawing.Point(588, 367);
            this.dopattaCPYTextBox.Name = "dopattaCPYTextBox";
            this.dopattaCPYTextBox.ReadOnly = true;
            this.dopattaCPYTextBox.Size = new System.Drawing.Size(130, 15);
            this.dopattaCPYTextBox.TabIndex = 148;
            // 
            // dopattaDeliveredCostTextBox
            // 
            this.dopattaDeliveredCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dopattaDeliveredCostTextBox.BackColor = System.Drawing.Color.White;
            this.dopattaDeliveredCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dopattaDeliveredCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DopattaDeliveredCost", true));
            this.dopattaDeliveredCostTextBox.Enabled = false;
            this.dopattaDeliveredCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dopattaDeliveredCostTextBox.ForeColor = System.Drawing.Color.Black;
            this.dopattaDeliveredCostTextBox.Location = new System.Drawing.Point(742, 367);
            this.dopattaDeliveredCostTextBox.Name = "dopattaDeliveredCostTextBox";
            this.dopattaDeliveredCostTextBox.ReadOnly = true;
            this.dopattaDeliveredCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.dopattaDeliveredCostTextBox.TabIndex = 146;
            // 
            // dopattaTextBox
            // 
            this.dopattaTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dopattaTextBox.BackColor = System.Drawing.Color.White;
            this.dopattaTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dopattaTextBox.Enabled = false;
            this.dopattaTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dopattaTextBox.ForeColor = System.Drawing.Color.Black;
            this.dopattaTextBox.Location = new System.Drawing.Point(253, 367);
            this.dopattaTextBox.Name = "dopattaTextBox";
            this.dopattaTextBox.ReadOnly = true;
            this.dopattaTextBox.Size = new System.Drawing.Size(130, 15);
            this.dopattaTextBox.TabIndex = 148;
            // 
            // dopattaDeliveredYardsTextBox
            // 
            this.dopattaDeliveredYardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "DopattaDeliveredYards", true));
            this.dopattaDeliveredYardsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dopattaDeliveredYardsTextBox.Location = new System.Drawing.Point(420, 367);
            this.dopattaDeliveredYardsTextBox.Name = "dopattaDeliveredYardsTextBox";
            this.dopattaDeliveredYardsTextBox.Size = new System.Drawing.Size(130, 22);
            this.dopattaDeliveredYardsTextBox.TabIndex = 10;
            // 
            // frontCPYTextBox
            // 
            this.frontCPYTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.frontCPYTextBox.BackColor = System.Drawing.Color.White;
            this.frontCPYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.frontCPYTextBox.Enabled = false;
            this.frontCPYTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frontCPYTextBox.ForeColor = System.Drawing.Color.Black;
            this.frontCPYTextBox.Location = new System.Drawing.Point(588, 215);
            this.frontCPYTextBox.Name = "frontCPYTextBox";
            this.frontCPYTextBox.ReadOnly = true;
            this.frontCPYTextBox.Size = new System.Drawing.Size(130, 15);
            this.frontCPYTextBox.TabIndex = 154;
            // 
            // frontDeliveredCostTextBox
            // 
            this.frontDeliveredCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.frontDeliveredCostTextBox.BackColor = System.Drawing.Color.White;
            this.frontDeliveredCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.frontDeliveredCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "FrontDeliveredCost", true));
            this.frontDeliveredCostTextBox.Enabled = false;
            this.frontDeliveredCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frontDeliveredCostTextBox.ForeColor = System.Drawing.Color.Black;
            this.frontDeliveredCostTextBox.Location = new System.Drawing.Point(742, 215);
            this.frontDeliveredCostTextBox.Name = "frontDeliveredCostTextBox";
            this.frontDeliveredCostTextBox.ReadOnly = true;
            this.frontDeliveredCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.frontDeliveredCostTextBox.TabIndex = 152;
            // 
            // frontTextBox
            // 
            this.frontTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.frontTextBox.BackColor = System.Drawing.Color.White;
            this.frontTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.frontTextBox.Enabled = false;
            this.frontTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frontTextBox.ForeColor = System.Drawing.Color.Black;
            this.frontTextBox.Location = new System.Drawing.Point(253, 215);
            this.frontTextBox.Name = "frontTextBox";
            this.frontTextBox.ReadOnly = true;
            this.frontTextBox.Size = new System.Drawing.Size(130, 15);
            this.frontTextBox.TabIndex = 154;
            // 
            // frontDeliveredYardsTextBox
            // 
            this.frontDeliveredYardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "FrontDeliveredYards", true));
            this.frontDeliveredYardsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frontDeliveredYardsTextBox.Location = new System.Drawing.Point(420, 215);
            this.frontDeliveredYardsTextBox.Name = "frontDeliveredYardsTextBox";
            this.frontDeliveredYardsTextBox.Size = new System.Drawing.Size(130, 22);
            this.frontDeliveredYardsTextBox.TabIndex = 6;
            // 
            // galaCPYTextBox
            // 
            this.galaCPYTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.galaCPYTextBox.BackColor = System.Drawing.Color.White;
            this.galaCPYTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.galaCPYTextBox.Enabled = false;
            this.galaCPYTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.galaCPYTextBox.ForeColor = System.Drawing.Color.Black;
            this.galaCPYTextBox.Location = new System.Drawing.Point(588, 291);
            this.galaCPYTextBox.Name = "galaCPYTextBox";
            this.galaCPYTextBox.ReadOnly = true;
            this.galaCPYTextBox.Size = new System.Drawing.Size(130, 15);
            this.galaCPYTextBox.TabIndex = 158;
            // 
            // galaDeliveredCostTextBox
            // 
            this.galaDeliveredCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.galaDeliveredCostTextBox.BackColor = System.Drawing.Color.White;
            this.galaDeliveredCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.galaDeliveredCostTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "GalaDeliveredCost", true));
            this.galaDeliveredCostTextBox.Enabled = false;
            this.galaDeliveredCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.galaDeliveredCostTextBox.ForeColor = System.Drawing.Color.Black;
            this.galaDeliveredCostTextBox.Location = new System.Drawing.Point(742, 291);
            this.galaDeliveredCostTextBox.Name = "galaDeliveredCostTextBox";
            this.galaDeliveredCostTextBox.ReadOnly = true;
            this.galaDeliveredCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.galaDeliveredCostTextBox.TabIndex = 156;
            // 
            // galaTextBox
            // 
            this.galaTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.galaTextBox.BackColor = System.Drawing.Color.White;
            this.galaTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.galaTextBox.Enabled = false;
            this.galaTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.galaTextBox.ForeColor = System.Drawing.Color.Black;
            this.galaTextBox.Location = new System.Drawing.Point(253, 291);
            this.galaTextBox.Name = "galaTextBox";
            this.galaTextBox.ReadOnly = true;
            this.galaTextBox.Size = new System.Drawing.Size(130, 15);
            this.galaTextBox.TabIndex = 158;
            // 
            // galaDeliveredYardsTextBox
            // 
            this.galaDeliveredYardsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "GalaDeliveredYards", true));
            this.galaDeliveredYardsTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.galaDeliveredYardsTextBox.Location = new System.Drawing.Point(420, 291);
            this.galaDeliveredYardsTextBox.Name = "galaDeliveredYardsTextBox";
            this.galaDeliveredYardsTextBox.Size = new System.Drawing.Size(130, 22);
            this.galaDeliveredYardsTextBox.TabIndex = 8;
            // 
            // partyNameTextbox
            // 
            this.partyNameTextbox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.partyNameTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.partyNameTextbox.Location = new System.Drawing.Point(230, 93);
            this.partyNameTextbox.Name = "partyNameTextbox";
            this.partyNameTextbox.Size = new System.Drawing.Size(153, 22);
            this.partyNameTextbox.TabIndex = 2;
            // 
            // prevInvoiceTotalTextbox
            // 
            this.prevInvoiceTotalTextbox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.prevInvoiceTotalTextbox.BackColor = System.Drawing.Color.White;
            this.prevInvoiceTotalTextbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.prevInvoiceTotalTextbox.Enabled = false;
            this.prevInvoiceTotalTextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.prevInvoiceTotalTextbox.ForeColor = System.Drawing.Color.DimGray;
            this.prevInvoiceTotalTextbox.Location = new System.Drawing.Point(742, 467);
            this.prevInvoiceTotalTextbox.Name = "prevInvoiceTotalTextbox";
            this.prevInvoiceTotalTextbox.ReadOnly = true;
            this.prevInvoiceTotalTextbox.Size = new System.Drawing.Size(130, 15);
            this.prevInvoiceTotalTextbox.TabIndex = 160;
            // 
            // orderCostTextBox
            // 
            this.orderCostTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.orderCostTextBox.BackColor = System.Drawing.Color.White;
            this.orderCostTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.orderCostTextBox.Enabled = false;
            this.orderCostTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderCostTextBox.ForeColor = System.Drawing.Color.DimGray;
            this.orderCostTextBox.Location = new System.Drawing.Point(742, 436);
            this.orderCostTextBox.Name = "orderCostTextBox";
            this.orderCostTextBox.ReadOnly = true;
            this.orderCostTextBox.Size = new System.Drawing.Size(130, 15);
            this.orderCostTextBox.TabIndex = 160;
            // 
            // invoiceAmountTextBox
            // 
            this.invoiceAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceAmountTextBox.BackColor = System.Drawing.Color.White;
            this.invoiceAmountTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.invoiceAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceAmount", true));
            this.invoiceAmountTextBox.Enabled = false;
            this.invoiceAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceAmountTextBox.ForeColor = System.Drawing.Color.Black;
            this.invoiceAmountTextBox.Location = new System.Drawing.Point(742, 405);
            this.invoiceAmountTextBox.Name = "invoiceAmountTextBox";
            this.invoiceAmountTextBox.ReadOnly = true;
            this.invoiceAmountTextBox.Size = new System.Drawing.Size(130, 15);
            this.invoiceAmountTextBox.TabIndex = 160;
            // 
            // invoiceDateDateTimePicker
            // 
            this.invoiceDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.invoiceDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.invoiceBindingSource, "InvoiceDate", true));
            this.invoiceDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.invoiceDateDateTimePicker.Location = new System.Drawing.Point(230, 55);
            this.invoiceDateDateTimePicker.Name = "invoiceDateDateTimePicker";
            this.invoiceDateDateTimePicker.Size = new System.Drawing.Size(153, 22);
            this.invoiceDateDateTimePicker.TabIndex = 1;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.Location = new System.Drawing.Point(464, 402);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(86, 23);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnPick
            // 
            this.btnPick.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPick.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPick.Location = new System.Drawing.Point(307, 124);
            this.btnPick.Name = "btnPick";
            this.btnPick.Size = new System.Drawing.Size(76, 23);
            this.btnPick.TabIndex = 3;
            this.btnPick.Text = "Get Stitch";
            this.btnPick.UseVisualStyleBackColor = true;
            this.btnPick.Click += new System.EventHandler(this.btnPick_Click);
            // 
            // btnGet
            // 
            this.btnGet.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGet.Location = new System.Drawing.Point(230, 124);
            this.btnGet.Name = "btnGet";
            this.btnGet.Size = new System.Drawing.Size(71, 23);
            this.btnGet.TabIndex = 3;
            this.btnGet.Text = "Get Party";
            this.btnGet.UseVisualStyleBackColor = true;
            this.btnGet.Click += new System.EventHandler(this.btnGet_Click);
            // 
            // pnlInvoiceItem
            // 
            this.pnlInvoiceItem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlInvoiceItem.Location = new System.Drawing.Point(399, 17);
            this.pnlInvoiceItem.Name = "pnlInvoiceItem";
            this.pnlInvoiceItem.Size = new System.Drawing.Size(280, 130);
            this.pnlInvoiceItem.TabIndex = 4;
            // 
            // invoiceNumberTextBox
            // 
            this.invoiceNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.invoiceNumberTextBox.BackColor = System.Drawing.Color.White;
            this.invoiceNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invoiceBindingSource, "InvoiceNumber", true));
            this.invoiceNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceNumberTextBox.Location = new System.Drawing.Point(230, 17);
            this.invoiceNumberTextBox.Name = "invoiceNumberTextBox";
            this.invoiceNumberTextBox.Size = new System.Drawing.Size(153, 22);
            this.invoiceNumberTextBox.TabIndex = 0;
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
            // frmInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInvoice";
            this.Text = "Generate Invoice";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.frmInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.invoiceBindingSource)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TextBox invoiceNumberTextBox;
        private System.Windows.Forms.BindingSource invoiceBindingSource;
        private System.Windows.Forms.BindingSource orderBindingSource;
        private System.Windows.Forms.Panel pnlInvoiceItem;
        private System.Windows.Forms.Button btnGet;
        private System.Windows.Forms.TextBox backDeliveredYardsTextBox;
        private System.Windows.Forms.TextBox backDeliveredCostTextBox;
        private System.Windows.Forms.TextBox damanDeliveredCostTextBox;
        private System.Windows.Forms.TextBox damanDeliveredYardsTextBox;
        private System.Windows.Forms.TextBox dopattaDeliveredCostTextBox;
        private System.Windows.Forms.TextBox dopattaDeliveredYardsTextBox;
        private System.Windows.Forms.TextBox frontDeliveredCostTextBox;
        private System.Windows.Forms.TextBox frontDeliveredYardsTextBox;
        private System.Windows.Forms.TextBox galaDeliveredCostTextBox;
        private System.Windows.Forms.TextBox galaDeliveredYardsTextBox;
        private System.Windows.Forms.TextBox invoiceAmountTextBox;
        private System.Windows.Forms.DateTimePicker invoiceDateDateTimePicker;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDeliveryHeading;
        private System.Windows.Forms.TextBox partyNameTextbox;
        private System.Windows.Forms.Panel pnlOrderStitch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox backTextBox;
        private System.Windows.Forms.TextBox damanTextBox;
        private System.Windows.Forms.TextBox dopattaTextBox;
        private System.Windows.Forms.TextBox frontTextBox;
        private System.Windows.Forms.TextBox galaTextBox;
        private System.Windows.Forms.Button btnPick;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox backCPYTextBox;
        private System.Windows.Forms.TextBox damanCPYTextBox;
        private System.Windows.Forms.TextBox dopattaCPYTextBox;
        private System.Windows.Forms.TextBox frontCPYTextBox;
        private System.Windows.Forms.TextBox galaCPYTextBox;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox orderCostTextBox;
        private System.Windows.Forms.TextBox prevInvoiceTotalTextbox;
        private System.Windows.Forms.Panel pnlTopControls;
    }
}