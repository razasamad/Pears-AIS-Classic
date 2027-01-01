using System.Data;
using System;
using BO = ChMME.BO;

namespace ChMME.BLL
{
    abstract class ProductionBusiness : BaseBusiness
    {
        public static long SaveProduction(BO.Production p)
        {
            object productionId = ChocosDb.ExecuteScalar(SPsName.Save_Production,
                p.PkProductionId, p.FkOperatorId, p.FkHelperId, p.ProductionDate, p.MachineNumber, p.Shift, p.FkBillingId, p.ColorCode, p.DesignDescription,
                p.Zari, p.Sequence, p.NumberOfRounds, p.CurrentStitch, p.HeadOff, p.NumberOfSuits, p.TotalYard, p.StitchPerYard, p.ProductionNumber);

            return Convert.ToInt64(productionId);
        }

        public static bool DeleteProduction(int ProductionId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Production, ProductionId);

            return affectedRows > 0;
        }

        public static DataTable GetProduction(int operatorId = -1, int helperId = -1, int fkBillingId = -1)
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Production, operatorId, helperId, fkBillingId).Tables[0];

            return table;
        }
        
        public static DataTable GetProductionPrint(DateTime fromDate, DateTime toDate, string operatorName = "", string helperName = "", string partyName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_ProductionView, operatorName, helperName, partyName, fromDate, toDate).Tables[0];

            return table;
        }

        public static bool SaveCostCalculation(BO.CostCalculation cc)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_CostCalculation,
                cc.PkProductionId, cc.MarkedStitches, cc.CostPerCone, cc.ConsumptionPerDesign, cc.ConeConsumption, cc.TotalConsumption);

            return affectedRows > 0;
        }

        public static DataTable GetCostCalculation(string productionNumber = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_CostCalculation, productionNumber).Tables[0];

            return table;
        }
    }
}
