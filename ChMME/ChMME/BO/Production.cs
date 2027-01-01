using System;
using System.Xml.Linq;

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

        int _FkPartyDesignID;
        public int FkPartyDesignID
        {
            get { return _FkPartyDesignID; }
            set { _FkPartyDesignID = value; }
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

        int _FkMergedProductionID;
        public int FkMergedProductionID
        {
            get { return _FkMergedProductionID; }
            set { _FkMergedProductionID = value; }
        }

        int _MergedProductionNumber;
        public int MergedProductionNumber
        {
            get { return _MergedProductionNumber; }
            set { _MergedProductionNumber = value; }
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

        /* xml */
        /// <summary>
        /// Return a Production XML, but params must be passed in similar order
        /// </summary>
        /// <param name="paramList">
        /// ProductionID, OperatorID, HelperID, OrderID, PartyDesignID, MergedProductionID,
        /// ProductionDate, ProductionNumber, Shift
        /// StitchPerYard, CurrentStitch, PreviousStitch, TotalStitch,
        /// MachineNumber, HeadOff, CompletedNumberOfRounds, TotalYardsPrint,
        /// SequenceQty, ZariQty,
        /// Front, Back, Daman, Gala, Dopatta,
        /// ColorShades in Sequence
        /// ShadeQty in Sequence
        /// <br/>
        /// ConsumedThreadCost
        /// ConsumedZariCost
        /// ConsumedSequenceCost
        /// ConsumedThreadQty
        /// ConsumedZariQty
        /// ConsumedSequenceQty
        /// </param>
        /// <returns>XML String</returns>
        public static string GetProductionXml(params object[] paramList)
        {
            XElement production = new XElement("Production",
                                    new XElement("ProductionID", paramList[0]),
                                    new XElement("OperatorID", paramList[1]),
                                    new XElement("HelperID", paramList[2]),
                                    new XElement("OrderID", paramList[3]),
                                    new XElement("PartyDesignID", paramList[4]),
                                    new XElement("MergedProductionID", paramList[5]),

                                    new XElement("ProductionDate", paramList[6]),
                                    new XElement("ProductionNumber", paramList[7]),
                                    new XElement("Shift", paramList[8]),

                                    new XElement("StitchPerYard", paramList[9]),
                                    new XElement("CurrentStitch", paramList[10]),
                                    new XElement("PreviousStitch", paramList[11]),

                                    new XElement("MachineNumber", paramList[12]),
                                    new XElement("HeadOff", paramList[13]),
                                    new XElement("CompletedNumberOfRounds", paramList[14]),
                                    new XElement("TotalYardsPrint", paramList[15]),

                                    new XElement("SequenceQty", paramList[16]),
                                    new XElement("ZariQty", paramList[17]),

                                    new XElement("Front", paramList[18]),
                                    new XElement("Back", paramList[19]),
                                    new XElement("Daman", paramList[20]),
                                    new XElement("Gala", paramList[21]),
                                    new XElement("Dopatta", paramList[22]),

                                    new XElement("FrontRound", paramList[23]),
                                    new XElement("BackRound", paramList[24]),
                                    new XElement("DamanRound", paramList[25]),
                                    new XElement("GalaRound", paramList[26]),
                                    new XElement("DopattaRound", paramList[27]),

                                    new XElement("ColorShade1", paramList[28]),
                                    new XElement("ColorShade2", paramList[29]),
                                    new XElement("ColorShade3", paramList[30]),
                                    new XElement("ColorShade4", paramList[31]),
                                    new XElement("ColorShade5", paramList[32]),

                                    new XElement("Shade1Qty", paramList[33]),
                                    new XElement("Shade2Qty", paramList[34]),
                                    new XElement("Shade3Qty", paramList[35]),
                                    new XElement("Shade4Qty", paramList[36]),
                                    new XElement("Shade5Qty", paramList[37]),

                                    new XElement("Cost",
                                            new XElement("PurchasePriceID", paramList[38]),
                                            new XElement("ConsumedThreadCost", paramList[39]),
                                            new XElement("ConsumedZariCost", paramList[40]),
                                            new XElement("ConsumedSequenceCost", paramList[41]),
                                            new XElement("ConsumedThreadQty", paramList[42]),
                                            new XElement("ConsumedZariQty", paramList[43]),
                                            new XElement("ConsumedSequenceQty", paramList[44])
                                        )
                                    );

            return production.ToString(SaveOptions.DisableFormatting);
        }


        /// <summary>
        /// Return a Purchase Price XML, but params must be passed in similar order
        /// </summary>
        /// <param name="paramList">ThreadPrice, ZariPrice, SequencePrice, Date</param>
        /// <returns>XML String</returns>
        public static string GetPurchasePriceXml(params object[] paramList)
        {
            XElement purchasePrice = new XElement("PurchasePrice",
                                    new XAttribute("ThreadPrice", paramList[0]),
                                    new XAttribute("ZariPrice", paramList[1]),
                                    new XAttribute("SequencePrice", paramList[2]),
                                    new XAttribute("Date", paramList[3])
                                    );

            return purchasePrice.ToString(SaveOptions.DisableFormatting);
        }
    }
}
