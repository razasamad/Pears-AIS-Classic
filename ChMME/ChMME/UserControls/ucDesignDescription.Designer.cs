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
            this.grdDesignList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdDesignList)).BeginInit();
            this.SuspendLayout();
            // 
            // grdDesignList
            // 
            this.grdDesignList.AllowUserToAddRows = false;
            this.grdDesignList.AllowUserToDeleteRows = false;
            this.grdDesignList.AllowUserToResizeColumns = false;
            this.grdDesignList.AllowUserToResizeRows = false;
            this.grdDesignList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdDesignList.BackgroundColor = System.Drawing.Color.White;
            this.grdDesignList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdDesignList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdDesignList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdDesignList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdDesignList.Location = new System.Drawing.Point(0, 0);
            this.grdDesignList.MultiSelect = false;
            this.grdDesignList.Name = "grdDesignList";
            this.grdDesignList.RowHeadersVisible = false;
            this.grdDesignList.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.grdDesignList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdDesignList.Size = new System.Drawing.Size(290, 265);
            this.grdDesignList.TabIndex = 0;
            // 
            // ucDesignDescription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grdDesignList);
            this.Name = "ucDesignDescription";
            this.Size = new System.Drawing.Size(290, 265);
            this.Load += new System.EventHandler(this.DesignDescription_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdDesignList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grdDesignList;
    }
}
