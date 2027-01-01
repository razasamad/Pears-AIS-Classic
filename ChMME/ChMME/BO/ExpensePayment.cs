using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class ExpensePayment
    {
        int _PkExpensePaymentID;
        public int PkExpensePaymentID
        {
            get { return _PkExpensePaymentID; }
            set { _PkExpensePaymentID = value; }
        }

        string _ExpensePaymentName;
        public string ExpensePaymentName
        {
            get { return _ExpensePaymentName; }
            set { _ExpensePaymentName = value; }
        }

        double _ExpensePaidAmount;
        public double ExpensePaidAmount
        {
            get { return _ExpensePaidAmount; }
            set { _ExpensePaidAmount = value; }
        }

        DateTime _ExpensePaymentDate;
        public DateTime ExpensePaymentDate
        {
            get { return _ExpensePaymentDate; }
            set { _ExpensePaymentDate = value; }
        }
    }
}
