using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Billing
    {
        private int _pkBillingId;

        public int PkBillingId
        {
            get { return _pkBillingId; }
            set { _pkBillingId = value; }
        }
        private string _BillCode;

        public string BillCode
        {
            get { return _BillCode; }
            set { _BillCode = value; }
        }
        private string _InvoiceTo;

        public string InvoiceTo
        {
            get { return _InvoiceTo; }
            set { _InvoiceTo = value; }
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
        private decimal _FabricLength;

        public decimal FabricLength
        {
            get { return _FabricLength; }
            set { _FabricLength = value; }
        }
        private decimal _CostPerXYZstitches;

        public decimal CostPerXYZstitches
        {
            get { return _CostPerXYZstitches; }
            set { _CostPerXYZstitches = value; }
        }
        private decimal _XYZ;

        public decimal XYZ
        {
            get { return _XYZ; }
            set { _XYZ = value; }
        }
        private DateTime _BillingDate;

        public DateTime BillingDate
        {
            get { return _BillingDate; }
            set { _BillingDate = value; }
        }

        private double _TotalAmount;

        public double TotalAmount
        {
            get { return _TotalAmount; }
            set { _TotalAmount = value; }
        }

        private double _CostPerRound;

        public double CostPerRound
        {
            get { return _CostPerRound; }
            set { _CostPerRound = value; }
        }

        private double _CostPerYard;

        public double CostPerYard
        {
            get { return _CostPerYard; }
            set { _CostPerYard = value; }
        }
    }
}
