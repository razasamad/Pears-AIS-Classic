using System;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class Invoice
    {
        int _PkInvoiceID;
        public int PkInvoiceID
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }

        string _InvoiceNumber;
        public string InvoiceNumber
        {
            get { return _InvoiceNumber; }
            set { _InvoiceNumber = value; }
        }

        DateTime _InvoiceDate;
        public DateTime InvoiceDate
        {
            get { return _InvoiceDate; }
            set { _InvoiceDate = value; }
        }

        double _InvoiceAmount;
        public double InvoiceAmount
        {
            get { return _InvoiceAmount; }
            set { _InvoiceAmount = value; }
        }
        
        int _FkPartyDesignID;
        public int FkPartyDesignID
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _BackDeliveredYards;
        public int BackDeliveredYards
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _DamanDeliveredYards;
        public int DamanDeliveredYards
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _GalaDeliveredYards;
        public int GalaDeliveredYards
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _DopattaDeliveredYards;
        public int DopattaDeliveredYards
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _FrontDeliveredYards;
        public int FrontDeliveredYards
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _BackDeliveryCost;
        public int BackDeliveryCost
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _DamanDeliveredCost;
        public int DamanDeliveredCost
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _GalaDeliveredCost;
        public int GalaDeliveredCost
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _DopattaDeliveredCost;
        public int DopattaDeliveredCost
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }
        
        int _FrontDeliveredCost;
        public int FrontDeliveredCost
        {
            get { return _FrontDeliveredCost; }
            set { _FrontDeliveredCost = value; }
        }

        /* xml */
        /// <summary>
        /// Return an Invoice XML, but params must be passed in similar order
        /// </summary>
        /// <param name="paramList">InvoiceNumber, InvoiceDate, InvoiceAmount, FkPartyDesignID, BackDeliveredYards, BackDeliveryCost, DamanDeliveredCost, DamanDeliveredYards, 
        /// DopattaDeliveredCost, DopattaDeliveredYards, FrontDeliveredCost, FrontDeliveredYards, GalaDeliveredCost, GalaDeliveredYards</param>
        /// <returns>XML String</returns>
        public static string GetXmlInvoice(params object[] paramList)
        {
            XElement invoice = new XElement("Invoice",
                                new XAttribute("InvoiceNumber", paramList[0]),
                                new XAttribute("InvoiceDate", paramList[1]),
                                new XAttribute("InvoiceAmount", paramList[2]),
                                new XAttribute("FkPartyDesignID", paramList[3]),

                                new XAttribute("BackDeliveredYards", paramList[4]),
                                new XAttribute("BackDeliveredCost", paramList[5]),
                                new XAttribute("DamanDeliveredCost", paramList[6]),
                                new XAttribute("DamanDeliveredYards", paramList[7]),

                                new XAttribute("DopattaDeliveredCost", paramList[8]),
                                new XAttribute("DopattaDeliveredYards", paramList[9]),
                                new XAttribute("FrontDeliveredCost", paramList[10]),
                                new XAttribute("FrontDeliveredYards", paramList[11]),

                                new XAttribute("GalaDeliveredCost", paramList[12]),
                                new XAttribute("GalaDeliveredYards", paramList[13]),
                                new XAttribute("FkOrderID", paramList[14]));

            return invoice.ToString(SaveOptions.DisableFormatting);
        }
    }
}
