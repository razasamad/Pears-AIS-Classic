using System;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class InvoiceBusiness : BaseBusiness
    {
        public static bool SaveInvoice(string invoiceXML)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Invoice, invoiceXML);

            return affectedRows > 0;
        }

        public static bool DeleteInvoice(int invoiceID)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Invoice, invoiceID);

            return affectedRows > 0;
        }

        public static DataTable GetInvoice(Nullable<DateTime> fromDate, Nullable<DateTime> toDate, string invoiceNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_Invoice, invoiceNumber.Trim(), fromDate, toDate).Tables[0];
        }

        public static DataTable GetInvoiceBalanceSheet(string orderNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_InvoiceBalanceSheet, orderNumber.Trim()).Tables[0];
        }

        public static DataTable GetInvoicePrint(Nullable<DateTime> fromDate, Nullable<DateTime> toDate, string orderNum = "", string partyName = "", string invoiceNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_InvoicePrint, orderNum, partyName, invoiceNumber, fromDate, toDate).Tables[0];
        }
    }
}
