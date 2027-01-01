using System.Data;
using System.Xml.Linq;
using ChMME.BO;
using System.Collections.Generic;

namespace ChMME.BLL
{
    abstract class SalaryPaymentPolicyBusiness : BaseBusiness
    {
        public static DataTable GetSalaryPaymentPolicy(string policyNumber = "", bool onlyActive = false)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_SalaryPolicy, policyNumber, onlyActive).Tables[0];
        }

        public static List<SalaryPolicyLine> GetSalaryPaymentPolicyLine(int salaryPolicyId)
        {
            DataTable table = ChocosDb.ExecuteDataSet(SPsName.Get_SalaryPolicyLine, salaryPolicyId).Tables[0];
            List<SalaryPolicyLine> list = new List<SalaryPolicyLine>();

            foreach (DataRow row in table.Rows)
            {
                list.Add(new SalaryPolicyLine() { EmployeeName = row["EmployeeName"].ToString(), EmployeeSalary = row["MonthlySalaryAmount"].ToString() });
            }

            return list;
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
