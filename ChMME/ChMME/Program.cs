using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using MachineValidation;

namespace ChMME
{
    static class Program
    {
        private static bool isOrigionalCopy = false;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            /*
            // this is a pirated copy
            if (!isOrigionalCopy)
            {
                try
                {
                    using (IDataReader reader = BaseBusiness.ChocosDb.ExecuteReader(SPsName.Get_SystemInstallation))
                    {
                        SystemValidation mac = new SystemValidation();

                        // until findout the credential in the list of copyrighted records
                        while (!isOrigionalCopy && reader.Read())
                        {
                            mac.SetInstalledConstraint(reader["ProcessorId"].ToString(), reader["SerialNumber"].ToString(), reader["Version"].ToString(), reader["SMBIOSBIOSVersion"].ToString());
                            isOrigionalCopy = mac.Validate();
                        }
                    }
                }
                catch (Exception exp)
                {
                    if (MessageBox.Show(exp.Message, HelperFunction.GetMessageById(930)) == DialogResult.OK)
                    {
                        Application.Exit();
                        return;
                    }
                }
            }
            // if pirated copy then block the application
            if (!isOrigionalCopy && MessageBox.Show(HelperFunction.GetMessageById(999), HelperFunction.GetMessageById(998)) == DialogResult.OK)
            {
                Application.Exit();
                return;
            }
            */
            frmLogin login = new frmLogin();

            while (!MdiInformer.IsLogin && login.DialogResult != DialogResult.Cancel)
            {
                login.ShowDialog();
            }

            if (MdiInformer.IsLogin)
                Application.Run(new mdiMain());

            //Application.Run(new Form1());
        }
    }
}
