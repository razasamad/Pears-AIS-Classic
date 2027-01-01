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

        public static DataTable GetMonthlySalarySheet(DateTime forMonth)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_MonthlySalarySheet, forMonth).Tables[0];
        }

        public static DataTable GetPaidSalaryBalanceSheet(DateTime forMonth)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_PaidSalaryBalanceSheet, forMonth).Tables[0];
        }

        public static bool SaveSalaryPayment(SalaryPayment payment)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_SalaryPayment, payment.FkEmployeeID, payment.PaidSalaryAmount, payment.FkSalaryPaymentPolicyID,
                payment.SalaryOfMonth, payment.SalaryPaymentDate);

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
