using System;
using System.Collections.Generic;
using System.Collections;
using System.Xml.Linq;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class ReceivePayment
    {
        int _PkReceivePaymentID;
        public int PkReceivePaymentID
        {
            get { return _PkReceivePaymentID; }
            set { _PkReceivePaymentID = value; }
        }

        double _ReceivedAmount;
        public double ReceivedAmount
        {
            get { return _ReceivedAmount; }
            set { _ReceivedAmount = value; }
        }

        DateTime _ReceivingDate;
        public DateTime ReceivingDate
        {
            get { return _ReceivingDate; }
            set { _ReceivingDate = value; }
        }

        int _FkPartyDesignID;
        public int FkPartyDesignID
        {
            get { return _FkPartyDesignID; }
            set { _FkPartyDesignID = value; }
        }

        string _BankName;
        public string BankName
        {
            get { return _BankName; }
            set { _BankName = value; }
        }

        string _CheckNumber;
        public string CheckNumber
        {
            get { return _CheckNumber; }
            set { _CheckNumber = value; }
        }

        bool _ModeOfPayment;
        public bool ModeOfPayment
        {
            get { return _ModeOfPayment; }
            set { _ModeOfPayment = value; }
        }

        string _ReceivingNumber;
        public string ReceivingNumber
        {
            get { return _ReceivingNumber; }
            set { _ReceivingNumber = value; }
        }

        /* xml */
        /// <summary>
        /// Return an ReceivePayment XML, but params must be passed in similar order
        /// </summary>
        /// <param name="paramList">ReceivedAmount, ReceivingDate, CheckNumber, BankName, ModeOfPayment, ReceivingNumber</param>
        /// <returns>XML String</returns>
        public static string GetXmlPayment(params object[] paramList)
        {
            XElement receivePayment = new XElement("ReceivePayment",
                                new XAttribute("ReceivedAmount", paramList[0]),
                                new XAttribute("ReceivingDate", paramList[1]),
                                new XAttribute("CheckNumber", paramList[2]),

                                new XAttribute("BankName", paramList[3]),
                                new XAttribute("ModeOfPayment", paramList[4]),
                                new XAttribute("ReceivingNumber", paramList[5]));

            return receivePayment.ToString(SaveOptions.DisableFormatting);
        }

        /* xml */
        /// <summary>
        /// Return an ReceivePaymentLines XML
        /// </summary>
        /// <param name="receiving">PartyDesignID, ReceiveAmount</param>
        /// <returns>XML String</returns>
        public static string GetXmlPaymentLines(List<object[]> receiving)
        {
            XElement receivePayment = new XElement("ReceivePaymentLines");

            foreach (object[] item in receiving)
            {
                XElement record = new XElement("Payment",
                                                new XAttribute("PartyDesignID", item[0]),
                                                new XAttribute("ReceiveAmount", item[1]));

                receivePayment.Add(record);
            }

            return receivePayment.ToString(SaveOptions.DisableFormatting);
        }
    }
}
