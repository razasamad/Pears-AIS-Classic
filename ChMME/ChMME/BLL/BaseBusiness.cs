using System.Configuration;
using System.Data.SqlClient;
using System;

using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace ChMME.BLL
{
    public abstract class BaseBusiness
    {
        public static SqlDatabase ChocosDb
        {
            get
            {
                return new SqlDatabase(ConfigurationManager.AppSettings["PearsDatabase"].ToString());
            }
        }

        public static bool DeleteRecord(string tableName, int recordID)
        {
            int deleteCount = ChocosDb.ExecuteNonQuery(SPsName.Del_Record, tableName);

            return deleteCount > 0;
        }

        public static string GetLastID(string tableName)
        {
            return ChocosDb.ExecuteScalar(SPsName.Get_LastID, tableName).ToString();
        }

        public static string GenerateCode(string codePrefix, string tableName)
        {
            string code = BaseBusiness.GetLastID(tableName);

            if (string.IsNullOrEmpty(code))
            {
                code = "0";
            }

            code = String.Format("{0}{1}", codePrefix, Convert.ToInt32(code) + 1);

            return code.ToString();
        }
    }
}
