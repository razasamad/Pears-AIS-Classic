using System;

namespace ChMME.BO
{
    class Production
    {
        int _PkProductionID;
        public int PkProductionID
        {
            get { return _PkProductionID; }
            set { _PkProductionID = value; }
        }

        int _FkOperatorID;
        public int FkOperatorID
        {
            get { return _FkOperatorID; }
            set { _FkOperatorID = value; }
        }

        int _FkHelperID;
        public int FkHelperID
        {
            get { return _FkHelperID; }
            set { _FkHelperID = value; }
        }

        int _FkOrderID;
        public int FkOrderID
        {
            get { return _FkOrderID; }
            set { _FkOrderID = value; }
        }

        DateTime _ProductionDate;
        public DateTime ProductionDate
        {
            get { return _ProductionDate; }
            set { _ProductionDate = value; }
        }

        bool _Shift;
        public bool Shift
        {
            get { return _Shift; }
            set { _Shift = value; }
        }

        string _ProductionNumber;
        public string ProductionNumber
        {
            get { return _ProductionNumber; }
            set { _ProductionNumber = value; }
        }

        int _FkExtensionOfProductionID;
        public int FkExtensionOfProductionID
        {
            get { return _FkExtensionOfProductionID; }
            set { _FkExtensionOfProductionID = value; }
        }

        int _ExtensionOfProductionNumber;
        public int ExtensionOfProductionNumber
        {
            get { return _ExtensionOfProductionNumber; }
            set { _ExtensionOfProductionNumber = value; }
        }

        string _DesignDescription;
        public string DesignDescription
        {
            get { return _DesignDescription; }
            set { _DesignDescription = value; }
        }

        int _CurrentStitch;
        public int CurrentStitch
        {
            get { return _CurrentStitch; }
            set { _CurrentStitch = value; }
        }

        int _CompletedNumberOfRounds;
        public int CompletedNumberOfRounds
        {
            get { return _CompletedNumberOfRounds; }
            set { _CompletedNumberOfRounds = value; }
        }

        decimal _TotalYardsPrint;
        public decimal TotalYardsPrint
        {
            get { return _TotalYardsPrint; }
            set { _TotalYardsPrint = value; }
        }

        int _HeadOff;
        public int HeadOff
        {
            get { return _HeadOff; }
            set { _HeadOff = value; }
        }

        string _MachineNumber;
        public string MachineNumber
        {
            get { return _MachineNumber; }
            set { _MachineNumber = value; }
        }

        int _NumberOfSuits;
        public int NumberOfSuits
        {
            get { return _NumberOfSuits; }
            set { _NumberOfSuits = value; }
        }

        int _SequenceQty;
        public int SequenceQty
        {
            get { return _SequenceQty; }
            set { _SequenceQty = value; }
        }

        decimal _ZariQty;
        public decimal ZariQty
        {
            get { return _ZariQty; }
            set { _ZariQty = value; }
        }

        int _TotalStitch;
        public int TotalStitch
        {
            get { return _TotalStitch; }
            set { _TotalStitch = value; }
        }

        int _PreviousStitch;
        public int PreviousStitch
        {
            get { return _PreviousStitch; }
            set { _PreviousStitch = value; }
        }

        int _StitchPerYard;
        public int StitchPerYard
        {
            get { return _StitchPerYard; }
            set { _StitchPerYard = value; }
        }

        ColorShade _ColorShades;
        public ColorShade ColorShades
        {
            get { return _ColorShades; }
            set { _ColorShades = value; }
        }
    }
}
