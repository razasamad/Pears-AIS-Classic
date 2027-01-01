using System.Collections.Generic;
using System.Windows.Forms;
using System.Data;
using System;

namespace ChMME.UserControls.ControlBO
{
    class DesignList : List<DesignItem>
    {
        #region Members
        private DataTable _DesignTable;
        private bool _RenderWithStitchCount;
        private DesignList _DesignList;
        private string[] _DesignNames = { "Front", "Back", "Daman", "Gala", "Dopatta" };
        #endregion

        #region Properties
        public DataTable DesignTable
        {
            get { return _DesignTable; }
            set { _DesignTable = value; }
        }

        public DesignList()
        { }
        #endregion

        public DesignList(bool renderWithStitchCount)
        {
            object val;

            _DesignTable = new DataTable();
            _DesignTable.Columns.Add("DesignName", typeof(string));
            _RenderWithStitchCount = renderWithStitchCount;

            if (renderWithStitchCount)
            {
                _DesignTable.Columns.Add("DesignStitch", typeof(int));
                val = "0";
            }
            else
            {
                _DesignTable.Columns.Add("SelectedDesign", typeof(RadioButton));
                val = "true";
            }

            foreach (string design in _DesignNames)
            {
                _DesignTable.Rows.Add(design, val);
            }

            _DesignTable.Columns["DesignName"].ReadOnly = true;
        }

        public string this[string itemName]
        {
            get
            {
                string ret = string.Empty;

                // by default get stitch count
                bool isGetStitch = (itemName.Split('|').Length == 1) ? true : false;


                foreach (DesignItem item in this)
                {
                    if (item.DesignName.ToLower().CompareTo(itemName.ToLower()) == 0)
                    {
                        if (isGetStitch)
                            ret = item.DesignStitch.ToString();
                        else
                            ret = item.IsDesignChecked.ToString();
                        break;
                    }
                }

                return ret;
            }
        }

        #region Methods
        public int GetTotalStitch(out int designCount)
        {
            int totalStitch = 0;
            int stitchCount = 0;
            designCount = 0;

            foreach (string design in _DesignNames)
            {
                stitchCount = Convert.ToInt32(this[design]);

                if (stitchCount > 0)
                    designCount++;

                totalStitch += stitchCount;
            }

            return totalStitch;
        }

        public DesignList SetDesignList(DataGridView grdDesign)
        {
            DesignItem listItem;
            _DesignList = new DesignList();

            foreach (DataGridViewRow row in grdDesign.Rows)
            {
                listItem = new DesignItem();

                listItem.DesignName = Convert.ToString(row.Cells["DesignName"].Value);

                if (_RenderWithStitchCount)
                {
                    row.Cells["DesignStitch"].Value = (string.IsNullOrEmpty(row.Cells["DesignStitch"].Value.ToString())) ? 0 : row.Cells["DesignStitch"].Value;
                    listItem.DesignStitch = Convert.ToInt32(row.Cells["DesignStitch"].Value);
                }
                else
                {
                    row.Cells["SelectedDesign"].Value = (row.Cells["SelectedDesign"].Value == null) ? 0 : row.Cells["SelectedDesign"].Value;
                    listItem.IsDesignChecked = Convert.ToBoolean(row.Cells["SelectedDesign"].Value);
                }

                _DesignList.Add(listItem);
            }

            return _DesignList;
        }

        public DesignList BindDesignList(DataTable designs, bool renderWithStitchCount)
        {
            _DesignList = new DesignList();
            DesignItem listItem;

            foreach (DataRow row in designs.Rows)
            {
                listItem = new DesignItem();

                listItem.DesignName = Convert.ToString(row["DesignName"]);

                if (renderWithStitchCount)
                    listItem.DesignStitch = Convert.ToInt32(row["DesignStitch"]);
                else
                    listItem.IsDesignChecked = Convert.ToBoolean(row["SelectedDesign"]);

                _DesignList.Add(listItem);
            }

            return _DesignList;
        }
        #endregion
    }
}
