using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Reflection;
using System.Resources;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.UserControls;
using Microsoft.Reporting.WinForms;
using System.Drawing;

namespace ChMME
{
    class HelperFunction
    {
        #region Members
        private List<Control> _ControlList = new List<Control>();
        #endregion

        #region Properties
        public List<Control> ControlList
        {
            get { return _ControlList; }
            set { _ControlList = value; }
        }
        #endregion

        #region Static Methods
        public static string GetSHA1(string text)
        {
            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            byte[] message = UE.GetBytes(text);

            SHA1Managed hashString = new SHA1Managed();
            hashValue = hashString.ComputeHash(message);

            return Convert.ToBase64String(hashValue);
        }

        public static string GetMessageById(int messageId)
        {
            // 'ChMME' is the Application Name
            // 'Messages.resx' as 'Messages'
            // baseName = <ApplicationName>.<Messages>
            ResourceManager resourceManager = new ResourceManager("ChMME.Messages", Assembly.GetExecutingAssembly());
            return resourceManager.GetString(messageId.ToString());
        }

        public static void AdjustPrint(ReportViewer reportViewer)
        {
            if (reportViewer != null)
            {
                /* hundredths of Inches
                 * 1 inche = 100 units
                 * 1 unit = 0.01 inche */
                int PageWidth = 1169;
                int PageHeight = 827;

                PageSettings setting = new PageSettings();
                setting.Margins = new Margins(0, 0, 0, 0);
                setting.PaperSize = new PaperSize("A4", PageWidth, PageHeight);
                setting.PaperSize.RawKind = 9;

                reportViewer.SetPageSettings(setting);
            }
        }

        public static string SetDesignDescription(out int designCount, params RadioButton[] designDescList)
        {
            StringBuilder strb = new StringBuilder();
            designCount = 0;

            foreach (RadioButton item in designDescList)
            {
                if (item.Checked)
                {
                    strb.Append(item.Text);
                    strb.Append("|");
                    designCount++;
                }
            }

            if (!string.IsNullOrEmpty(strb.ToString()))
            {
                strb = strb.Remove(strb.Length - 1, 1);
            }

            return strb.ToString();
        }

        public static string SetDesignDescription(out int designCount, params CheckBox[] designDescList)
        {
            StringBuilder strb = new StringBuilder();
            designCount = 0;

            foreach (CheckBox item in designDescList)
            {
                if (item.Checked)
                {
                    strb.Append(item.Text);
                    strb.Append("|");
                    designCount++;
                }
            }

            if (!string.IsNullOrEmpty(strb.ToString()))
            {
                strb = strb.Remove(strb.Length - 1, 1);
            }

            return strb.ToString();
        }

        public static void GetDesignDescription(string fromDB_DescList, params CheckBox[] designDescList)
        {
            //int index = 0;
            string[] checkList = fromDB_DescList.Split('|');

            foreach (CheckBox checkBx in designDescList)
            {
                checkBx.Checked = false;

                foreach (string mark in checkList)
                {
                    if (checkBx.Text == mark)
                    {
                        checkBx.Checked = true;
                        break;
                    }
                }
            }
        }

        public static void GetDesignDescription(string fromDB_DescList, params RadioButton[] designDescList)
        {
            //int index = 0;
            string[] checkList = fromDB_DescList.Split('|');

            foreach (RadioButton checkBx in designDescList)
            {
                checkBx.Checked = false;

                foreach (string mark in checkList)
                {
                    if (checkBx.Text == mark)
                    {
                        checkBx.Checked = true;
                        break;
                    }
                }
            }
        }

        public static decimal GetUpto2Decimals(decimal number)
        {
            return Convert.ToDecimal(String.Format("{0:0.00}", number));
        }

        public static double GetUpto2Decimals(double number)
        {
            return Convert.ToDouble(String.Format("{0:0.00}", number));
        }

        public static double GetUpto2Decimals(string number)
        {
            double ret = Convert.ToDouble(number);
            return Convert.ToDouble(String.Format("{0:0.00}", ret));
        }

        public static double GetCostPerYard(int totalStitch, double rate)
        {
            return Convert.ToDouble((totalStitch / 1000) * rate) * 2.77;
        }

