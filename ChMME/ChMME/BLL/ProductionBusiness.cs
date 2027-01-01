using System.Data;
using System;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ProductionBusiness : BaseBusiness
    {
        public static bool SaveProduction(Production p)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Production,
                p.PkProductionId, p.FkOperatorId, p.FkHelperId, p.Date, p.Shift, p.FkBillingId, p.DesignName, p.FabricName, p.ColorCode,
                p.Description, p.Zari, p.Sequence, p.NumberOfRounds, p.DesignStitch, p.PreviousStitch, p.CurrentStitch,
                p.TotalStitch, p.HeadOff, p.Suits, p.TotalYard, p.StitchYard, p.TotalAmount);

            return affectedRows > 0;
        }

        public static bool DeleteProduction(int ProductionId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Production, ProductionId);

            return affectedRows > 0;
        }

        public static DataTable GetProduction(int operatorId = -1, int helperId = -1, int fkBillingId = -1,
            string designName = "", string fabricName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Production, operatorId, helperId, fkBillingId, designName, fabricName).Tables[0];

            return table;
        }

        public static DataTable GetProductionPrint(DateTime fromDate, DateTime toDate, string operatorName = "", string helperName = "", string partyName = "",
            string designName = "", string fabricName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_ProductionView, operatorName, helperName, partyName, designName, fabricName, fromDate, toDate).Tables[0];

            return table;
        }
    }
}
