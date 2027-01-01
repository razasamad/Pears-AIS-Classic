using System.Data;
using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class ColorShade
    {
        String[] _ShadeName = new String[5];
        public String[] ShadeName
        {
            get { return _ShadeName; }
            set { _ShadeName = value; }
        }

        String[] _ShadeNameQty = new String[5];
        public String[] ShadeNameQty
        {
            get { return _ShadeNameQty; }
            set { _ShadeNameQty = value; }
        }

        #region Methods
        public ColorShade SetColorShades(DataGridView grdShades)
        {
            ColorShade list = new ColorShade();
            int index = 0;

            foreach (DataGridViewRow row in grdShades.Rows)
            {
                list.ShadeName[index] = Convert.ToString(row.Cells["ShadeNameColumn"].Value);
                list.ShadeNameQty[index] = Convert.ToString(row.Cells["ShadeQtyColumn"].Value);

                index++;
            }

            return list;
        }

        public DataTable GetColorShades(ColorShade shades)
        {
            DataTable list = new DataTable();
            int index = 0;

            foreach (string record in shades.ShadeName)
            {
                list.Rows.Add(record, shades.ShadeNameQty[index++]);
            }

            return list;
        }
        #endregion
    }
}
