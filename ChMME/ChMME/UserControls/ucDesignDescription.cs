using System;
using System.Data;
using ChMME.UserControls.ControlBO;
using WinFrm = System.Windows.Forms;

namespace ChMME.UserControls
{
    public partial class ucDesignDescription : WinFrm.UserControl
    {
        private bool _RenderWithStitchCount;
        private DesignList _DesignList;

        internal DesignList DesignListObj
        {
            get { return _DesignList; }
            set { _DesignList = value; }
        }

        public ucDesignDescription(bool renderWithStitchCount)
        {
            InitializeComponent();
            _RenderWithStitchCount = renderWithStitchCount;
        }

        public WinFrm.DataGridView GridDesignList { get { return grdDesignList; } }

        private void DesignDescription_Load(object sender, EventArgs e)
        {
            _DesignList = new DesignList(_RenderWithStitchCount);
            grdDesignList.DataSource = (_DesignList).DesignTable;

            foreach (WinFrm.DataGridViewColumn col in grdDesignList.Columns)
            {
                col.SortMode = WinFrm.DataGridViewColumnSortMode.NotSortable;
            }
        }

        public void Refresh(DataRowView record)
        {
            if (_RenderWithStitchCount)
            {
                string value;

                foreach (WinFrm.DataGridViewRow row in grdDesignList.Rows)
                {
                    value = row.Cells[0].Value + "Stitch";
                    row.Cells[1].Value = Convert.ToInt32(record.Row[value]);
                }
            }
        }
    }
}
