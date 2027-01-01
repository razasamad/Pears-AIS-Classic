using System.Configuration;
using System.Data.SqlClient;

using Microsoft.Practices.EnterpriseLibrary.Data.Sql;

namespace ChMME.BLL
{
    public abstract class BaseBusiness
    {
        public static SqlDatabase ChocosDb
        {
            get
            {
                return new SqlDatabase(ConfigurationManager.AppSettings["SQLEXPRESS2008"].ToString());
            }
        }
    }
}
