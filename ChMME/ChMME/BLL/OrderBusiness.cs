using System;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class OrderBusiness : BaseBusiness
    {
        public static bool SaveOrder(Order o)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Order,
                o.PkOrderID,
                o.CostPerMStitches,
                o.PartyName,
                o.FabricName,
                o.DesignName,
                o.DesignNumber,
                Order.GetXmlOrder(
                    o.OrderNumber, o.FabricColorQty, o.FabricLength, o.CostPerYard, o.CostPerRound, o.OrderCost, o.OrderDate, o.TotalRounds,
                    o.DesignList["front"], o.DesignList["back"], o.DesignList["daman"], o.DesignList["gala"], o.DesignList["dopatta"]));

            return affectedRows > 0;
        }

        public static bool DeleteOrder(int orderID)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Order, orderID);

            return affectedRows > 0;
        }

        public static DataTable GetOrder(string orderNumber = "", string partyName = "", int PartyDesignID = 0, int orderID = -1)
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Order, orderNumber.Trim(), partyName.Trim(), PartyDesignID, orderID).Tables[0];

            return table;
        }


        public static DataTable GetOrderSheet(int partyDesignID)
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_PartyBalanceSheet, partyDesignID).Tables[0];

            return table;
        }

        public static IDataReader GetOrderInvoice(int OrderID)
        {
            return ChocosDb.ExecuteReader(CommandType.Text, string.Format(SQLQuries.Get_OrderInvoice, OrderID));
        }

        public static DataTable GetOrderPrint(DateTime fromDate, DateTime toDate, string orderNumber = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_OrderReport, orderNumber.Trim(), partyName.Trim(), fromDate, toDate).Tables[0];

            return table;
        }
    }
}
