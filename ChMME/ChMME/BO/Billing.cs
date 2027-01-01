using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Billing
    {
        private int _PkBillingId;

        public int PkBillingId
        {
            get { return _PkBillingId; }
            set { _PkBillingId = value; }
        }
        private string _BillNumber;

        public string BillNumber
        {
            get { return _BillNumber; }
            set { _BillNumber = value; }
        }
        private string _PartyName;

        public string PartyName
        {
            get { return _PartyName; }
            set { _PartyName = value; }
        }
        private string _DesignName;

        public string DesignName
        {
            get { return _DesignName; }
            set { _DesignName = value; }
        }
        private string _DesignColor;

        public string DesignColor
        {
            get { return _DesignColor; }
            set { _DesignColor = value; }
        }
        private string _DesignDescription;

        public string DesignDescription
        {
            get { return _DesignDescription; }
            set { _DesignDescription = value; }
        }
        private long _StitchQuantity;

        public long StitchQuantity
        {
            get { return _StitchQuantity; }
            set { _StitchQuantity = value; }
        }
        private double _FabricLength;

        public double FabricLength
        {
            get { return _FabricLength; }
            set { _FabricLength = value; }
        }
        private DateTime _BillingDate;

        public DateTime BillingDate
        {
            get { return _BillingDate; }
            set { _BillingDate = value; }
        }
        private double _CostPerThousandStitches;

        public double CostPerThousandStitches
        {
            get { return _CostPerThousandStitches; }
            set { _CostPerThousandStitches = value; }
        }
        private double _CostPerYard;

        public double CostPerYard
        {
            get { return _CostPerYard; }
            set { _CostPerYard = value; }
        }
        private double _CostPerRound;

        public double CostPerRound
        {
            get { return _CostPerRound; }
            set { _CostPerRound = value; }
        }
        private double _TotalCost;

        public double TotalCost
        {
            get { return _TotalCost; }
            set { _TotalCost = value; }
        }
        private string _DesignNumber;

        public string DesignNumber
        {
            get { return _DesignNumber; }
            set { _DesignNumber = value; }
        }
        private double _TotalRounds;

        public double TotalRounds
        {
            get { return _TotalRounds; }
            set { _TotalRounds = value; }
        }
        private string _FabricName;

        public string FabricName
        {
            get { return _FabricName; }
            set { _FabricName = value; }
        }
    }
}
