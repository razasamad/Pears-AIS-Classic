using System.Text;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.Drawing.Printing;
using System.Text;
using System;
using System.Security.Cryptography;

namespace ChMME
{
    abstract class HelperFunction
    {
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
    }
}
