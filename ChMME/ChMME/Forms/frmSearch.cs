using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME.UserControls
{
    public partial class frmSearch : Form
    {
        private int _SelectedKeyID = -1;
        public int SelectedKeyID
        {
            get { return _SelectedKeyID; }
            set { _SelectedKeyID = value; }
        }

        private string _TitleHeading;

        private DeleteRecord _DeleteThisRecord;
        private ucSelectionGrid _ucSearchGrid;
        public ucSelectionGrid SearchGrid
        {
            get { return _ucSearchGrid; }
            set { _ucSearchGrid = value; }
        }

        private DataTable _DataSource;
        public DataTable DataSource
        {
            get { return _DataSource; }
            set { _DataSource = value; }
        }

        public frmSearch()
        {
            InitializeComponent();
            //BackColor = Color.FromArgb(0, 0, 0);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="titleHeading">Search Box Name</param>
        /// <param name="dataSource">DataSource of Selection Grid</param>
        public frmSearch(string titleHeading, DataTable dataSource)
            : this()
        {
            _DataSource = dataSource;
            _TitleHeading = titleHeading;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="titleHeading">Search Box Name</param>
        /// <param name="dataSource">DataSource of Selection Grid</param>
        /// <param name="businessClass">A BusinessClass (i.e: OrderBusiness, InvoiceBusiness, etc.) name to use method from that class to delete the record</param>
        public frmSearch(string titleHeading, DataTable dataSource, DeleteRecord methodUseToDelete)
            : this(titleHeading, dataSource)
        {
            _DeleteThisRecord += methodUseToDelete;
        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            _ucSearchGrid = new ucSelectionGrid(_TitleHeading);
            _ucSearchGrid.Grid.RowsDefaultCellStyle.ForeColor = Color.Black;
            _ucSearchGrid.DataSource = _DataSource;
            pnlSearch.Controls.Clear();
            pnlSearch.Controls.Add(_ucSearchGrid);
            _ucSearchGrid.Grid.ClearSelection();
            _ucSearchGrid.Size = new Size(pnlSearch.Size.Width, pnlSearch.Size.Height);
            _ucSearchGrid.Show();

            //_ucSearchGrid.ParentMethodCall += new CallBackEvent(SelectedID);
        }

        private void tsbtnReturn_Click(object sender, EventArgs e)
        {
            _ucSearchGrid.SelectedKeyID = -1;
            _ucSearchGrid.Grid.ClearSelection();
            Close();
        }

        private void tsbtnPick_Click(object sender, EventArgs e)
        {
            _SelectedKeyID = _ucSearchGrid.SelectedKeyID;
            Close();
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            if (_ucSearchGrid.SelectedKeyID > 0 && _ucSearchGrid.Grid.SelectedRows.Count > 0)
            {
                try
                {
                    int rowIndex = _ucSearchGrid.Grid.SelectedRows[0].Index;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes &&
                        _DeleteThisRecord(Convert.ToInt32(_ucSearchGrid.SelectedKeyID)))
                    {
                        _ucSearchGrid.Grid.Rows.RemoveAt(rowIndex);
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }
    }
}
