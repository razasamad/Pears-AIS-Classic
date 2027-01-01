namespace ChMME
{
    partial class frmExpensePmt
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
            System.Windows.Forms.Label expensePaidAmountLabel;
            System.Windows.Forms.Label expensePaymentNameLabel;
            System.Windows.Forms.Label expensePaymentDateLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmExpensePmt));
            this.pnlBody = new System.Windows.Forms.Panel();
            this.expensePaymentNameTextBox = new System.Windows.Forms.TextBox();
            this.expensePaymentDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.expensePaidAmountTextBox = new System.Windows.Forms.TextBox();
            this.pnlTopControls = new System.Windows.Forms.Panel();
            expensePaidAmountLabel = new System.Windows.Forms.Label();
            expensePaymentNameLabel = new System.Windows.Forms.Label();
            expensePaymentDateLabel = new System.Windows.Forms.Label();
            this.pnlBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // expensePaidAmountLabel
            // 
            expensePaidAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaidAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaidAmountLabel.Location = new System.Drawing.Point(327, 88);
            expensePaidAmountLabel.Name = "expensePaidAmountLabel";
            expensePaidAmountLabel.Size = new System.Drawing.Size(160, 22);
            expensePaidAmountLabel.TabIndex = 7;
            expensePaidAmountLabel.Text = "Expense Paid Amount:";
            expensePaidAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // expensePaymentNameLabel
            // 
            expensePaymentNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaymentNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaymentNameLabel.Location = new System.Drawing.Point(316, 52);
            expensePaymentNameLabel.Name = "expensePaymentNameLabel";
            expensePaymentNameLabel.Size = new System.Drawing.Size(171, 22);
            expensePaymentNameLabel.TabIndex = 11;
            expensePaymentNameLabel.Text = "Expense Payment Name:";
            expensePaymentNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // expensePaymentDateLabel
            // 
            expensePaymentDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            expensePaymentDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            expensePaymentDateLabel.Location = new System.Drawing.Point(313, 16);
            expensePaymentDateLabel.Name = "expensePaymentDateLabel";
            expensePaymentDateLabel.Size = new System.Drawing.Size(174, 22);
            expensePaymentDateLabel.TabIndex = 9;
            expensePaymentDateLabel.Text = "Expense Payment Date:";
            expensePaymentDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlBody.Controls.Add(this.expensePaymentNameTextBox);
            this.pnlBody.Controls.Add(this.expensePaymentDateDateTimePicker);
            this.pnlBody.Controls.Add(this.expensePaidAmountTextBox);
            this.pnlBody.Controls.Add(expensePaymentNameLabel);
            this.pnlBody.Controls.Add(expensePaymentDateLabel);
            this.pnlBody.Controls.Add(expensePaidAmountLabel);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 126);
            this.pnlBody.TabIndex = 44;
            // 
            // expensePaymentNameTextBox
            // 
            this.expensePaymentNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaymentNameTextBox.Location = new System.Drawing.Point(495, 52);
            this.expensePaymentNameTextBox.Name = "expensePaymentNameTextBox";
            this.expensePaymentNameTextBox.Size = new System.Drawing.Size(200, 22);
            this.expensePaymentNameTextBox.TabIndex = 12;
            // 
            // expensePaymentDateDateTimePicker
            // 
            this.expensePaymentDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.expensePaymentDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaymentDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.expensePaymentDateDateTimePicker.Location = new System.Drawing.Point(495, 16);
            this.expensePaymentDateDateTimePicker.Name = "expensePaymentDateDateTimePicker";
            this.expensePaymentDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.expensePaymentDateDateTimePicker.TabIndex = 10;
            // 
            // expensePaidAmountTextBox
            // 
            this.expensePaidAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.expensePaidAmountTextBox.Location = new System.Drawing.Point(495, 88);
            this.expensePaidAmountTextBox.Name = "expensePaidAmountTextBox";
            this.expensePaidAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.expensePaidAmountTextBox.TabIndex = 8;
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 49;
            // 
            // frmExpensePmt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmExpensePmt";
            this.Text = "Expense Payment";
            this.Load += new System.EventHandler(this.frmExpense_Load);
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TextBox expensePaidAmountTextBox;
        private System.Windows.Forms.TextBox expensePaymentNameTextBox;
        private System.Windows.Forms.DateTimePicker expensePaymentDateDateTimePicker;
        private System.Windows.Forms.Panel pnlTopControls;
    }
}