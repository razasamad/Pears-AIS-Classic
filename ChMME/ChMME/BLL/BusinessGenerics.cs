using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ChMME.BLL
{
    class BusinessGenerics
    {
        /// <summary>
        /// Queries
        /// </summary>
        const string Get_AllDesignNumbers = "Select D.[DesignNumber] as Item From Design D";
        const string Get_AllProductionNumbers = "Select P.[ProductionNumber] as Item From Production P";
        const string Get_AllOrderNumbers = "Select O.[OrderNumber] as Item From Order O";
        const string Get_AllPartyNames = "Select P.[PartyName] as Item From Party P";

        public enum AutoCompleteList { ProductionNumber, OrderNumber, PartyName, DesignNumber };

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
