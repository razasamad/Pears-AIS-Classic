using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WinFrm = System.Windows.Forms;
using ChMME.UserControls;

namespace ChMME
{
    public partial class Form : WinFrm.Form
    {
        internal HelperFunction helpHandler = new HelperFunction();
        protected ucTopControlsStrip _ucControlStrip;

        protected virtual void AddRecord()
        {

        }

        protected virtual void SaveRecord()
        {

        }

        protected virtual void SearchRecord()
        {

        }

        protected virtual void SyncRecord()
        {

        }
    }
}
