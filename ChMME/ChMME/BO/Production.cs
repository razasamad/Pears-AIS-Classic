using System;

namespace ChMME.BO
{
    class Production
    {
        private long _PkProductionId;
        public long PkProductionId
        {
            get { return _PkProductionId; }
            set { _PkProductionId = value; }
        }

        private string _ProductionNumber;
        public string ProductionNumber
        {
            get { return _ProductionNumber; }
            set { _ProductionNumber = value; }
        }

        private int _FkOperatorId;
        public int FkOperatorId
        {
            get { return _FkOperatorId; }
            set { _FkOperatorId = value; }
        }

        private int _FkHelperId;
        public int FkHelperId
        {
            get { return _FkHelperId; }
            set { _FkHelperId = value; }
        }

        private DateTime _ProductionDate;
        public DateTime ProductionDate
        {
            get { return _ProductionDate; }
            set { _ProductionDate = value; }
        }

        private bool _Shift;
        public bool Shift
        {
            get { return _Shift; }
            set { _Shift = value; }
        }

        private int _FkBillingId;
        public int FkBillingId
        {
            get { return _FkBillingId; }
            set { _FkBillingId = value; }
        }

        private double _CostPerCone;
        public double CostPerCone
        {
            get { return _CostPerCone; }
            set { _CostPerCone = value; }
        }

        private string _ColorCode;
        public string ColorCode
        {
            get { return _ColorCode; }
            set { _ColorCode = value; }
        }

        private string _Zari;
        public string Zari
        {
            get { return _Zari; }
            set { _Zari = value; }
        }

        private string _Sequence;
        public string Sequence
        {
            get { return _Sequence; }
            set { _Sequence = value; }
        }

        private double _NumberOfRounds;
        public double NumberOfRounds
        {
            get { return _NumberOfRounds; }
            set { _NumberOfRounds = value; }
        }

        private long _CurrentStitch;
        public long CurrentStitch
        {
            get { return _CurrentStitch; }
            set { _CurrentStitch = value; }
        }

        private string _HeadOff;
        public string HeadOff
        {
            get { return _HeadOff; }
            set { _HeadOff = value; }
        }

        private int _NumberOfSuits;
        public int NumberOfSuits
        {
            get { return _NumberOfSuits; }
            set { _NumberOfSuits = value; }
        }

        private double _TotalYard;
        public double TotalYard
        {
            get { return _TotalYard; }
            set { _TotalYard = value; }
        }

        private long _StitchPerYard;
        public long StitchPerYard
        {
            get { return _StitchPerYard; }
            set { _StitchPerYard = value; }
        }

        private string _MachineNumber;
        public string MachineNumber
        {
            get { return _MachineNumber; }
            set { _MachineNumber = value; }
        }

        private string _DesignDescription;
        public string DesignDescription
        {
            get { return _DesignDescription; }
            set { _DesignDescription = value; }
        }
    }
}
