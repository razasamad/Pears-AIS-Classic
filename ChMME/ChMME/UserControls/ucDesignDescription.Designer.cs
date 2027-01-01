namespace ChMME.UserControls
{
    partial class ucDesignDescription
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grdDesign = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdDesign)).BeginInit();
            this.SuspendLayout();
            // 
            // grdDesignList
            // 
            this.grdDesign.AllowUserToAddRows = false;
            this.grdDesign.AllowUserToDeleteRows = false;
            this.grdDesign.AllowUserToResizeColumns = false;
            this.grdDesign.AllowUserToResizeRows = false;
            this.grdDesign.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdDesign.BackgroundColor = System.Drawing.Color.White;
            this.grdDesign.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdDesign.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdDesign.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDesign.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDesign.Location = new System.Drawing.Point(0, 0);
            this.grdDesign.MultiSelect = false;
            this.grdDesign.Name = "grdDesignList";
            this.grdDesign.RowHeadersVisible = false;
            this.grdDesign.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdDesign.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdDesign.Size = new System.Drawing.Size(290, 265);
            this.grdDesign.TabIndex = 0;
            // 
            // ucDesignDescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grdDesign);
            this.Name = "ucDesignDescription";
            this.Size = new System.Drawing.Size(290, 265);
            this.Load += new System.EventHandler(this.DesignDescription_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDesign)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grdDesign;
    }
}
