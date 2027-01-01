using System;
using System.Configuration;
using System.Data;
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

        public static string GetLastKeyID(string tableName)
        {
            return ChocosDb.ExecuteScalar(SPsName.Get_LastID, tableName).ToString();
        }

        public static int GetLastRowNumber(string tableName)
        {
            object rowNumber = ChocosDb.ExecuteScalar(CommandType.Text, String.Format(SQLQuries.Get_LastRowNumber, tableName));

            if (rowNumber == null)
            {
                rowNumber = "0";
            }

            return Convert.ToInt32(rowNumber);
        }

        public static string GenerateCode(string codePrefix, string tableName)
        {
            // this will be new ID
            return String.Format("{0}{1}", codePrefix, BaseBusiness.GetLastRowNumber(tableName) + 1);
        }
    }
}
