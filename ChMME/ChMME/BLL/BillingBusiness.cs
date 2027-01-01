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
                b.PkBillingId,
        b.BillNumber,
        b.PartyName,
        b.DesignName,
        b.DesignColor,
        b.DesignDescription,
        b.StitchQuantity,
        b.FabricLength,
        b.CostPerThousandStitches,
        b.BillingDate,
        b.CostPerYard,
        b.CostPerRound,
        b.TotalCost,
        b.FabricName,
        b.DesignNumber,
        b.TotalRounds);

            return affectedRows > 0;
        }

        public static bool DeleteBilling(int billingId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Billing, billingId);

            return affectedRows > 0;
        }

        public static DataTable GetBilling(string billNumber = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Billing, billNumber.Trim(), partyName.Trim()).Tables[0];

            return table;
        }

        public static DataTable GetBillingPrint(DateTime fromDate, DateTime toDate, string billNumber = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_BillingView, billNumber.Trim(), partyName.Trim(), fromDate, toDate).Tables[0];

            return table;
        }
    }
}
