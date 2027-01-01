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
        //DataColumn _ShadeNameColumn = new DataColumn("ShadeNameColumn");
        //public DataColumn ShadeNameColumn
        //{
        //    get { return _ShadeNameColumn; }
        //    set { _ShadeNameColumn = value; }
        //}

        //DataColumn _ShadeNameQtyColumn = new DataColumn("ShadeNameQtyColumn");
        //public DataColumn ShadeNameQtyColumn
        //{
        //    get { return _ShadeNameQtyColumn; }
        //    set { _ShadeNameQtyColumn = value; }
        //}

        string _ShadeNameColumn;
        public string ShadeNameColumn
        {
            get { return _ShadeNameColumn; }
            set { _ShadeNameColumn = value; }
        }

        string _ShadeNameQtyColumn;
        public string ShadeNameQtyColumn
        {
            get { return _ShadeNameQtyColumn; }
            set { _ShadeNameQtyColumn = value; }
        }

        String[] _ShadeName = new String[5];
        public String[] ShadeName
        {
            get { return _ShadeName; }
            set { _ShadeName = value; }
        }

        Decimal[] _ShadeNameQty = new Decimal[5];
        public Decimal[] ShadeNameQty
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
                string name = Convert.ToString(row.Cells["ShadeNameColumn"].Value);
                list.ShadeName[index] = string.IsNullOrEmpty(name) ? "-" : name;

                if (!String.IsNullOrEmpty(row.Cells["ShadeQtyColumn"].Value.ToString()))
                    list.ShadeNameQty[index] = Convert.ToDecimal(row.Cells["ShadeQtyColumn"].Value);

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

        public static DataTable GetColorShades(DataRowView fromProduction)
        {
            DataTable list = new DataTable();
            list.Columns.AddRange(new DataColumn[] {
                                        new DataColumn() { ColumnName = "ShadeNameColumn" },
                                        new DataColumn() { ColumnName = "ShadeNameQtyColumn" }});

            int index = 0;
            List<string> shadeName = new List<string>(), shadeQty = new List<string>();

            foreach (DataColumn col in fromProduction.DataView.Table.Columns)
            {
                if (col.ColumnName.StartsWith("Color"))
                    shadeName.Add(fromProduction[col.ColumnName].ToString());

                else if (col.ColumnName.StartsWith("Shade"))
                    shadeQty.Add(fromProduction[col.ColumnName].ToString());
            }

            foreach (string shade in shadeName)
            {
                list.Rows.Add(shade, shadeQty[index++]);
            }

            return list;
        }
        #endregion
    }
}
