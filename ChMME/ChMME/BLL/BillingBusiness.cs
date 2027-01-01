using System.Data;
using System;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class BillingeBusiness : BaseBusiness
    {
        public static bool SaveBilling(Billing b)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Billing,
                b.PkBillingId, b.BillCode.Trim(), b.InvoiceTo.Trim(), b.DesignName, b.DesignColor.Trim(), b.DesignDescription.Trim(),
                b.StitchQuantity, b.FabricLength, b.CostPerXYZstitches, b.XYZ, b.BillingDate, b.CostPerYard, b.CostPerRound, b.TotalAmount);

            return affectedRows > 0;
        }

        public static bool DeleteBilling(int billingId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Billing, billingId);

            return affectedRows > 0;
        }

        public static DataTable GetBilling(string billCode = "", string invoiceTo = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Billing, billCode.Trim(), invoiceTo.Trim()).Tables[0];

            return table;
        }

        public static DataTable GetBillingPrint(DateTime fromDate, DateTime toDate, string billCode = "", string invoiceTo = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_BillingView, billCode.Trim(), invoiceTo.Trim(), fromDate, toDate).Tables[0];

            return table;
        }
    }
}
