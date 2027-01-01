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
        private string _ProcessDate;

        public string ProcessDate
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
        private string _OrderCost;

        public string OrderCost
        {
            get { return _OrderCost; }
            set { _OrderCost = value; }
        }
        private string _RemOrder;

        public string RemOrder
        {
            get { return _RemOrder; }
            set { _RemOrder = value; }
        }
        private string _NetOrderCost;

        public string NetOrderCost
        {
            get { return _NetOrderCost; }
            set { _NetOrderCost = value; }
        }
        private string _AccOrderCost;

        public string AccOrderCost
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
        private string _InvoiceAmount;

        public string InvoiceAmount
        {
            get { return _InvoiceAmount; }
            set { _InvoiceAmount = value; }
        }
        private string _AccInvoiceAmt;

        public string AccInvoiceAmt
        {
            get { return _AccInvoiceAmt; }
            set { _AccInvoiceAmt = value; }
        }
        private string _OrderBalance;

        public string OrderBalance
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
        private string _ReceivedAmount;

        public string ReceivedAmount
        {
            get { return _ReceivedAmount; }
            set { _ReceivedAmount = value; }
        }
        private string _Balance;

        public string Balance
        {
            get { return _Balance; }
            set { _Balance = value; }
        }
        private string _AccRcvAmt;

        public string AccRcvAmt
        {
            get { return _AccRcvAmt; }
            set { _AccRcvAmt = value; }
        }
    }
}
