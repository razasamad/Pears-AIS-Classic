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
            //reportViewer.Refresh();
            //reportViewer.RefreshReport();
        }
    }
}
