using System;
using System.Collections.Generic;
using System.Data;

namespace ChMME.BLL
{
    class BusinessGenerics
    {
        /// <summary>
        /// Tables of Database
        /// </summary>
        public static Dictionary<enmDBTable, string> DBTables =
            new Dictionary<enmDBTable, string>() {

                {enmDBTable.Design,  "Design"},
                {enmDBTable.Employee,  "Employee"},
                {enmDBTable.ExpensePayment,  "ExpensePayment"},

                {enmDBTable.Fabric,  "Fabric"},
                {enmDBTable.Invoice,  "Invoice"},
                {enmDBTable.Login,  "Login"},

                {enmDBTable.OperatorSalary,  "OperatorSalary"},
                {enmDBTable.Order,  "Order"},
                {enmDBTable.Party,  "Party"},

                {enmDBTable.PartyBalance,  "PartyBalance"},
                {enmDBTable.PartyDesign,  "PartyDesign"},
                {enmDBTable.PolicyUsage,  "PolicyUsage"},

                {enmDBTable.Production,  "Production"},
                {enmDBTable.PurchasePrice,  "PurchasePrice"},
                {enmDBTable.ReceivePayment,  "ReceivePayment"},

                {enmDBTable.ReceivePaymentLines,  "ReceivePaymentLines"},
                {enmDBTable.SalaryPayment,  "SalaryPayment"},
                {enmDBTable.SalaryPaymentPolicy,  "SalaryPaymentPolicy"},

                {enmDBTable.SalaryPaymentPolicyLine,  "SalaryPaymentPolicyLine"},
                {enmDBTable.SystemInstallation,  "SystemInstallation"}
            };
        public enum enmDBTable
        {
            Employee, Design, Party, ReceivePayment, PurchasePrice, SalaryPaymentPolicy, Login,
            SystemInstallation, SalaryPaymentPolicyLine, SalaryPayment, OperatorSalary, PolicyUsage, PartyDesign, Order,
            ReceivePaymentLines, Invoice, Production, PartyBalance, Fabric, ExpensePayment
        };


        /// <summary>
        /// Queries
        /// </summary>
        const string Get_AllDesignNumbers = "Select D.[DesignNumber] as Item From Design D";
        const string Get_AllDesignName = "Select D.[DesignName] as Item From Design D";
        const string Get_AllProductionNumbers = "Select P.[ProductionNumber] as Item From Production P";
        const string Get_AllOrderNumbers = "Select O.[OrderNumber] as Item From Order O";
        const string Get_AllPartyNames = "Select P.[PartyName] as Item From Party P";
        const string Get_AllFabricNames = "Select F.[FabricName] as Item From Fabric F";

        public enum AutoCompleteList { ProductionNumber, OrderNumber, PartyName, DesignNumber, FabricName, DesignName };

        public static string[] GetAutoComleteList(AutoCompleteList listType)
        {
            string param = string.Empty;

            switch (listType)
            {
                case AutoCompleteList.OrderNumber:
                    param = Get_AllOrderNumbers;
                    break;
                case AutoCompleteList.ProductionNumber:
                    param = Get_AllProductionNumbers;
                    break;
                case AutoCompleteList.PartyName:
                    param = Get_AllPartyNames;
                    break;
                case AutoCompleteList.DesignNumber:
                    param = Get_AllDesignNumbers;
                    break;
                case AutoCompleteList.FabricName:
                    param = Get_AllFabricNames;
                    break;
                case AutoCompleteList.DesignName:
                    param = Get_AllDesignName;
                    break;
            }

            IDataReader reader = BaseBusiness.ChocosDb.ExecuteReader(CommandType.Text, param);

            List<string> list = new List<string>();

            while (reader.Read())
            {
                list.Add(Convert.ToString(reader["Item"]));
            }

            return list.ToArray();
        }
    }
}
