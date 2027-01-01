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

        private bool _AllowToDelete;
        public bool AllowToDelete
        {
            get { return _AllowToDelete; }
            set { _AllowToDelete = value; }
        }

        private string _TitleHeading;
        private string _DeleteFromTable = string.Empty;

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

            _AllowToDelete = false;
            tsbtnDelete.Enabled = false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="titleHeading">Search Box Name</param>
        /// <param name="dataSource">DataSource of Selection Grid</param>
        /// <param name="businessClass">A BusinessClass (i.e: OrderBusiness, InvoiceBusiness, etc.) name to use method from that class to delete the record</param>
        internal frmSearch(string titleHeading, DataTable dataSource, BusinessGenerics.enmDBTable tableName)
            : this(titleHeading, dataSource)
        {
            _DeleteFromTable = BusinessGenerics.DBTables[tableName];

            _AllowToDelete = true;
            tsbtnDelete.Enabled = true;
        }

        /// <summary>
        /// Use to Delete a record, using Business Specific class for that Module
        /// </summary>
        /// <param name="titleHeading"></param>
        /// <param name="dataSource"></param>
        /// <param name="methodUseToDelete">A method of Business Class use to Delete records</param>
        public frmSearch(string titleHeading, DataTable dataSource, DeleteRecord methodUseToDelete)
            : this(titleHeading, dataSource)
        {
            _DeleteThisRecord += methodUseToDelete;

            _AllowToDelete = true;
            tsbtnDelete.Enabled = true;
        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            _ucSearchGrid = new ucSelectionGrid(_TitleHeading);
            _ucSearchGrid.DataSource = _DataSource;
            _ucSearchGrid.LoadIntoParent(pnlSearch);            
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
            try
            {
                if (_ucSearchGrid.SelectedKeyID > 0 && _ucSearchGrid.Grid.SelectedRows.Count > 0)
                {
                    int rowIndex = _ucSearchGrid.Grid.SelectedRows[0].Index;
                    bool isDeleted = false;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        // if any method is registered to delete
                        // then use Registered Method for delete record
                        if (_DeleteThisRecord != null)
                        {
                            isDeleted = _DeleteThisRecord(Convert.ToInt32(_ucSearchGrid.SelectedKeyID));
                        }
                        else
                        {
                            isDeleted = BaseBusiness.DeleteRecord(_DeleteFromTable, Convert.ToInt32(_ucSearchGrid.SelectedKeyID));
                        }

                        if (isDeleted)
                        {
                            _ucSearchGrid.Grid.Rows.RemoveAt(rowIndex);
                            _ucSearchGrid.SelectedKeyID = -1;
                            MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                        }
                    }
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
