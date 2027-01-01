namespace ChMME
{
    partial class frmEmployee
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
            System.Windows.Forms.Label addressLabel;
            System.Windows.Forms.Label contactLabel;
            System.Windows.Forms.Label designationLabel;
            System.Windows.Forms.Label employeeCodeLabel;
            System.Windows.Forms.Label employeeNameLabel;
            System.Windows.Forms.Label joiningDateLabel;
            System.Windows.Forms.Label nICLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEmployee));
            this.pnlBody = new System.Windows.Forms.Panel();
            this.designationComboBox = new System.Windows.Forms.ComboBox();
            this.employeeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.addressTextBox = new System.Windows.Forms.TextBox();
            this.contactTextBox = new System.Windows.Forms.TextBox();
            this.employeeCodeTextBox = new System.Windows.Forms.TextBox();
            this.employeeNameTextBox = new System.Windows.Forms.TextBox();
            this.joiningDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.nICTextBox = new System.Windows.Forms.TextBox();
            this.pnlTopControls = new System.Windows.Forms.Panel();
            addressLabel = new System.Windows.Forms.Label();
            contactLabel = new System.Windows.Forms.Label();
            designationLabel = new System.Windows.Forms.Label();
            employeeCodeLabel = new System.Windows.Forms.Label();
            employeeNameLabel = new System.Windows.Forms.Label();
            joiningDateLabel = new System.Windows.Forms.Label();
            nICLabel = new System.Windows.Forms.Label();
            this.pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // addressLabel
            // 
            addressLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            addressLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            addressLabel.Location = new System.Drawing.Point(553, 128);
            addressLabel.Name = "addressLabel";
            addressLabel.Size = new System.Drawing.Size(62, 16);
            addressLabel.TabIndex = 22;
            addressLabel.Text = "Address:";
            addressLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // contactLabel
            // 
            contactLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            contactLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            contactLabel.Location = new System.Drawing.Point(215, 128);
            contactLabel.Name = "contactLabel";
            contactLabel.Size = new System.Drawing.Size(56, 16);
            contactLabel.TabIndex = 23;
            contactLabel.Text = "Contact:";
            contactLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // designationLabel
            // 
            designationLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            designationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            designationLabel.Location = new System.Drawing.Point(532, 51);
            designationLabel.Name = "designationLabel";
            designationLabel.Size = new System.Drawing.Size(83, 16);
            designationLabel.TabIndex = 24;
            designationLabel.Text = "Designation:";
            designationLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeCodeLabel
            // 
            employeeCodeLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeCodeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeCodeLabel.ForeColor = System.Drawing.Color.DimGray;
            employeeCodeLabel.Location = new System.Drawing.Point(134, 14);
            employeeCodeLabel.Name = "employeeCodeLabel";
            employeeCodeLabel.Size = new System.Drawing.Size(137, 22);
            employeeCodeLabel.TabIndex = 25;
            employeeCodeLabel.Text = "Employee Code:";
            employeeCodeLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // employeeNameLabel
            // 
            employeeNameLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            employeeNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            employeeNameLabel.ForeColor = System.Drawing.Color.DimGray;
            employeeNameLabel.Location = new System.Drawing.Point(130, 52);
            employeeNameLabel.Name = "employeeNameLabel";
            employeeNameLabel.Size = new System.Drawing.Size(141, 22);
            employeeNameLabel.TabIndex = 26;
            employeeNameLabel.Text = "Employee Name:";
            employeeNameLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // joiningDateLabel
            // 
            joiningDateLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            joiningDateLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            joiningDateLabel.Location = new System.Drawing.Point(185, 90);
            joiningDateLabel.Name = "joiningDateLabel";
            joiningDateLabel.Size = new System.Drawing.Size(86, 16);
            joiningDateLabel.TabIndex = 27;
            joiningDateLabel.Text = "Joining Date:";
            joiningDateLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // nICLabel
            // 
            nICLabel.Anchor = System.Windows.Forms.AnchorStyles.Top;
            nICLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            nICLabel.Location = new System.Drawing.Point(582, 90);
            nICLabel.Name = "nICLabel";
            nICLabel.Size = new System.Drawing.Size(33, 16);
            nICLabel.TabIndex = 28;
            nICLabel.Text = "NIC:";
            nICLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlBody.Controls.Add(this.designationComboBox);
            this.pnlBody.Controls.Add(addressLabel);
            this.pnlBody.Controls.Add(contactLabel);
            this.pnlBody.Controls.Add(designationLabel);
            this.pnlBody.Controls.Add(employeeCodeLabel);
            this.pnlBody.Controls.Add(employeeNameLabel);
            this.pnlBody.Controls.Add(joiningDateLabel);
            this.pnlBody.Controls.Add(nICLabel);
            this.pnlBody.Controls.Add(this.addressTextBox);
            this.pnlBody.Controls.Add(this.contactTextBox);
            this.pnlBody.Controls.Add(this.employeeCodeTextBox);
            this.pnlBody.Controls.Add(this.employeeNameTextBox);
            this.pnlBody.Controls.Add(this.joiningDateDateTimePicker);
            this.pnlBody.Controls.Add(this.nICTextBox);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBody.Location = new System.Drawing.Point(0, 44);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1008, 161);
            this.pnlBody.TabIndex = 0;
            // 
            // designationComboBox
            // 
            this.designationComboBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.designationComboBox.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.employeeBindingSource, "Designation", true));
            this.designationComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.designationComboBox.FormattingEnabled = true;
            this.designationComboBox.Items.AddRange(new object[] {
            "Operator",
            "Helper",
            "Manager",
            "Others"});
            this.designationComboBox.Location = new System.Drawing.Point(623, 51);
            this.designationComboBox.Name = "designationComboBox";
            this.designationComboBox.Size = new System.Drawing.Size(200, 24);
            this.designationComboBox.TabIndex = 2;
            // 
            // employeeBindingSource
            // 
            this.employeeBindingSource.DataSource = typeof(ChMME.BO.Employee);
            // 
            // addressTextBox
            // 
            this.addressTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.addressTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "Address", true));
            this.addressTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addressTextBox.Location = new System.Drawing.Point(623, 128);
            this.addressTextBox.Name = "addressTextBox";
            this.addressTextBox.Size = new System.Drawing.Size(200, 22);
            this.addressTextBox.TabIndex = 6;
            // 
            // contactTextBox
            // 
            this.contactTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.contactTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "Contact", true));
            this.contactTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contactTextBox.Location = new System.Drawing.Point(279, 128);
            this.contactTextBox.Name = "contactTextBox";
            this.contactTextBox.Size = new System.Drawing.Size(200, 22);
            this.contactTextBox.TabIndex = 5;
            // 
            // employeeCodeTextBox
            // 
            this.employeeCodeTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeCodeTextBox.BackColor = System.Drawing.Color.White;
            this.employeeCodeTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "EmployeeCode", true));
            this.employeeCodeTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeCodeTextBox.ForeColor = System.Drawing.Color.White;
            this.employeeCodeTextBox.Location = new System.Drawing.Point(279, 14);
            this.employeeCodeTextBox.Name = "employeeCodeTextBox";
            this.employeeCodeTextBox.Size = new System.Drawing.Size(200, 22);
            this.employeeCodeTextBox.TabIndex = 0;
            // 
            // employeeNameTextBox
            // 
            this.employeeNameTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.employeeNameTextBox.BackColor = System.Drawing.Color.White;
            this.employeeNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "EmployeeName", true));
            this.employeeNameTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.employeeNameTextBox.ForeColor = System.Drawing.Color.White;
            this.employeeNameTextBox.Location = new System.Drawing.Point(279, 52);
            this.employeeNameTextBox.Name = "employeeNameTextBox";
            this.employeeNameTextBox.Size = new System.Drawing.Size(200, 22);
            this.employeeNameTextBox.TabIndex = 1;
            // 
            // joiningDateDateTimePicker
            // 
            this.joiningDateDateTimePicker.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.joiningDateDateTimePicker.CustomFormat = "MMM dd, yyyy";
            this.joiningDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.employeeBindingSource, "JoiningDate", true));
            this.joiningDateDateTimePicker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.joiningDateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.joiningDateDateTimePicker.Location = new System.Drawing.Point(279, 90);
            this.joiningDateDateTimePicker.Name = "joiningDateDateTimePicker";
            this.joiningDateDateTimePicker.Size = new System.Drawing.Size(200, 22);
            this.joiningDateDateTimePicker.TabIndex = 3;
            // 
            // nICTextBox
            // 
            this.nICTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.nICTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.employeeBindingSource, "NIC", true));
            this.nICTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nICTextBox.Location = new System.Drawing.Point(623, 90);
            this.nICTextBox.Name = "nICTextBox";
            this.nICTextBox.Size = new System.Drawing.Size(200, 22);
            this.nICTextBox.TabIndex = 4;
            // 
            // pnlTopControls
            // 
            this.pnlTopControls.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopControls.Location = new System.Drawing.Point(0, 0);
            this.pnlTopControls.Name = "pnlTopControls";
            this.pnlTopControls.Size = new System.Drawing.Size(1008, 44);
            this.pnlTopControls.TabIndex = 48;
            // 
            // frmEmployee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 702);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTopControls);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmEmployee";
            this.Text = "Employee";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmEmployee_FormClosing);
            this.Load += new System.EventHandler(this.frmEmployee_Load);
            this.pnlBody.ResumeLayout(false);
            this.pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeeBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.BindingSource employeeBindingSource;
        private System.Windows.Forms.TextBox addressTextBox;
        private System.Windows.Forms.TextBox contactTextBox;
        private System.Windows.Forms.TextBox employeeCodeTextBox;
        private System.Windows.Forms.TextBox employeeNameTextBox;
        private System.Windows.Forms.DateTimePicker joiningDateDateTimePicker;
        private System.Windows.Forms.TextBox nICTextBox;
        private System.Windows.Forms.ComboBox designationComboBox;
        private System.Windows.Forms.Panel pnlTopControls;




    }
}