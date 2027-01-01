using System;
using System.Collections.Generic;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ReceivePaymentBusiness : BaseBusiness
    {
        public static List<ReceivePayment> GetReceivePaymentPrint(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            List<ReceivePayment> receive = new List<ReceivePayment>();
            /*
            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_SalaryPayment, empId, fromDate, toDate))
            {
                while (reader.Read())
                {
                    salary.Add(new ReceivePayment()
                        {
                            SalaryOfMonth = Convert.ToDateTime(reader["SalaryMonth"]),
                            EmployeeName = reader["EmployeeName"].ToString(),
                            PaidSalaryAmount = Convert.ToDouble(reader["SalaryAmount"])
                        });
                }
            }
            */
            return receive;
        }

        public static DataTable GetReceivePayment(DateTime fromDate, DateTime toDate, string receivingNumber = "", int partyID = -1)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ReceivePayment, receivingNumber, fromDate, toDate, partyID).Tables[0];
        }

        public static DataTable GetReceivePaymentLines(int partyID)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ReceivePaymentLines, partyID).Tables[0];
        }

        public static DataTable GetParty(string partyName, int partyID = -1)
        {
            return ChocosDb.ExecuteDataSet(CommandType.Text, string.Format(SQLQuries.Get_Party, partyName, partyID)).Tables[0];
        }

        public static DataTable GetReceivePaymentBalanceSheet(string invoiceNumber = "")
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ReceivingBalanceSheet, invoiceNumber).Tables[0];
        }

        public static bool SaveReceivePayment(string xmlPayment, string xmlPaymentLines)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_ReceivePayment, xmlPayment, xmlPaymentLines);

            return result > 0;
        }

        public static bool DeleteReceivePayment(int receivePaymentId)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_ReceivePayment, receivePaymentId);

            return result > 0;
        }
    }
}
