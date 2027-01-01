using System.Data;
using System;
using BO = ChMME.BO;

namespace ChMME.BLL
{
    abstract class ProductionBusiness : BaseBusiness
    {
        public static int SaveProduction(BO.Production p)
        {
            object productionId = ChocosDb.ExecuteScalar(SPsName.Save_Production,
                p.PkProductionID,
                p.FkOperatorID,
                p.FkHelperID,
                p.FkOrderID,
                p.ProductionDate,
                p.Shift,
                p.ProductionNumber,
                p.FkExtensionOfProductionID,
                p.DesignDescription,
                p.CurrentStitch,
                p.CompletedNumberOfRounds,
                p.StitchPerYard,
                p.TotalYardsPrint,
                p.HeadOff,
                p.MachineNumber,
                p.NumberOfSuits,
                p.SequenceQty,
                p.ZariQty,
                p.TotalStitch,
                p.PreviousStitch,
                p.ColorShades.ShadeName[0],
                p.ColorShades.ShadeName[1],
                p.ColorShades.ShadeName[2],
                p.ColorShades.ShadeName[3],
                p.ColorShades.ShadeName[4],
                p.ColorShades.ShadeNameQty[0],
                p.ColorShades.ShadeNameQty[1],
                p.ColorShades.ShadeNameQty[2],
                p.ColorShades.ShadeNameQty[3],
                p.ColorShades.ShadeNameQty[4]);

            return Convert.ToInt32(productionId);
        }

        public static bool DeleteProduction(int productionId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Production, productionId);

            return affectedRows > 0;
        }

        public static DataTable GetProduction(int operatorID = -1, int helperID = -1, int forOrderID = -1, string productionNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_Production, operatorID, helperID, forOrderID, productionNumber).Tables[0];
        }

        public static DataTable GetProductionPrint(DateTime fromDate, DateTime toDate, string machineNum = "", string designNum = "", string shift = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ProductionReport, machineNum, designNum, shift, fromDate, toDate).Tables[0];
        }

        public static bool SaveCostCalculation(BO.CostCalculation cc)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_CostCalculation,
                cc.PkProductionID,
                cc.ConeConsumptionCost,
                cc.ZariConsumptionCost,
                cc.SequenceConsumptionCost,
                cc.ConePurchasePrice,
                cc.ZariPurchasePrice,
                cc.SequncePurchasePrice,
                cc.TotalConsumedCone);

            return affectedRows > 0;
        }

        public static DataTable GetCostCalculation(string productionNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_CostCalculation, productionNumber).Tables[0];
        }

        public static DataTable GetCostCalculationPrint(DateTime fromDate, DateTime toDate, string machineNum = "", string designNum = "", string shift = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_CostCalculationReport, machineNum, designNum, shift, fromDate, toDate).Tables[0];
        }
    }
}
