using System.Data;
using System.Xml.Linq;

namespace ChMME.BLL
{
    abstract class SalaryPaymentPolicyBusiness : BaseBusiness
    {
        public static DataTable GetSalaryPaymentPolicy(string policyNumber)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_SalaryPolicy, policyNumber).Tables[0];
        }

        public static bool SaveSalaryPaymentPolicy
            (string policyNumber, string salaryPolicy)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_SalaryPolicy, policyNumber, salaryPolicy);

            return result > 0;
        }

        public static bool DeleteSalaryPaymentPolicy(int salaryPaymentPolicyID)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_SalaryPolicy, salaryPaymentPolicyID);

            return result > 0;
        }
    }
}
