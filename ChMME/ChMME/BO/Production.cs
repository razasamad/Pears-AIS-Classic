using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Production
    {
        private long _pkProductionId;
        private int _fkOperatorId;
        private int _fkHelperId;
        private DateTime _Date;
        private bool _Shift;
        private int _FkBillingId;
        private string _DesignName;
        private string _FabricName;
        private string _ColorCode;
        private string _Description;
        private string _Zari;
        private string _Sequence;
        private int _NumberOfRounds;
        private long _DesignStitch;
        private long _PreviousStitch;
        private long _CurrentStitch;
        private long _TotalStitch;
        private string _HeadOff;
        private int _Suits;
        private decimal _TotalYard;
        private decimal _StitchYard;
        private decimal _TotalAmount;

        public long PkProductionId
        {
            get { return _pkProductionId; }
            set { _pkProductionId = value; }
        }
        public int FkOperatorId
        {
            get { return _fkOperatorId; }
            set { _fkOperatorId = value; }
        }

        public int FkHelperId
        {
            get { return _fkHelperId; }
            set { _fkHelperId = value; }
        }

        public DateTime Date
        {
            get { return _Date; }
            set { _Date = value; }
        }

        public bool Shift
        {
            get { return _Shift; }
            set { _Shift = value; }
        }

        public int FkBillingId
        {
            get { return _FkBillingId; }
            set { _FkBillingId = value; }
        }

        public string DesignName
        {
            get { return _DesignName; }
            set { _DesignName = value; }
        }

        public string FabricName
        {
            get { return _FabricName; }
            set { _FabricName = value; }
        }

        public string ColorCode
        {
            get { return _ColorCode; }
            set { _ColorCode = value; }
        }

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        public string Zari
        {
            get { return _Zari; }
            set { _Zari = value; }
        }

        public string Sequence
        {
            get { return _Sequence; }
            set { _Sequence = value; }
        }

        public int NumberOfRounds
        {
            get { return _NumberOfRounds; }
            set { _NumberOfRounds = value; }
        }

        public long DesignStitch
        {
            get { return _DesignStitch; }
            set { _DesignStitch = value; }
        }

        public long PreviousStitch
        {
            get { return _PreviousStitch; }
            set { _PreviousStitch = value; }
        }

        public long CurrentStitch
        {
            get { return _CurrentStitch; }
            set { _CurrentStitch = value; }
        }

        public long TotalStitch
        {
            get { return _TotalStitch; }
            set { _TotalStitch = value; }
        }

        public string HeadOff
        {
            get { return _HeadOff; }
            set { _HeadOff = value; }
        }

        public int Suits
        {
            get { return _Suits; }
            set { _Suits = value; }
        }

        public decimal TotalYard
        {
            get { return _TotalYard; }
            set { _TotalYard = value; }
        }

        public decimal StitchYard
        {
            get { return _StitchYard; }
            set { _StitchYard = value; }
        }

        public decimal TotalAmount
        {
            get { return _TotalAmount; }
            set { _TotalAmount = value; }
        }
    }
}
