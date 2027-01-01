using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Text;
using System.Xml.Linq;

namespace ChMME.BO
{
    class PaidSalarySheetPrint
    {
        #region Member Variables
        DateTime _SalaryPaymentDate;
        public DateTime SalaryPaymentDate
        {
            get { return _SalaryPaymentDate; }
            set { _SalaryPaymentDate = value; }
        }

        DateTime _SalaryOfMonth;
        public DateTime SalaryOfMonth
        {
            get { return _SalaryOfMonth; }
            set { _SalaryOfMonth = value; }
        }

        string _EmployeeName;
        public string EmployeeName
        {
            get { return _EmployeeName; }
            set { _EmployeeName = value; }
        }

        decimal _TotalSalary;
        public decimal TotalSalary
        {
            get { return _TotalSalary; }
            set { _TotalSalary = value; }
        }

        decimal _PaidSalary;
        public decimal PaidSalary
        {
            get { return _PaidSalary; }
            set { _PaidSalary = value; }
        }

        decimal _BalanceSalary;
        public decimal BalanceSalary
        {
            get { return _BalanceSalary; }
            set { _BalanceSalary = value; }
        }
        #endregion
    }
}
