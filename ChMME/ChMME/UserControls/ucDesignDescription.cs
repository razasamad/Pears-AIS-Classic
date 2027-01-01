using System;
using System.Collections.Generic;
using System.Data;
using ChMME.UserControls.ControlBO;
using WinFrm = System.Windows.Forms;

namespace ChMME.UserControls
{
    public partial class ucDesignDescription : WinFrm.UserControl
    {
        #region Members
        private bool _RenderWithStitchCount;
        private DesignList _DesignList;
        private int _CompletedRounds;
        private Dictionary<int, int> _OrderStitchList = new Dictionary<int, int>();
        #endregion

        #region Properties
        public Dictionary<int, int> OrderStitchList
        {
            get { return _OrderStitchList; }
            set { _OrderStitchList = value; }
        }

        public int CompletedRounds
        {
            get { return _CompletedRounds; }
            set { _CompletedRounds = value; }
        }

        public WinFrm.DataGridView DesignGrid
        {
            get { return grdDesign; }
        }

        internal DesignList DesignList
        {
            get { return _DesignList; }
            set { _DesignList = value; }
        }
        #endregion

        public ucDesignDescription(bool renderWithStitchCount)
        {
            InitializeComponent();
            _RenderWithStitchCount = renderWithStitchCount;
        }

        #region Methods
        private void DesignDescription_Load(object sender, EventArgs e)
        {
            _DesignList = new DesignList(_RenderWithStitchCount);
            grdDesign.DataSource = (_DesignList).DesignTable;

            foreach (WinFrm.DataGridViewColumn col in grdDesign.Columns)
            {
                col.SortMode = WinFrm.DataGridViewColumnSortMode.NotSortable;
            }
        }

        public void Refresh(DataRowView record)
        {
            if (_RenderWithStitchCount)
            {
                string value;

                foreach (WinFrm.DataGridViewRow row in grdDesign.Rows)
                {
                    value = row.Cells[0].Value + "Stitch";
                    row.Cells[1].Value = Convert.ToInt32(record.Row[value]);
                }
            }
        }

        public void RoundCalculation(ucSelectionGrid ucOrderStitch, out int totalStitch)
        {
            int index = 0;
            int rounds = 0;
            int stitch = 0;
            totalStitch = 0;
            _CompletedRounds = 0;
            _OrderStitchList.Clear();

            foreach (WinFrm.DataGridViewCell val in ucOrderStitch.Grid.SelectedRows[0].Cells)
            {
                if (val.ColumnIndex > 0 && val.ColumnIndex < (ucOrderStitch.Grid.ColumnCount - 1))
                {
                    _OrderStitchList.Add(index, Convert.ToInt32(val.Value));

                    index++;
                }
            }

            index = 0;

            if (DesignGrid.Columns.Count < 3)
            {
                DesignGrid.Columns.Add(new WinFrm.DataGridViewTextBoxColumn() { Name = "Rounds" });
                DesignGrid.Columns[2].ReadOnly = true;
            }

            foreach (WinFrm.DataGridViewRow row in DesignGrid.Rows)
            {
                stitch = Convert.ToInt32(DesignGrid[1, index].Value);
                totalStitch += stitch;

                rounds = Formulae.GetCompletedRounds(_OrderStitchList[index], stitch);

                _CompletedRounds += rounds;

                row.Cells[2].Value = rounds;

                index++;
            }

            DesignGrid.AutoResizeColumns();
        }

        public void LoadIntoParent(WinFrm.Control parentControl)
        {
            parentControl.Controls.Clear();
            parentControl.Controls.Add(this);
            Dock = WinFrm.DockStyle.Fill;
            DesignGrid.AutoResizeColumns();
            DesignGrid.RefreshEdit();
            Show();
        }
        #endregion
    }
}
