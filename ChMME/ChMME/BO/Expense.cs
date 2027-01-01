using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Expense
    {
        private decimal _Money;

        public decimal Money
        {
            get { return _Money; }
            set { _Money = value; }
        }
        private string _AccountOf;

        public string AccountOf
        {
            get { return _AccountOf; }
            set { _AccountOf = value; }
        }

        private DateTime _Date;

        public DateTime Date
        {
            get { return _Date; }
            set { _Date = value; }
        }
    }
}
