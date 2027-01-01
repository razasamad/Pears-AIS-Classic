namespace ChMME
{
    partial class frmSalaryPaymentPolicy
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSalaryPaymentPolicy));
            this.salaryPolicyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlBody = new System.Windows.Forms.Panel();
            this.policyNumberTextBox = new System.Windows.Forms.TextBox();
            this.grdEmployeeSalary = new System.Windows.Forms.DataGridView();
            this.EmployeeID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeNameColumnView = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EmployeeSalaryColumnView = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryPolicyLineBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pnlTopControls = new System.Windows.Forms.Panel();
            policyNumberLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).BeginInit();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdEmployeeSalary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyLineBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // policyNumberLabel
            // 
            policyNumberLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            policyNumberLabel.AutoSize = true;
            policyNumberLabel.Location = new System.Drawing.Point(350, 28);
            policyNumberLabel.Name = "policyNumberLabel";
            policyNumberLabel.Size = new System.Drawing.Size(99, 16);
            policyNumberLabel.TabIndex = 83;
            policyNumberLabel.Text = "Policy Number:";
            // 
            // salaryPolicyBindingSource
            // 
            this.salaryPolicyBindingSource.DataSource = typeof(ChMME.BO.SalaryPolicy);
            // 
            // pnlBody
            // 
            this.pnlBody.Controls.Add(this.policyNumberTextBox);
            this.pnlBody.Controls.Add(this.grdEmployeeSalary);
            this.pnlBody.Controls.Add(policyNumberLabel);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 310);
            this.pnlBody.TabIndex = 49;
            // 
            // policyNumberTextBox
            // 
            this.policyNumberTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.policyNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.salaryPolicyBindingSource, "PolicyNumber", true));
            this.policyNumberTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.policyNumberTextBox.Location = new System.Drawing.Point(473, 25);
            this.policyNumberTextBox.Name = "policyNumberTextBox";
            this.policyNumberTextBox.Size = new System.Drawing.Size(160, 22);
            this.policyNumberTextBox.TabIndex = 119;
            // 
            // grdEmployeeSalary
            // 
            this.grdEmployeeSalary.AllowUserToAddRows = false;
            this.grdEmployeeSalary.AllowUserToDeleteRows = false;
            this.grdEmployeeSalary.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.grdEmployeeSalary.AutoGenerateColumns = false;
            this.grdEmployeeSalary.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdEmployeeSalary.BackgroundColor = System.Drawing.Color.White;
            this.grdEmployeeSalary.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdEmployeeSalary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdEmployeeSalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdEmployeeSalary.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EmployeeID,
            this.EmployeeNameColumnView,
            this.EmployeeSalaryColumnView});
            this.grdEmployeeSalary.DataSource = this.salaryPolicyLineBindingSource;
            this.grdEmployeeSalary.EnableHeadersVisualStyles = false;
            this.grdEmployeeSalary.Location = new System.Drawing.Point(222, 63);
            this.grdEmployeeSalary.MultiSelect = false;
            this.grdEmployeeSalary.Name = "grdEmployeeSalary";
            this.grdEmployeeSalary.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdEmployeeSalary.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdEmployeeSalary.Size = new System.Drawing.Size(565, 223);
            this.grdEmployeeSalary.TabIndex = 85;
            // 
            // EmployeeID
            // 
            this.EmployeeID.DataPropertyName = "EmployeeID";
            this.EmployeeID.HeaderText = "EmployeeID";
            this.EmployeeID.Name = "EmployeeID";
            this.EmployeeID.Visible = false;
            // 
            // EmployeeNameColumnView
            // 
            this.EmployeeNameColumnView.DataPropertyName = "EmployeeName";
            this.EmployeeNameColumnView.HeaderText = "EmployeeName";
            this.EmployeeNameColumnView.Name = "EmployeeNameColumnView";
            this.EmployeeNameColumnView.ReadOnly = true;
            // 
            // EmployeeSalaryColumnView
            // 
            this.EmployeeSalaryColumnView.DataPropertyName = "EmployeeSalary";
            this.EmployeeSalaryColumnView.HeaderText = "EmployeeSalary";
            this.EmployeeSalaryColumnView.Name = "EmployeeSalaryColumnView";
            // 
            // salaryPolicyLineBindingSource
            // 
            this.salaryPolicyLineBindingSource.DataMember = "SalaryPolicyLine";
            this.salaryPolicyLineBindingSource.DataSource = this.salaryPolicyBindingSource;
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 51;
            // 
            // frmSalaryPaymentPolicy
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSalaryPaymentPolicy";
            this.Text = "Salary Payment Policy";
            this.Load += new System.EventHandler(this.frmSalaryPaymentPolicy_Load);
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdEmployeeSalary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyLineBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.DataGridView grdEmployeeSalary;
        private System.Windows.Forms.BindingSource salaryPolicyBindingSource;
        private System.Windows.Forms.TextBox policyNumberTextBox;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.BindingSource salaryPolicyLineBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeID;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeNameColumnView;
        private System.Windows.Forms.DataGridViewTextBoxColumn EmployeeSalaryColumnView;
        private System.Windows.Forms.Panel pnlTopControls;
    }
}