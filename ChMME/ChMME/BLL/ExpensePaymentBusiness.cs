using System;
using System.Collections.Generic;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ExpensePaymentBusiness : BaseBusiness
    {
        public static List<ExpensePayment> GetAllExpensePrint(DateTime fromDate, DateTime toDate)
        {
            List<ExpensePayment> expenses = new List<ExpensePayment>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_ExpensePayment, fromDate, toDate))
            {
                while (reader.Read())
                {
                    // set first day of that month
                    expenses.Add(new ExpensePayment()
                        {
                            ExpensePaymentDate = Convert.ToDateTime(reader["ExpenseMonth"]),
                            ExpensePaymentName = reader["ExpenseName"].ToString(),
                            ExpensePaidAmount = Convert.ToDouble(reader["ExpenseAmount"])
                        });
                }
            }

            return expenses;
        }

        public static DataTable GetExpense(DateTime fromDate, DateTime toDate)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_ExpensePayment, fromDate, toDate).Tables[0];
        }

        public static bool SaveExpense(DateTime expensePaymentDate, string expensePaymentName, double expensePaidAmount)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_ExpensePayment, expensePaymentName, expensePaidAmount, expensePaymentDate);

            return result > 0;
        }

        public static bool DeleteExpense(int expenseId)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_ExpensePayment, expenseId);

            return result > 0;
        }
    }
}
