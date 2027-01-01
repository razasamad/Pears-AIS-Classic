using System;
using System.Collections.Generic;
using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class ExpenseBusiness : BaseBusiness
    {
        public static List<Expense> GetAllExpensePrint(DateTime fromDate, DateTime toDate)
        {
            List<Expense> expenses = new List<Expense>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_Expense, fromDate, toDate))
            {
                while (reader.Read())
                {
                    // set first day of that month
                    expenses.Add(new Expense() { Date = Convert.ToDateTime(reader["ExpenseMonth"]), AccountOf = reader["ExpenseName"].ToString(), Money = Convert.ToDouble(reader["ExpenseAmount"]) });
                }
            }

            return expenses;
        }

        public static DataTable GetExpense(DateTime fromDate, DateTime toDate)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_Expense, fromDate, toDate).Tables[0];
        }

        public static List<Expense> GetEmployeeSalaryPrint(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            List<Expense> expenses = new List<Expense>();

            using (IDataReader reader = ChocosDb.ExecuteReader(SPsName.Get_EmployeeSalary, empId, fromDate, toDate))
            {
                while (reader.Read())
                {
                    expenses.Add(new Expense() { Date = Convert.ToDateTime(reader["SalaryMonth"]), AccountOf = reader["EmployeeName"].ToString(), Money = Convert.ToDouble(reader["SalaryAmount"]) });
                }
            }

            return expenses;
        }

        public static DataTable GetEmployeeSalary(DateTime fromDate, DateTime toDate, int empId = -1)
        {
            return ChocosDb.ExecuteDataSet(SPsName.Get_EmployeeSalary, empId, fromDate, toDate).Tables[0];
        }

        public static bool SaveExpense(DateTime expenseDate, string inAccountOf, double expenseAmount)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_Expense, expenseDate, inAccountOf, expenseAmount);

            return result > 0;
        }

        public static bool SaveSalary(DateTime salaryDate, int toEmployee, double salaryAmount)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Save_Salary, salaryDate, toEmployee, salaryAmount);

            return result > 0;
        }

        public static bool DeleteSalary(int salaryId)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_Salary, salaryId);

            return result > 0;
        }

        public static bool DeleteExpense(int expenseId)
        {
            int result = -1;
            result = ChocosDb.ExecuteNonQuery(SPsName.Del_Expense, expenseId);

            return result > 0;
        }
    }
}
