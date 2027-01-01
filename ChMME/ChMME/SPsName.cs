using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME
{
    public class SPsName
    {
        public const string Del_Record = "usp_Del_Record";

        /// <summary>
        /// Employee
        /// </summary>
        public const string Get_Employee = "usp_Get_Employee";
        public const string Del_Employee = "usp_Del_Employee";
        public const string Save_Employee = "usp_Save_Employee";
        
        /// <summary>
        /// Order
        /// </summary>
        public const string Get_Order = "usp_Get_Order";
        public const string Get_PartyBalanceSheet = "usp_Get_PartyBalanceSheet";
        public const string Get_OrderReport = "usp_Get_OrderReport";
        public const string Del_Order = "usp_Del_Order";
        public const string Save_Order = "usp_Save_Order";

        /// <summary>
        /// Production
        /// </summary>
        public const string Get_Production = "usp_Get_Production";
        public const string Get_ProductionSearch = "usp_Get_ProductionSearch";
        public const string Get_ProductionReport = "usp_Get_ProductionReport";
        public const string Del_Production = "usp_Del_Production";
        public const string Save_Production = "usp_Save_Production";
        public const string Save_CostCalculation = "usp_Save_CostCalculation";
        public const string Get_CostCalculation = "usp_Get_CostCalculation";
        public const string Get_CostCalculationReport = "usp_Get_CostCalculationPrint";
        public const string Get_PurchasePrice = "usp_Get_PurchasePrice";
        public const string Del_PurchasePrice = "usp_Del_PurchasePrice";
        public const string Save_PurchasePrice = "usp_Save_PurchasePrice";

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
        /// ExpensePayment
        /// </summary>
        public const string Get_ExpensePayment = "usp_Get_ExpensePayment";
        public const string Save_ExpensePayment = "usp_Save_ExpensePayment";
        public const string Del_ExpensePayment = "usp_Del_ExpensePayment";

        /// <summary>
        /// SalaryPayment
        /// </summary>
        public const string Get_SalaryPayment = "usp_Get_SalaryPayment";
        public const string Get_PaidSalaryBalanceSheet = "usp_Get_PaidSalaryBalanceSheet";
        public const string Get_MonthlySalarySheet = "usp_Get_MonthlySalarySheet";
        public const string Save_SalaryPayment = "usp_Save_SalaryPayment";
        public const string Del_SalaryPayment = "usp_Del_SalaryPayment";

        /// <summary>
        /// ReceivePayment
        /// </summary>
        public const string Get_ReceivePayment = "usp_Get_ReceivePayment";
        public const string Get_ReceivePaymentLines = "usp_Get_ReceivePaymentLines";
        public const string Save_ReceivePayment = "usp_Save_ReceivePayment";
        public const string Del_ReceivePayment = "usp_Del_ReceivePayment";

        /// <summary>
        /// SalaryPaymentPolicy
        /// </summary>
        public const string Get_SalaryPolicy = "usp_Get_SalaryPolicy";
        public const string Get_SalaryPolicyLine = "usp_Get_SalaryPolicyLine";
        public const string Get_PolicyUsageBySalaryMonth = "usp_Get_PolicyUsageBySalaryMonth";
        public const string Save_SalaryPolicy = "usp_Save_SalaryPolicy";
        public const string Del_SalaryPolicy = "usp_Del_SalaryPolicy";

        /// <summary>
        /// Invoice
        /// </summary>
        public const string Get_Invoice = "usp_Get_Invoice";
        public const string Get_InvoicePrint = "usp_Get_InvoicePrint";
        public const string Save_Invoice = "usp_Save_Invoice";
        public const string Del_Invoice = "usp_Del_Invoice";

        /// <summary>
        /// Sheets
        /// </summary>
        public const string Get_InvoiceBalanceSheet = "usp_Get_InvoiceBalanceSheet";
        public const string Get_SalaryBalanceSheet = "usp_Get_SalaryBalanceSheet";
        public const string Get_ReceivingBalanceSheet = "usp_Get_ReceivingBalanceSheet";

        /// <summary>
        /// Generic
        /// </summary>
        public const string Get_LastID = "usp_Get_LastID";

        /// <summary>
        /// Control Generic
        /// </summary>
        public const string Get_PartyDesign = "usp_Get_PartyDesign";
    }
}
