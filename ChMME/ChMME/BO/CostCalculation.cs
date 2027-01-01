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

        double _ConsumedThreadCost;
        public double ConsumedThreadCost
        {
            get { return _ConsumedThreadCost; }
            set { _ConsumedThreadCost = value; }
        }

        double _ConsumedZariCost;
        public double ConsumedZariCost
        {
            get { return _ConsumedZariCost; }
            set { _ConsumedZariCost = value; }
        }

        double _ConsumedSequenceCost;
        public double ConsumedSequenceCost
        {
            get { return _ConsumedSequenceCost; }
            set { _ConsumedSequenceCost = value; }
        }

        double _ThreadPurchasePrice;
        public double ThreadPurchasePrice
        {
            get { return _ThreadPurchasePrice; }
            set { _ThreadPurchasePrice = value; }
        }

        double _ZariPurchasePrice;
        public double ZariPurchasePrice
        {
            get { return _ZariPurchasePrice; }
            set { _ZariPurchasePrice = value; }
        }

        double _SequencePurchasePrice;
        public double SequencePurchasePrice
        {
            get { return _SequencePurchasePrice; }
            set { _SequencePurchasePrice = value; }
        }

        int _ConsumedThreadCones;
        public int ConsumedThreadCones
        {
            get { return _ConsumedThreadCones; }
            set { _ConsumedThreadCones = value; }
        }

        int _ConsumedZariCones;
        public int ConsumedZariCones
        {
            get { return _ConsumedZariCones; }
            set { _ConsumedZariCones = value; }
        }

        int _ConsumedSequenceDiscs;
        public int ConsumedSequenceDiscs
        {
            get { return _ConsumedSequenceDiscs; }
            set { _ConsumedSequenceDiscs = value; }
        }
    }
}
