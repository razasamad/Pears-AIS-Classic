using System.Configuration;
using System.Data.SqlClient;
using System;
using ChMME;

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
            int deleteCount = ChocosDb.ExecuteNonQuery(SPsName.Del_Record, tableName, recordID);

            return deleteCount > 0;
        }

        public static string GetLastID(string tableName)
        {
            return ChocosDb.ExecuteScalar(SPsName.Get_LastID, tableName).ToString();
        }

        public static string GenerateCode(string codePrefix, string tableName)
        {
            string lastID = BaseBusiness.GetLastID(tableName);

            // this will be new ID
            lastID = String.Format("{0}{1}", codePrefix, Convert.ToInt32(lastID) + 1);

            return lastID.ToString();
        }
    }
}
