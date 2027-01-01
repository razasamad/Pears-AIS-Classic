using System;
using System.Collections;
using System.ComponentModel;
using System.Data.SqlClient;
using System.IO;
using System.Text;

namespace CustomSetupInstaller
{
    [RunInstaller(true)]
    public partial class SetupInstaller : System.Configuration.Install.Installer
    {
        StringBuilder connString;
        StringBuilder query;

        public SetupInstaller()
        {
            InitializeComponent();
        }

        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);
        }

        public override void Commit(IDictionary savedState)
        {
            string dbName = Context.Parameters["databaseName"].ToString();
            string bakFileLocation = Context.Parameters["filePath"].ToString();
            string serverName = Context.Parameters["serverName"].ToString();
            string userName = Context.Parameters["userName"].ToString();
            string password = Context.Parameters["password"].ToString();
            StreamWriter write;
            string file = @"C:\CHOCOS_log.txt";

            try
            {
                // Create connection string to datbase
                connString = new StringBuilder();
                connString.Append("Data Source=");
                connString.Append(serverName);
                connString.Append(";Initial Catalog=master;Integrated Security=True;");

                //connString.Append("User ID =");
                //connString.Append(userName);
                //connString.Append(";Password=");
                //connString.Append(password);
                //connString.Append(";");

                SqlConnection conn = new SqlConnection(connString.ToString());

                query = new StringBuilder();
                query.Append("If Exists (");
                query.Append("Select 1 From sys.databases ");
                query.Append("Where [name] = '");
                query.Append(dbName);
                query.Append("')");
                query.Append("Drop Database ");
                query.Append(dbName);
                query.Append(";Restore Database ");
                query.Append(dbName);
                query.Append(" From Disk = '");
                query.Append(bakFileLocation);
                query.Append("'");

                SqlCommand cmd = new SqlCommand(query.ToString(), conn);
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                if (!File.Exists(file))
                    write = new StreamWriter(file);
                else
                    write = new StreamWriter(file, true);

                // delete bak file after installation
                File.Delete(bakFileLocation);

                write.WriteLine("");
                write.Write("Log Time : ");
                write.WriteLine(DateTime.Now.ToString());
                write.WriteLine("*- - - - - - - - - Log Start - - - - - - - - -*");
                write.WriteLine("Database : Installation Completed");
                write.WriteLine("*- - - - - - - - - End Start - - - - - - - - -*");
                write.WriteLine("");
                write.Close();
            }
            catch (Exception exp)
            {
                if (!File.Exists(file))
                    write = new StreamWriter(file);
                else
                    write = new StreamWriter(file, true);

                write.WriteLine("");
                write.Write("Log Time : ");
                write.WriteLine(DateTime.Now.ToString());
                write.WriteLine("*- - - - - - - - - Log Start - - - - - - - - -*");
                write.WriteLine("Error Message :- ");
                write.WriteLine(exp.Message);
                write.WriteLine("Error Source :- ");
                write.WriteLine(exp.Source);
                write.WriteLine("*- - - - - - - - - End Start - - - - - - - - -*");
                write.WriteLine("");
                write.Close();
            }

            base.Commit(savedState);
        }
    }
}