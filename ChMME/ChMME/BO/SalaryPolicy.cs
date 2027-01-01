using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Text;
using System.Xml.Linq;

namespace ChMME.BO
{
    class SalaryPolicy
    {
        #region Member Variables
        string _PolicyNumber;
        public string PolicyNumber
        {
            get { return _PolicyNumber; }
            set { _PolicyNumber = value; }
        }

        DateTime _EffectiveFrom;
        public DateTime EffectiveFrom
        {
            get { return _EffectiveFrom; }
            set { _EffectiveFrom = value; }
        }
        
        DateTime _EffectiveTo;
        public DateTime EffectiveTo
        {
            get { return _EffectiveTo; }
            set { _EffectiveTo = value; }
        }

        bool _IsImplemented;
        public bool IsImplemented
        {
            get { return _IsImplemented; }
            set { _IsImplemented = value; }
        }

        int _PkSalaryPolicy;
        public int PkSalaryPolicy
        {
            get { return _PkSalaryPolicy; }
            set { _PkSalaryPolicy = value; }
        }

        List<SalaryPolicyLine> _SalaryPolicyLine;
        public List<SalaryPolicyLine> SalaryPolicyLine
        {
            get { return _SalaryPolicyLine; }
            set { _SalaryPolicyLine = value; }
        }
        #endregion
    }
}
