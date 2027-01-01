using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME
{
    public class SPsName
    {
        /// <summary>
        /// Employee
        /// </summary>
        public const string Get_Employee = "usp_Get_Employee";
        public const string Del_Employee = "usp_Del_Employee";
        public const string Save_Employee = "usp_Save_Employee";

        /// <summary>
        /// Billing
        /// </summary>
        public const string Get_Billing = "usp_Get_Billing";
        public const string Get_BillingView = "usp_Get_BillingView";
        public const string Del_Billing = "usp_Del_Billing";
        public const string Save_Billing = "usp_Save_Billing";

        /// <summary>
        /// Production
        /// </summary>
        public const string Get_Production = "usp_Get_Production";
        public const string Get_ProductionView = "usp_Get_ProductionView";
        public const string Del_Production = "usp_Del_Production";
        public const string Save_Production = "usp_Save_Production";
        public const string Save_CostCalculation = "usp_Save_CostCalculation";
        public const string Get_CostCalculation = "usp_Get_CostCalculation";

        /// <summary>
        /// SystemInstallation
        /// </summary>
        public const string Get_SystemInstallation = "usp_Get_SystemInstallation";
        public const string Set_SystemInstallation = "usp_Set_SystemInstallation";
        public const string Is_TrailExpired = "usp_TrailExpired";

        /// <summary>
        /// Login
        /// </summary>
        public const string Get_Login = "usp_Get_Login";
        public const string Set_Login = "usp_Set_Login";

        /// <summary>
        /// Expense
        /// </summary>
        public const string Get_Expense = "usp_Get_Expense";
        public const string Get_EmployeeSalary = "usp_Get_EmployeeSalary";
        public const string Save_Expense = "usp_Save_Expense";
        public const string Del_Expense = "usp_Del_Expense";
        public const string Save_Salary = "usp_Save_Salary";
        public const string Del_Salary = "usp_Del_Salary";

        /// <summary>
        /// Generic
        /// </summary>
        public const string Get_LastID = "usp_Get_LastID";
    }
}
