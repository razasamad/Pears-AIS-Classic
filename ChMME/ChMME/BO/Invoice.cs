using System;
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
            get { return _PkInvoiceID; }
            set { _PkInvoiceID = value; }
        }

        int _FkOrderID;
        public int FkOrderID
        {
            get { return _FkOrderID; }
            set { _FkOrderID = value; }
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

        decimal _DeliveryInFabricLength;
        public decimal DeliveryInFabricLength
        {
            get { return _DeliveryInFabricLength; }
            set { _DeliveryInFabricLength = value; }
        }

        decimal _InvoiceBalance;
        public decimal InvoiceBalance
        {
            get { return _InvoiceBalance; }
            set { _InvoiceBalance = value; }
        }

        int _DeliveredSuits;
        public int DeliveredSuits
        {
            get { return _DeliveredSuits; }
            set { _DeliveredSuits = value; }
        }

        double _InvoiceAmount;
        public double InvoiceAmount
        {
            get { return _InvoiceAmount; }
            set { _InvoiceAmount = value; }
        }
    }
}
