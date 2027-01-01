namespace ChMME.UserControls
{
    partial class ucSelectionGrid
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grdPartyDesignList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grdPartyDesignList)).BeginInit();
            this.SuspendLayout();
            // 
            // grdPartyDesignList
            // 
            this.grdPartyDesignList.AllowUserToAddRows = false;
            this.grdPartyDesignList.AllowUserToDeleteRows = false;
            this.grdPartyDesignList.AllowUserToResizeColumns = false;
            this.grdPartyDesignList.AllowUserToResizeRows = false;
            this.grdPartyDesignList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grdPartyDesignList.BackgroundColor = System.Drawing.Color.White;
            this.grdPartyDesignList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdPartyDesignList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdPartyDesignList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grdPartyDesignList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdPartyDesignList.Location = new System.Drawing.Point(0, 0);
            this.grdPartyDesignList.MultiSelect = false;
            this.grdPartyDesignList.Name = "grdPartyDesignList";
            this.grdPartyDesignList.ReadOnly = true;
            this.grdPartyDesignList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdPartyDesignList.RowHeadersWidth = 18;
            this.grdPartyDesignList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkSeaGreen;
            this.grdPartyDesignList.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdPartyDesignList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdPartyDesignList.Size = new System.Drawing.Size(304, 315);
            this.grdPartyDesignList.TabIndex = 1;
            this.grdPartyDesignList.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdPartyDesignList_CellMouseClick);
            // 
            // ucSelectionGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.grdPartyDesignList);
            this.Name = "ucSelectionGrid";
            this.Size = new System.Drawing.Size(304, 315);
            this.Load += new System.EventHandler(this.ucPartyDesign_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdPartyDesignList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grdPartyDesignList;

    }
}