        public static void SetReportPrint(ReportViewer reportViewer, ReportDataSource sourceData, string reportName, params ReportParameter[] param)
        {
            if (reportName.Equals("rptInvoiceBill") && param == null)
            {
                MessageBox.Show("No record found.");

                return;
            }

            reportName = string.Format("ChMME.Reports.{0}.rdlc", reportName);

            //reset the report viewer
            reportViewer.Reset();

            //set processing to local mode
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.ReportPath = null;
            reportViewer.LocalReport.ReportEmbeddedResource = reportName;

            reportViewer.LocalReport.SetParameters(param);
            reportViewer.LocalReport.DataSources.Add(sourceData);

            reportViewer.RefreshReport();
        }

        public static void SetSearchControlColor(params Control[] searchBindedControl)
        {
            foreach (Control ctrl in searchBindedControl)
            {
                ctrl.BackColor = Color.FromArgb(218, 228, 236);
                ctrl.ForeColor = Color.FromArgb(16, 78, 94);
                ctrl.Font = new Font(new FontFamily(System.Drawing.Text.GenericFontFamilies.SansSerif), ctrl.Font.Size, FontStyle.Bold);
            }
        }
        #endregion

        #region Class Methods
        /// <summary>
        /// Clear registered controls' value
        /// </summary>
        public void ClearControls()
        {
            foreach (Control c in _ControlList)
            {
                try
                {
                    switch (c.GetType().Name)
                    {
                        case "TextBox":
                            c.Text = string.Empty;
                            break;
                        case "ComboBox":
                            ComboBox cmb = (c as ComboBox);
                            if (cmb.Items.Count > 0)
                                (cmb).SelectedIndex = 0;
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception excep)
                {
                    MessageBox.Show(excep.Message);
                }
            }
        }

        public void RegisterControls(Control panelControl)
        {
            foreach (Control ctrl in panelControl.Controls)
            {
                try
                {
                    switch (ctrl.GetType().Name)
                    {
                        case "TextBox":
                            ControlList.Add(ctrl);
                            break;
                        case "ComboBox":
                            ControlList.Add(ctrl);
                            break;
                        case "Label":
                            ctrl.ForeColor = Color.DimGray;
                            break;
                        default:
                            break;
                    }
                }
                catch (Exception excep)
                {
                    MessageBox.Show(excep.Message);
                }
            }
        }

        public void TrimAllText()
        {
            foreach (Control c in _ControlList)
            {
                try
                {
                    c.Text = c.Text.Trim();
                }
                catch (Exception excep)
                {
                    MessageBox.Show(excep.Message);
                }
            }
        }
        #endregion

        /* Business Calculations */
        #region Business Calculations
        public static DataTable ShowOrderGrid(ucSelectionGrid ucPartyDesign, ucSelectionGrid ucOrderStitch)
        {
            DataTable table = new DataTable();

            if (ucPartyDesign.DataSource.Rows.Count > 0)
            {
                table = OrderBusiness.GetOrder(PartyDesignID: ucPartyDesign.SelectedKeyID);
                int[] stitchColumn = new int[6];
                int count = 0;

                // get required column list
                foreach (DataColumn col in table.Columns)
                {
                    if (col.ColumnName.ToLower().EndsWith("stitch") || col.ColumnName.ToLower().StartsWith("stitch"))
                    {
                        stitchColumn[count] = table.Columns.IndexOf(col.ColumnName);

                        table.Columns[stitchColumn[count]].ColumnName =
                            (table.Columns[stitchColumn[count]].ColumnName == "StitchQuantity") ?
                            "StitchQuantity" :
                            col.ColumnName.Replace("Stitch", string.Empty);

                        count++;
                    }
                }
                int index = table.Columns.Count;
                // remove non-required columns
                for (count = index - 1; count < index && count >= 0; count--)
                {
                    if (!table.Columns[count].ColumnName.ToLower().StartsWith("pk") && Array.BinarySearch(stitchColumn, count) < 0)
                        table.Columns.RemoveAt(count);

                    index = table.Columns.Count;
                }
            }

            return table;
        }
        #endregion
    }
}
