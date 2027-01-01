using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void lnklblReset_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            (new frmNewPassword()).ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            object loginDate = BaseBusiness.ChocosDb.ExecuteScalar(SPsName.Get_Login, txtLoginId.Text, HelperFunction.GetSHA1(txtPassword.Text));

            if (loginDate != null)
            {
                MdiInformer.LastLoginDate = Convert.ToDateTime(loginDate);
                MdiInformer.IsLogin = true;
                Close();
            }
            else
            {
                MessageBox.Show(HelperFunction.GetMessageById(981), HelperFunction.GetMessageById(980));
                MdiInformer.IsLogin = false;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtLoginId.Focus();
        }
    }
}
