using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Text;
using System.Xml.Linq;

namespace ChMME.BO
{
    class OrderBalanceSheetPrint
    {
        private DateTime _ProcessDate;
        public DateTime ProcessDate
        {
            get { return _ProcessDate; }
            set { _ProcessDate = value; }
        }

        private string _OrderNumber;
        public string OrderNumber
        {
            get { return _OrderNumber; }
            set { _OrderNumber = value; }
        }

        private Double _OrderCost;
        public Double OrderCost
        {
            get { return _OrderCost; }
            set { _OrderCost = value; }
        }

        private Double _RemOrder;
        public Double RemOrder
        {
            get { return _RemOrder; }
            set { _RemOrder = value; }
        }

        private Double _NetOrderCost;
        public Double NetOrderCost
        {
            get { return _NetOrderCost; }
            set { _NetOrderCost = value; }
        }

        private Double _AccOrderCost;
        public Double AccOrderCost
        {
            get { return _AccOrderCost; }
            set { _AccOrderCost = value; }
        }

        private string _InvoiceNumber;
        public string InvoiceNumber
        {
            get { return _InvoiceNumber; }
            set { _InvoiceNumber = value; }
        }

        private Double _InvoiceAmount;
        public Double InvoiceAmount
        {
            get { return _InvoiceAmount; }
            set { _InvoiceAmount = value; }
        }

        private Double _AccInvoiceAmt;
        public Double AccInvoiceAmt
        {
            get { return _AccInvoiceAmt; }
            set { _AccInvoiceAmt = value; }
        }

        private Double _OrderBalance;
        public Double OrderBalance
        {
            get { return _OrderBalance; }
            set { _OrderBalance = value; }
        }

        private string _ReceivingNumber;
        public string ReceivingNumber
        {
            get { return _ReceivingNumber; }
            set { _ReceivingNumber = value; }
        }

        private Double _ReceivedAmount;
        public Double ReceivedAmount
        {
            get { return _ReceivedAmount; }
            set { _ReceivedAmount = value; }
        }

        private Double _Balance;
        public Double Balance
        {
            get { return _Balance; }
            set { _Balance = value; }
        }

        private Double _AccRcvAmt;
        public Double AccRcvAmt
        {
            get { return _AccRcvAmt; }
            set { _AccRcvAmt = value; }
        }
    }
}
