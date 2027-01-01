using System;
using System.Collections.Generic;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ExpenseBusiness : BaseBusiness
    {
        public static List<Expense> GetAllExpensePrint(DateTime fromDate, DateTime toDate, bool getFixExpenseOnly = false)
        {
            List<Expense> expenses = new List<Expense>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_AllExpense, getFixExpenseOnly, fromDate, toDate))
            {
                while (reader.Read())
                {
                    // set first day of that month
                    expenses.Add(new Expense() { Date = Convert.ToDateTime(reader["ExpenseMonth"]), AccountOf = reader["ExpenseName"].ToString(), Money = Convert.ToDecimal(reader["ExpenseAmount"]) });
                }
            }

            return expenses;
        }

        public static List<Expense> GetEmployeeSalaryPrint(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            List<Expense> expenses = new List<Expense>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_EmployeeSalary, empId, fromDate, toDate))
            {
                while (reader.Read())
                {
                    expenses.Add(new Expense() { Date = Convert.ToDateTime(reader["SalaryMonth"]), AccountOf = reader["EmployeeName"].ToString(), Money = Convert.ToDecimal(reader["SalaryAmount"]) });
                }
            }

            return expenses;
        }
    }
}
