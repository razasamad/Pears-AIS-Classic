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
            this.tsStandardBar = new System.Windows.Forms.ToolStrip();
            this.tslblControlName = new System.Windows.Forms.ToolStripLabel();
            this.grdPartyDesignList = new System.Windows.Forms.DataGridView();
            this.tsStandardBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPartyDesignList)).BeginInit();
            this.SuspendLayout();
            // 
            // tsStandardBar
            // 
            this.tsStandardBar.BackColor = System.Drawing.Color.White;
            this.tsStandardBar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.tsStandardBar.CanOverflow = false;
            this.tsStandardBar.GripMargin = new System.Windows.Forms.Padding(0);
            this.tsStandardBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsStandardBar.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.tsStandardBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblControlName});
            this.tsStandardBar.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.tsStandardBar.Location = new System.Drawing.Point(0, 0);
            this.tsStandardBar.Name = "tsStandardBar";
            this.tsStandardBar.Padding = new System.Windows.Forms.Padding(5, 0, 5, 5);
            this.tsStandardBar.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tsStandardBar.ShowItemToolTips = false;
            this.tsStandardBar.Size = new System.Drawing.Size(304, 25);
            this.tsStandardBar.Stretch = true;
            this.tsStandardBar.TabIndex = 42;
            // 
            // tslblControlName
            // 
            this.tslblControlName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tslblControlName.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tslblControlName.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tslblControlName.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.tslblControlName.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.tslblControlName.Margin = new System.Windows.Forms.Padding(0);
            this.tslblControlName.Name = "tslblControlName";
            this.tslblControlName.Size = new System.Drawing.Size(98, 20);
            this.tslblControlName.Text = "[Control Title]";
            // 
            // grdPartyDesignList
            // 
            this.grdPartyDesignList.AllowUserToAddRows = false;
            this.grdPartyDesignList.AllowUserToDeleteRows = false;
            this.grdPartyDesignList.AllowUserToResizeColumns = false;
            this.grdPartyDesignList.AllowUserToResizeRows = false;
            this.grdPartyDesignList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.grdPartyDesignList.BackgroundColor = System.Drawing.Color.White;
            this.grdPartyDesignList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdPartyDesignList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdPartyDesignList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grdPartyDesignList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grdPartyDesignList.Location = new System.Drawing.Point(0, 25);
            this.grdPartyDesignList.MultiSelect = false;
            this.grdPartyDesignList.Name = "grdPartyDesignList";
            this.grdPartyDesignList.ReadOnly = true;
            this.grdPartyDesignList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grdPartyDesignList.RowHeadersWidth = 18;
            this.grdPartyDesignList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.DarkSeaGreen;
            this.grdPartyDesignList.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdPartyDesignList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdPartyDesignList.Size = new System.Drawing.Size(304, 290);
            this.grdPartyDesignList.TabIndex = 43;
            this.grdPartyDesignList.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.grdPartyDesignList_CellMouseClick);
            // 
            // ucSelectionGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.grdPartyDesignList);
            this.Controls.Add(this.tsStandardBar);
            this.Name = "ucSelectionGrid";
            this.Size = new System.Drawing.Size(304, 315);
            this.Load += new System.EventHandler(this.ucPartyDesign_Load);
            this.tsStandardBar.ResumeLayout(false);
            this.tsStandardBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPartyDesignList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tsStandardBar;
        private System.Windows.Forms.ToolStripLabel tslblControlName;
        private System.Windows.Forms.DataGridView grdPartyDesignList;

    }
}
