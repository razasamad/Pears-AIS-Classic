using System;
using System.Data;
using System.Drawing;
using WinFrm = System.Windows.Forms;

namespace ChMME.UserControls
{
    public partial class ucSelectionGrid : UserControl
    {
        #region Members
        // an event to handle above delegate
        public event CallBackEvent ParentMethodCall;
        public enum ControlType { PartyDesign, OrderStitch, Normal, DataEntry };

        private DataTable _DataSource;
        private int _SelectedKeyID;
        private string _KeyColumnName;
        private object[] _Stitches;
        private double _Rates;
        private ControlType _CurrentUseAs;
        #endregion

        #region Properties
        public double Rates
        {
            get { return _Rates; }
            set { _Rates = value; }
        }

        public object[] Stitches
        {
            get { return _Stitches; }
            set { _Stitches = value; }
        }

        public int SelectedKeyID
        {
            get { return _SelectedKeyID; }
            set { _SelectedKeyID = value; }
        }

        public DataTable DataSource
        {
            get { return _DataSource; }
            set
            {
                _DataSource = value;

                //if (_DataSource.Columns.Count > 5)
                //{
                Grid.AutoSizeColumnsMode = WinFrm.DataGridViewAutoSizeColumnsMode.None;
                Grid.AutoResizeColumns();
                //}
                //else
                //{
                //    Grid.AutoSizeColumnsMode = WinFrm.DataGridViewAutoSizeColumnsMode.Fill;
                //}

                Grid.RefreshEdit();
            }
        }

        public WinFrm.DataGridView Grid
        {
            get { return grdPartyDesignList; }
        }
        #endregion

        #region Constructors
        public ucSelectionGrid()
        {
            InitializeComponent();
            _CurrentUseAs = ControlType.Normal;
        }

        public ucSelectionGrid(string controlTitle)
            : this()
        {
            tslblControlName.Text = controlTitle;
        }

        public ucSelectionGrid(ControlType usingAs, string controlTitle)
            : this(controlTitle)
        {
            _CurrentUseAs = usingAs;
        }
        #endregion

        #region Events
        private void ucPartyDesign_Load(object sender, EventArgs e)
        {
            grdPartyDesignList.DataSource = _DataSource;

            if (grdPartyDesignList.Columns.Count > 0)
            {
                foreach (WinFrm.DataGridViewColumn col in grdPartyDesignList.Columns)
                {
                    col.SortMode = WinFrm.DataGridViewColumnSortMode.NotSortable;

                    // hide key columns
                    if (col.Name.ToLower().StartsWith("pk") || col.Name.ToLower().StartsWith("fk"))
                        col.Visible = false;

                    if (col.Name.ToLower().StartsWith("pk"))
                        _KeyColumnName = col.Name;
                }
            }
        }

        public void grdPartyDesignList_CellMouseClick(object sender, WinFrm.DataGridViewCellMouseEventArgs e)
        {
            if (_CurrentUseAs != ControlType.DataEntry && grdPartyDesignList.Rows.Count > 0 && e.RowIndex >= 0)
            {
                _SelectedKeyID = Convert.ToInt32(grdPartyDesignList.Rows[e.RowIndex].Cells[_KeyColumnName].Value);

                RefreshDesignRates(e.RowIndex);

                RefreshOrderStitches(e.RowIndex);

                if (ParentMethodCall != null)
                    ParentMethodCall();
            }
        }
        #endregion

        #region Method
        public void LoadIntoParent(WinFrm.Control parentControl)
        {
            Grid.RowsDefaultCellStyle.ForeColor = Color.Black;
            Dock = WinFrm.DockStyle.Fill;

            parentControl.Controls.Clear();
            parentControl.Controls.Add(this);

            Grid.ClearSelection();

            Show();
        }

        public double RefreshDesignRates(int selectedRowindex = 0)
        {
            if (_CurrentUseAs == ControlType.PartyDesign)
            {
                _Rates =
                            Convert.ToDouble(
                                grdPartyDesignList.Rows[selectedRowindex].Cells[
                                grdPartyDesignList.Columns.IndexOf(grdPartyDesignList.Columns["Rate"])].Value);
            }

            return _Rates;
        }

        public object[] RefreshOrderStitches(int selectedRowindex = 0)
        {
            if (_CurrentUseAs == ControlType.OrderStitch && grdPartyDesignList.Rows.Count > 0 && selectedRowindex >= 0)
            {
                WinFrm.DataGridViewRow row;
                row = grdPartyDesignList.Rows[selectedRowindex];

                _Stitches = new object[] { row.Cells["Front"].Value, row.Cells["Back"].Value, row.Cells["Gala"].Value, row.Cells["Daman"].Value, row.Cells["Dopatta"].Value };
            }

            return _Stitches;
        }
        #endregion
    }
}
