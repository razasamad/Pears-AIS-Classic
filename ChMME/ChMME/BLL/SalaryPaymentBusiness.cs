using System;
using System.Collections.Generic;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class SalaryPaymentBusiness : BaseBusiness
    {
        public static List<SalaryPayment> GetEmployeeSalaryPrint(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            List<SalaryPayment> salary = new List<SalaryPayment>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_SalaryPayment, empId, fromDate, toDate))
            {
                while (reader.Read())
                {
                    salary.Add(new SalaryPayment()
                        {
                            SalaryOfMonth = Convert.ToDateTime(reader["SalaryMonth"]),
                            EmployeeName = reader["EmployeeName"].ToString(),
                            PaidSalaryAmount = Convert.ToDouble(reader["SalaryAmount"])
                        });
                }
            }

            return salary;
        }

        public static DataTable GetSalaryPayment(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_SalaryPayment, empId, fromDate, toDate).Tables[0];
        }

        public static bool SaveSalaryPayment
            (DateTime salaryPaymentDate, int toEmployeeID, double paidSalaryAmount, int underSalaryPaymentPolicyID, DateTime salaryOfMonth)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_SalaryPayment, toEmployeeID, paidSalaryAmount, underSalaryPaymentPolicyID,
                salaryOfMonth, salaryPaymentDate);

            return result > 0;
        }

        public static bool DeleteSalaryPayment(int salaryPaymentId)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_SalaryPayment, salaryPaymentId);

            return result > 0;
        }
    }
}
