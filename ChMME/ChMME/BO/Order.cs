using System;
using System.Collections.Generic;
using System.Xml.Linq;
using ChMME.UserControls.ControlBO;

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

        DesignList designList;
        public DesignList DesignList
        {
            get { return designList; }
            set { designList = value; }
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

        int _DopattaStitch;
        public int DopattaStitch
        {
            get { return _DopattaStitch; }
            set { _DopattaStitch = value; }
        }

        int _FrontStitch;
        public int FrontStitch
        {
            get { return _FrontStitch; }
            set { _FrontStitch = value; }
        }

        int _BackStitch;
        public int BackStitch
        {
            get { return _BackStitch; }
            set { _BackStitch = value; }
        }

        int _DamanStitch;
        public int DamanStitch
        {
            get { return _DamanStitch; }
            set { _DamanStitch = value; }
        }

        int _GalaStitch;
        public int GalaStitch
        {
            get { return _GalaStitch; }
            set { _GalaStitch = value; }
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

        /* xml */
        /// <summary>
        /// Return an Order XML, but params must be passed in similar order
        /// </summary>
        /// <param name="paramList">OrderNumber, FabricColorQty, FabricLength, CostPerYard, OrderCost, OrderDate, TotalRounds, FrontStitch, 
        /// BackStitch, DamanStitch, GalaStitch, DopattaStitch</param>
        /// <returns>XML String</returns>
        public static string GetXmlOrder(params object[] paramList){

            XElement order = new XElement("Order",
                                new XAttribute("OrderNumber", paramList[0]),
                                new XAttribute("PartyDesignID", ""),
                                new XAttribute("FabricColorQty", paramList[1]),
                                new XAttribute("FabricLength", paramList[2]),
                                new XAttribute("CostPerYard", paramList[3]),
                                new XAttribute("CostPerRound", paramList[4]),
                                new XAttribute("OrderCost", paramList[5]),
                                new XAttribute("FabricID", ""),
                                new XAttribute("OrderDate", paramList[6]),                                
                                new XAttribute("TotalRounds", paramList[7]),
                                new XAttribute("FrontStitch", paramList[8]),
                                new XAttribute("BackStitch", paramList[9]),
                                new XAttribute("DamanStitch", paramList[10]),
                                new XAttribute("GalaStitch", paramList[11]),
                                new XAttribute("DopattaStitch", paramList[12]));

            return order.ToString(SaveOptions.DisableFormatting);
        }
    }
}
