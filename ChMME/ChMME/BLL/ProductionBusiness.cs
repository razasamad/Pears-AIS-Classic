using System;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ProductionBusiness : BaseBusiness
    {
        public static bool SaveProduction(string xmlProduction)
        {
            int rowsAffected = ChocosDb.ExecuteNonQuery(SPsName.Save_Production, xmlProduction);

            return rowsAffected > 0;
        }

        public static bool SavePurchasePrice(string xmlPurchasePrice)
        {
            int rowsAffected = ChocosDb.ExecuteNonQuery(SPsName.Save_PurchasePrice, xmlPurchasePrice);

            return rowsAffected > 0;
        }

        public static bool DeleteProduction(int productionId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Production, productionId);

            return affectedRows > 0;
        }

        public static DataTable GetProduction(int productionID = -1, string productionNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_Production, productionID, productionNumber).Tables[0];
        }

        public static DataTable GetProductionSearch(int operatorID = -1, int helperID = -1, string productionNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ProductionSearch, operatorID, helperID, productionNumber).Tables[0];
        }

        public static DataTable GetProductionPrint(DateTime fromDate, DateTime toDate, string machineNum = "", string designNum = "", string shift = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ProductionReport, machineNum, designNum, shift, fromDate, toDate).Tables[0];
        }

        public static DataTable GetProductionEarningPrint(DateTime fromDate, DateTime toDate, string machineNum = "", string designNum = "", string shift = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_EarnedProductionReport, machineNum, designNum, shift, fromDate, toDate).Tables[0];
        }

        public static DataTable GetProductionOrderSearch(int productionID = -1, int orderID = -1)
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_MiniOrder, productionID, orderID).Tables[0];

            return table;
        }

        public static int SaveCostCalculation(CostCalculation cc)
        {
            object productionID =
                ChocosDb.ExecuteScalar(SPsName.Save_CostCalculation,
                    cc.FkPurchasePriceID,
                    cc.ConsumedThreadCost,
                    cc.ConsumedZariCost,
                    cc.ConsumedSequenceCost,
                    cc.ConsumedThreadCones,
                    cc.ConsumedZariCones,
                    cc.ConsumedSequenceDiscs);

            return Convert.ToInt32(productionID);
        }

        public static DataTable GetCostCalculation(string productionNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_CostCalculation, productionNumber).Tables[0];
        }

        public static DataTable GetCostCalculationPrint(DateTime fromDate, DateTime toDate, string machineNum = "", string designNum = "", string shift = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_CostCalculationReport, machineNum, designNum, shift, fromDate, toDate).Tables[0];
        }

        public static int SavePurchasePrice(double threadPrice, double zariPrice, double sequence)
        {
            object recordID = ChocosDb.ExecuteScalar(SPsName.Save_PurchasePrice,
                zariPrice, sequence, threadPrice);

            return Convert.ToInt32(recordID);
        }

        public static DataTable GetPurchasePrice(int purchasePriceID = -1)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_PurchasePrice, purchasePriceID).Tables[0];
        }
    }
}
