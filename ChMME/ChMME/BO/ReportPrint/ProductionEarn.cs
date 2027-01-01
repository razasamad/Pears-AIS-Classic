using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO.ReportPrint
{
    class ProductionEarn
    {
        private double _ProductionCost;
        public double ProductionCost
        {
            get { return _ProductionCost; }
            set { _ProductionCost = value; }
        }

        private double _ProductionEarned;
        public double ProductionEarned
        {
            get { return _ProductionEarned; }
            set { _ProductionEarned = value; }
        }

        private double _NetEarning;
        public double NetEarning
        {
            get { return _NetEarning; }
            set { _NetEarning = value; }
        }

        private DateTime _ProductionDate;
        public DateTime ProductionDate
        {
            get { return _ProductionDate; }
            set { _ProductionDate = value; }
        }

        private string _ProductionNumber;
        public string ProductionNumber
        {
            get { return _ProductionNumber; }
            set { _ProductionNumber = value; }
        }
    }
}
