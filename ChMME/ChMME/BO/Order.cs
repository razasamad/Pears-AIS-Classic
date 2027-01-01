using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Order
    {
        int _PkOrderID;
        public int PkOrderID
        {
            get { return _PkOrderID; }
            set { _PkOrderID = value; }
        }

        string _OrderNumber;
        public string OrderNumber
        {
            get { return _OrderNumber; }
            set { _OrderNumber = value; }
        }

        int _FkPartyID;
        public int FkPartyID
        {
            get { return _FkPartyID; }
            set { _FkPartyID = value; }
        }

        int _FkDesignID;
        public int FkDesignID
        {
            get { return _FkDesignID; }
            set { _FkDesignID = value; }
        }

        int _FabricColorQty;
        public int FabricColorQty
        {
            get { return _FabricColorQty; }
            set { _FabricColorQty = value; }
        }

        string _DesignDescription;
        public string DesignDescription
        {
            get { return _DesignDescription; }
            set { _DesignDescription = value; }
        }

        int _StitchQuantity;
        public int StitchQuantity
        {
            get { return _StitchQuantity; }
            set { _StitchQuantity = value; }
        }

        decimal _FabricLength;
        public decimal FabricLength
        {
            get { return _FabricLength; }
            set { _FabricLength = value; }
        }

        double _CostPerMStitches;
        public double CostPerMStitches
        {
            get { return _CostPerMStitches; }
            set { _CostPerMStitches = value; }
        }

        double _CostPerYard;
        public double CostPerYard
        {
            get { return _CostPerYard; }
            set { _CostPerYard = value; }
        }

        double _CostPerRound;
        public double CostPerRound
        {
            get { return _CostPerRound; }
            set { _CostPerRound = value; }
        }

        double _OrderCost;
        public double OrderCost
        {
            get { return _OrderCost; }
            set { _OrderCost = value; }
        }

        int _FkFabricID;
        public int FkFabricID
        {
            get { return _FkFabricID; }
            set { _FkFabricID = value; }
        }
                
        DateTime _OrderDate;
        public DateTime OrderDate
        {
            get { return _OrderDate; }
            set { _OrderDate = value; }
        }

        int _TotalRounds;
        public int TotalRounds
        {
            get { return _TotalRounds; }
            set { _TotalRounds = value; }
        }

        /* extra */

        string _FabricName;
        public string FabricName
        {
            get { return _FabricName; }
            set { _FabricName = value; }
        }

        string _DesignName;
        public string DesignName
        {
            get { return _DesignName; }
            set { _DesignName = value; }
        }

        string _DesignNumber;
        public string DesignNumber
        {
            get { return _DesignNumber; }
            set { _DesignNumber = value; }
        }

        string _PartyName;
        public string PartyName
        {
            get { return _PartyName; }
            set { _PartyName = value; }
        }
    }
}
