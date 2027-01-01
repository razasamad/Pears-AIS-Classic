namespace ChMME
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.Label fkEmployeeIDLabel;
            System.Windows.Forms.Label monthlySalaryAmountLabel;
            System.Windows.Forms.Label policyNumberLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.salaryPolicyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.salaryPolicyBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.salaryPolicyBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.fkEmployeeIDTextBox = new System.Windows.Forms.TextBox();
            this.monthlySalaryAmountTextBox = new System.Windows.Forms.TextBox();
            this.policyNumberComboBox = new System.Windows.Forms.ComboBox();
            this.grdColorShades = new System.Windows.Forms.DataGridView();
            this.ShadeNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ShadeQtyColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            fkEmployeeIDLabel = new System.Windows.Forms.Label();
            monthlySalaryAmountLabel = new System.Windows.Forms.Label();
            policyNumberLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingNavigator)).BeginInit();
            this.salaryPolicyBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).BeginInit();
            this.SuspendLayout();
            // 
            // salaryPolicyBindingSource
            // 
            this.salaryPolicyBindingSource.DataSource = typeof(ChMME.BO.SalaryPolicy);
            // 
            // salaryPolicyBindingNavigator
            // 
            this.salaryPolicyBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.salaryPolicyBindingNavigator.BindingSource = this.salaryPolicyBindingSource;
            this.salaryPolicyBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.salaryPolicyBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.salaryPolicyBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.salaryPolicyBindingNavigatorSaveItem});
            this.salaryPolicyBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.salaryPolicyBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.salaryPolicyBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.salaryPolicyBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.salaryPolicyBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.salaryPolicyBindingNavigator.Name = "salaryPolicyBindingNavigator";
            this.salaryPolicyBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.salaryPolicyBindingNavigator.Size = new System.Drawing.Size(881, 25);
            this.salaryPolicyBindingNavigator.TabIndex = 0;
            this.salaryPolicyBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // salaryPolicyBindingNavigatorSaveItem
            // 
            this.salaryPolicyBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.salaryPolicyBindingNavigatorSaveItem.Enabled = false;
            this.salaryPolicyBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("salaryPolicyBindingNavigatorSaveItem.Image")));
            this.salaryPolicyBindingNavigatorSaveItem.Name = "salaryPolicyBindingNavigatorSaveItem";
            this.salaryPolicyBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.salaryPolicyBindingNavigatorSaveItem.Text = "Save Data";
            // 
            // fkEmployeeIDLabel
            // 
            fkEmployeeIDLabel.AutoSize = true;
            fkEmployeeIDLabel.Location = new System.Drawing.Point(296, 112);
            fkEmployeeIDLabel.Name = "fkEmployeeIDLabel";
            fkEmployeeIDLabel.Size = new System.Drawing.Size(85, 13);
            fkEmployeeIDLabel.TabIndex = 1;
            fkEmployeeIDLabel.Text = "Fk Employee ID:";
            // 
            // fkEmployeeIDTextBox
            // 
            this.fkEmployeeIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.salaryPolicyBindingSource, "FkEmployeeID", true));
            this.fkEmployeeIDTextBox.Location = new System.Drawing.Point(420, 109);
            this.fkEmployeeIDTextBox.Name = "fkEmployeeIDTextBox";
            this.fkEmployeeIDTextBox.Size = new System.Drawing.Size(121, 20);
            this.fkEmployeeIDTextBox.TabIndex = 2;
            // 
            // monthlySalaryAmountLabel
            // 
            monthlySalaryAmountLabel.AutoSize = true;
            monthlySalaryAmountLabel.Location = new System.Drawing.Point(296, 138);
            monthlySalaryAmountLabel.Name = "monthlySalaryAmountLabel";
            monthlySalaryAmountLabel.Size = new System.Drawing.Size(118, 13);
            monthlySalaryAmountLabel.TabIndex = 3;
            monthlySalaryAmountLabel.Text = "Monthly Salary Amount:";
            // 
            // monthlySalaryAmountTextBox
            // 
            this.monthlySalaryAmountTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.salaryPolicyBindingSource, "MonthlySalaryAmount", true));
            this.monthlySalaryAmountTextBox.Location = new System.Drawing.Point(420, 135);
            this.monthlySalaryAmountTextBox.Name = "monthlySalaryAmountTextBox";
            this.monthlySalaryAmountTextBox.Size = new System.Drawing.Size(121, 20);
            this.monthlySalaryAmountTextBox.TabIndex = 4;
            // 
            // policyNumberLabel
            // 
            policyNumberLabel.AutoSize = true;
            policyNumberLabel.Location = new System.Drawing.Point(296, 164);
            policyNumberLabel.Name = "policyNumberLabel";
            policyNumberLabel.Size = new System.Drawing.Size(78, 13);
            policyNumberLabel.TabIndex = 5;
            policyNumberLabel.Text = "Policy Number:";
            // 
            // policyNumberComboBox
            // 
            this.policyNumberComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.salaryPolicyBindingSource, "PolicyNumber", true));
            this.policyNumberComboBox.FormattingEnabled = true;
            this.policyNumberComboBox.Location = new System.Drawing.Point(420, 161);
            this.policyNumberComboBox.Name = "policyNumberComboBox";
            this.policyNumberComboBox.Size = new System.Drawing.Size(121, 21);
            this.policyNumberComboBox.TabIndex = 6;
            // 
            // grdColorShades
            // 
            this.grdColorShades.AllowUserToAddRows = false;
            this.grdColorShades.AllowUserToDeleteRows = false;
            this.grdColorShades.Anchor = System.Windows.Forms.AnchorStyles.Top;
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
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grdColorShades.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdColorShades.EnableHeadersVisualStyles = false;
            this.grdColorShades.Location = new System.Drawing.Point(244, 212);
            this.grdColorShades.MultiSelect = false;
            this.grdColorShades.Name = "grdColorShades";
            this.grdColorShades.RowHeadersVisible = false;
            this.grdColorShades.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.grdColorShades.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdColorShades.Size = new System.Drawing.Size(249, 141);
            this.grdColorShades.TabIndex = 82;
            // 
            // ShadeNameColumn
            // 
            this.ShadeNameColumn.HeaderText = "Shade Name";
            this.ShadeNameColumn.Name = "ShadeNameColumn";
            // 
            // ShadeQtyColumn
            // 
            this.ShadeQtyColumn.HeaderText = "Shade %";
            this.ShadeQtyColumn.Name = "ShadeQtyColumn";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(881, 750);
            this.Controls.Add(this.grdColorShades);
            this.Controls.Add(fkEmployeeIDLabel);
            this.Controls.Add(this.fkEmployeeIDTextBox);
            this.Controls.Add(monthlySalaryAmountLabel);
            this.Controls.Add(this.monthlySalaryAmountTextBox);
            this.Controls.Add(policyNumberLabel);
            this.Controls.Add(this.policyNumberComboBox);
            this.Controls.Add(this.salaryPolicyBindingNavigator);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.salaryPolicyBindingNavigator)).EndInit();
            this.salaryPolicyBindingNavigator.ResumeLayout(false);
            this.salaryPolicyBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdColorShades)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource salaryPolicyBindingSource;
        private System.Windows.Forms.BindingNavigator salaryPolicyBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton salaryPolicyBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox fkEmployeeIDTextBox;
        private System.Windows.Forms.TextBox monthlySalaryAmountTextBox;
        private System.Windows.Forms.ComboBox policyNumberComboBox;
        private System.Windows.Forms.DataGridView grdColorShades;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ShadeQtyColumn;







    }
}