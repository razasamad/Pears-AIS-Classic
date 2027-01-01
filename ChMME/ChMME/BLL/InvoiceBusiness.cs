using System.Data;
using System;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class InvoiceBusiness : BaseBusiness
    {
        public static bool SaveInvoice(Invoice i)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Order,
                i.FkOrderID,
                i.InvoiceNumber,
                i.InvoiceDate,
                i.DeliveryInFabricLength,
                i.DeliveredSuits,
                i.InvoiceAmount);

            return affectedRows > 0;
        }

        public static bool DeleteInvoice(int invoiceID)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Invoice, invoiceID);

            return affectedRows > 0;
        }

        public static DataTable GetInvoice(DateTime fromDate, DateTime toDate, string invoiceNumber = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Invoice, invoiceNumber.Trim(), fromDate, toDate).Tables[0];

            return table;
        }
    }
}
