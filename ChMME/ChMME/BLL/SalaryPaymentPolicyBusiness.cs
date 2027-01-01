using System.Data;
using System;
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

        public static int? GetPolicyUsageBySalaryMonth(DateTime paymentMonth)
        {
            int? value = null;
            object PolicyID = ChocosDb.ExecuteScalar(SPsName.Get_PolicyUsageBySalaryMonth, paymentMonth);

            return (PolicyID == null) ? value : Convert.ToInt32(PolicyID.ToString());
        }

        public static List<SalaryPolicyLine> GetSalaryPaymentPolicyLine(int salaryPolicyId)
        {
            DataTable table = ChocosDb.ExecuteDataSet(SPsName.Get_SalaryPolicyLine, salaryPolicyId).Tables[0];
            List<SalaryPolicyLine> list = new List<SalaryPolicyLine>();
            double salary = 0;

            foreach (DataRow row in table.Rows)
            {
                double.TryParse(row["MonthlySalaryAmount"].ToString(), out salary);

                list.Add(new SalaryPolicyLine() { EmployeeName = row["EmployeeName"].ToString(), EmployeeSalary = salary });
            }

            return list;
        }

        /// <summary>
        /// Store Policy Into Database
        /// </summary>
        /// <param name="policyNumber"></param>
        /// <param name="policyId">Requires while Amend New PolicyLine into Previous poliy (when add new employees)</param>
        /// <param name="salaryPolicy"></param>
        /// <returns></returns>
        public static bool SaveSalaryPaymentPolicy(string policyNumber, int policyId, string salaryPolicy)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_SalaryPolicy, policyNumber, policyId, salaryPolicy);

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
