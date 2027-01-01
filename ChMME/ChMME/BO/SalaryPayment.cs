using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class SalaryPayment
    {
        int _PkSalaryPaymentID;
        public int PkSalaryPaymentID
        {
            get { return _PkSalaryPaymentID; }
            set { _PkSalaryPaymentID = value; }
        }

        int _FkEmployeeID;
        public int FkEmployeeID
        {
            get { return _FkEmployeeID; }
            set { _FkEmployeeID = value; }
        }

        double _PaidSalaryAmount;
        public double PaidSalaryAmount
        {
            get { return _PaidSalaryAmount; }
            set { _PaidSalaryAmount = value; }
        }

        int _FkSalaryPaymentPolicyID;
        public int FkSalaryPaymentPolicyID
        {
            get { return _FkSalaryPaymentPolicyID; }
            set { _FkSalaryPaymentPolicyID = value; }
        }

        double _TotalBalance;
        public double TotalBalance
        {
            get { return _TotalBalance; }
            set { _TotalBalance = value; }
        }

        DateTime _SalaryOfMonth;
        public DateTime SalaryOfMonth
        {
            get { return _SalaryOfMonth; }
            set { _SalaryOfMonth = value; }
        }

        DateTime _SalaryPaymentDate;
        public DateTime SalaryPaymentDate
        {
            get { return _SalaryPaymentDate; }
            set { _SalaryPaymentDate = value; }
        }

        string _EmployeeName;
        public string EmployeeName
        {
            get { return _EmployeeName; }
            set { _EmployeeName = value; }
        }
    }
}
