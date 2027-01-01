using System.Data;
using System;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class OrderBusiness : BaseBusiness
    {
        public static bool SaveOrder(Order o)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Order,
                o.PkOrderID,
                o.OrderNumber,
                o.FkPartyID,
                o.FkDesignID,
                o.FabricColorQty,
                o.DesignDescription,
                o.StitchQuantity,
                o.FabricLength,
                o.CostPerMStitches,
                o.CostPerYard,
                o.CostPerRound,
                o.OrderCost,
                o.FkFabricID,
                o.OrderDate,
                o.TotalRounds,
                o.PartyName,
                o.FabricName,
                o.DesignName,
                o.DesignNumber);

            return affectedRows > 0;
        }

        public static bool DeleteOrder(int orderID)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Order, orderID);

            return affectedRows > 0;
        }

        public static DataTable GetOrder(string orderNumber = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Order, orderNumber.Trim(), partyName.Trim()).Tables[0];

            return table;
        }

        public static DataTable GetOrderPrint(DateTime fromDate, DateTime toDate, string orderNumber = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_OrderReport, orderNumber.Trim(), partyName.Trim(), fromDate, toDate).Tables[0];

            return table;
        }
    }
}
