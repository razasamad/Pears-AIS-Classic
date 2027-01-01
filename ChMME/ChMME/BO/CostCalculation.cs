using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class CostCalculation
    {
        int _PkProductionID;
        public int PkProductionID
        {
            get { return _PkProductionID; }
            set { _PkProductionID = value; }
        }

        double _ConeConsumptionCost;
        public double ConeConsumptionCost
        {
            get { return _ConeConsumptionCost; }
            set { _ConeConsumptionCost = value; }
        }

        double _ZariConsumptionCost;
        public double ZariConsumptionCost
        {
            get { return _ZariConsumptionCost; }
            set { _ZariConsumptionCost = value; }
        }

        double _SequenceConsumptionCost;
        public double SequenceConsumptionCost
        {
            get { return _SequenceConsumptionCost; }
            set { _SequenceConsumptionCost = value; }
        }

        double _ConePurchasePrice;
        public double ConePurchasePrice
        {
            get { return _ConePurchasePrice; }
            set { _ConePurchasePrice = value; }
        }

        double _ZariPurchasePrice;
        public double ZariPurchasePrice
        {
            get { return _ZariPurchasePrice; }
            set { _ZariPurchasePrice = value; }
        }

        double _SequncePurchasePrice;
        public double SequncePurchasePrice
        {
            get { return _SequncePurchasePrice; }
            set { _SequncePurchasePrice = value; }
        }

        double _TotalConsumedCone;
        public double TotalConsumedCone
        {
            get { return _TotalConsumedCone; }
            set { _TotalConsumedCone = value; }
        }
    }
}
