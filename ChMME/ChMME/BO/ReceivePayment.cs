using System;
using System.Collections.Generic;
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

        int _FkInvoiceID;
        public int FkInvoiceID
        {
            get { return _FkInvoiceID; }
            set { _FkInvoiceID = value; }
        }

        double _InvoiceBalance;
        public double InvoiceBalance
        {
            get { return _InvoiceBalance; }
            set { _InvoiceBalance = value; }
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
