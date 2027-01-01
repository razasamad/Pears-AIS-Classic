namespace ChMME
{
    partial class frmSalaryPmt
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
            System.Windows.Forms.Label policyNumberLabel;
            System.Windows.Forms.Label employeeNameLabel;
            System.Windows.Forms.Label employeeDesignationLabel;
            System.Windows.Forms.Label salaryPaymentDateLabel;
            System.Windows.Forms.Label salaryOfMonthLabel;
            System.Windows.Forms.Label paidSalaryAmountLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalaryPmt));
            this.salaryPaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlBody = new System.Windows.Forms.Panel();
            this.policyNumberComboBox = new System.Windows.Forms.ComboBox();
            this.salaryPolicyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.employeeNameComboBox = new System.Windows.Forms.ComboBox();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.paidSalaryAmountTextBox = new System.Windows.Forms.TextBox();
            this.employeeDesignationTextBox = new System.Windows.Forms.TextBox();
            this.salaryOfMonthDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.salaryPaymentDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.pnlTopControls = new System.Windows.Forms.Panel();
            policyNumberLabel = new System.Windows.Forms.Label();
            employeeNameLabel = new System.Windows.Forms.Label();
            employeeDesignationLabel = new System.Windows.Forms.Label();
            salaryPaymentDateLabel = new System.Windows.Forms.Label();
            salaryOfMonthLabel = new System.Windows.Forms.Label();
            paidSalaryAmountLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPaymentBindingSource)).BeginInit();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // policyNumberLabel
            // 
            policyNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            policyNumberLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            policyNumberLabel.Location = new System.Drawing.Point(354, 16);
            policyNumberLabel.Name = "policyNumberLabel";
            policyNumberLabel.Size = new System.Drawing.Size(130, 22);
            policyNumberLabel.TabIndex = 26;
            policyNumberLabel.Text = "Policy Number:";
            policyNumberLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeNameLabel
            // 
            employeeNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeNameLabel.ForeColor = System.Drawing.Color.DimGray;
            employeeNameLabel.Location = new System.Drawing.Point(354, 91);
            employeeNameLabel.Name = "employeeNameLabel";
            employeeNameLabel.Size = new System.Drawing.Size(130, 22);
            employeeNameLabel.TabIndex = 19;
            employeeNameLabel.Text = "Employee Name:";
            employeeNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeDesignationLabel
            // 
            employeeDesignationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeDesignationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeDesignationLabel.Location = new System.Drawing.Point(321, 131);
            employeeDesignationLabel.Name = "employeeDesignationLabel";
            employeeDesignationLabel.Size = new System.Drawing.Size(163, 22);
            employeeDesignationLabel.TabIndex = 20;
            employeeDesignationLabel.Text = "Employee Designation:";
            employeeDesignationLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryPaymentDateLabel
            // 
            salaryPaymentDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            salaryPaymentDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            salaryPaymentDateLabel.ForeColor = System.Drawing.Color.DimGray;
            salaryPaymentDateLabel.Location = new System.Drawing.Point(318, 53);
            salaryPaymentDateLabel.Name = "salaryPaymentDateLabel";
            salaryPaymentDateLabel.Size = new System.Drawing.Size(166, 22);
            salaryPaymentDateLabel.TabIndex = 24;
            salaryPaymentDateLabel.Text = "Salary Payment Date:";
            salaryPaymentDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryOfMonthLabel
            // 
            salaryOfMonthLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            salaryOfMonthLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            salaryOfMonthLabel.Location = new System.Drawing.Point(354, 207);
            salaryOfMonthLabel.Name = "salaryOfMonthLabel";
            salaryOfMonthLabel.Size = new System.Drawing.Size(130, 22);
            salaryOfMonthLabel.TabIndex = 22;
            salaryOfMonthLabel.Text = "Salary Of Month:";
            salaryOfMonthLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // paidSalaryAmountLabel
            // 
            paidSalaryAmountLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            paidSalaryAmountLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            paidSalaryAmountLabel.Location = new System.Drawing.Point(354, 169);
            paidSalaryAmountLabel.Name = "paidSalaryAmountLabel";
            paidSalaryAmountLabel.Size = new System.Drawing.Size(130, 22);
            paidSalaryAmountLabel.TabIndex = 20;
            paidSalaryAmountLabel.Text = "Paid Salary Amount:";
            paidSalaryAmountLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // salaryPaymentBindingSource
            // 
            this.salaryPaymentBindingSource.DataSource = typeof(ChMME.BO.SalaryPayment);
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlBody.Controls.Add(policyNumberLabel);
            this.pnlBody.Controls.Add(this.policyNumberComboBox);
            this.pnlBody.Controls.Add(this.employeeNameComboBox);
            this.pnlBody.Controls.Add(employeeNameLabel);
            this.pnlBody.Controls.Add(paidSalaryAmountLabel);
            this.pnlBody.Controls.Add(employeeDesignationLabel);
            this.pnlBody.Controls.Add(this.paidSalaryAmountTextBox);
            this.pnlBody.Controls.Add(salaryOfMonthLabel);
            this.pnlBody.Controls.Add(this.employeeDesignationTextBox);
            this.pnlBody.Controls.Add(this.salaryOfMonthDateTimePicker);
            this.pnlBody.Controls.Add(salaryPaymentDateLabel);
            this.pnlBody.Controls.Add(this.salaryPaymentDateDateTimePicker);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 239);
            this.pnlBody.TabIndex = 0;
            // 
            // policyNumberComboBox
            // 
            this.policyNumberComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.policyNumberComboBox.DataSource = this.salaryPolicyBindingSource;
            this.policyNumberComboBox.DisplayMember = "PolicyNumber";
            this.policyNumberComboBox.Enabled = false;
            this.policyNumberComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.policyNumberComboBox.FormattingEnabled = true;
            this.policyNumberComboBox.Location = new System.Drawing.Point(490, 13);
            this.policyNumberComboBox.Name = "policyNumberComboBox";
            this.policyNumberComboBox.Size = new System.Drawing.Size(200, 24);
            this.policyNumberComboBox.TabIndex = 0;
            this.policyNumberComboBox.ValueMember = "PkSalaryPolicy";
            // 
            // salaryPolicyBindingSource
            // 
            this.salaryPolicyBindingSource.DataSource = typeof(ChMME.BO.SalaryPolicy);
            // 
            // employeeNameComboBox
            // 
            this.employeeNameComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeNameComboBox.BackColor = System.Drawing.Color.White;
            this.employeeNameComboBox.DataSource = this.employeeBindingSource;
            this.employeeNameComboBox.DisplayMember = "EmployeeName";
            this.employeeNameComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeNameComboBox.ForeColor = System.Drawing.Color.Maroon;
            this.employeeNameComboBox.FormattingEnabled = true;
            this.employeeNameComboBox.Location = new System.Drawing.Point(490, 91);
            this.employeeNameComboBox.Name = "employeeNameComboBox";
            this.employeeNameComboBox.Size = new System.Drawing.Size(200, 24);
            this.employeeNameComboBox.TabIndex = 2;
            this.employeeNameComboBox.ValueMember = "PkEmployeeId";
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // paidSalaryAmountTextBox
            // 
            this.paidSalaryAmountTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.paidSalaryAmountTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paidSalaryAmountTextBox.Location = new System.Drawing.Point(490, 169);
            this.paidSalaryAmountTextBox.Name = "paidSalaryAmountTextBox";
            this.paidSalaryAmountTextBox.Size = new System.Drawing.Size(200, 22);
            this.paidSalaryAmountTextBox.TabIndex = 3;
            // 
            // employeeDesignationTextBox
            // 
            this.employeeDesignationTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeDesignationTextBox.BackColor = System.Drawing.Color.White;
            this.employeeDesignationTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.employeeDesignationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "Designation", true));
            this.employeeDesignationTextBox.Enabled = false;
            this.employeeDesignationTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeDesignationTextBox.Location = new System.Drawing.Point(490, 131);
            this.employeeDesignationTextBox.Name = "employeeDesignationTextBox";
            this.employeeDesignationTextBox.Size = new System.Drawing.Size(200, 15);
            this.employeeDesignationTextBox.TabIndex = 3;
            // 
            // salaryOfMonthDateTimePicker
            // 
            this.salaryOfMonthDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryOfMonthDateTimePicker.CustomFormat = "MMM yyyy";
            this.salaryOfMonthDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryOfMonthDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.salaryOfMonthDateTimePicker.Location = new System.Drawing.Point(490, 207);
            this.salaryOfMonthDateTimePicker.Name = "salaryOfMonthDateTimePicker";
            this.salaryOfMonthDateTimePicker.ShowUpDown = true;
            this.salaryOfMonthDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.salaryOfMonthDateTimePicker.TabIndex = 4;
            // 
            // salaryPaymentDateDateTimePicker
            // 
            this.salaryPaymentDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.salaryPaymentDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.salaryPaymentDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salaryPaymentDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.salaryPaymentDateDateTimePicker.Location = new System.Drawing.Point(490, 53);
            this.salaryPaymentDateDateTimePicker.Name = "salaryPaymentDateDateTimePicker";
            this.salaryPaymentDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.salaryPaymentDateDateTimePicker.TabIndex = 1;
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 50;
            // 
            // frmSalaryPmt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmSalaryPmt";
            this.Text = "Salary Payment";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSalary_FormClosing);
            this.Load += new System.EventHandler(this.frmSalary_Load);
            ((System.ComponentModel.ISupportInitialize)(this.salaryPaymentBindingSource)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.ComboBox policyNumberComboBox;
        private System.Windows.Forms.BindingSource salaryPolicyBindingSource;
        private System.Windows.Forms.ComboBox employeeNameComboBox;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.BindingSource salaryPaymentBindingSource;
        private System.Windows.Forms.TextBox employeeDesignationTextBox;
        private System.Windows.Forms.DateTimePicker salaryPaymentDateDateTimePicker;
        private System.Windows.Forms.TextBox paidSalaryAmountTextBox;
        private System.Windows.Forms.DateTimePicker salaryOfMonthDateTimePicker;
        private System.Windows.Forms.Panel pnlTopControls;
    }
}