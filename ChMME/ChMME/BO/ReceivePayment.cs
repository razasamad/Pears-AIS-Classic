using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BO
{
    class ReceivePayment
    {
        string _InvoiceNumber;
        public string InvoiceNumber
        {
            get { return _InvoiceNumber; }
            set { _InvoiceNumber = value; }
        }

        int _PkReceivePaymentID;
        public int PkReceivePaymentID
        {
            get { return _PkReceivePaymentID; }
            set { _PkReceivePaymentID = value; }
        }

        double _ReceivingBalance;
        public double ReceivingBalance
        {
            get { return _ReceivingBalance; }
            set { _ReceivingBalance = value; }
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
    }
}
