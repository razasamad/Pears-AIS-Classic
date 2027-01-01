using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Data;
using ChMME.BLL;

namespace ChMME
{
    public partial class frmNewPassword : Form
    {
        public frmNewPassword()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValid() && ConfirmOldPassword())
            {
                if (BaseBusiness.ChocosDb.ExecuteNonQuery(SPsName.Set_Login, HelperFunction.GetSHA1(txtNewPwd.Text)) > 0)
                    MessageBox.Show(HelperFunction.GetMessageById(995), HelperFunction.GetMessageById(994));
                Close();
            }
            else
            {
                return;
            }
        }

        private void frmNewPassword_Load(object sender, EventArgs e)
        {
            txtOldPwd.Focus();
        }

        private bool ConfirmOldPassword()
        {
            bool ret;
            object password = BaseBusiness.ChocosDb.ExecuteScalar(CommandType.Text, "Select Password From Login");

            if (password.ToString() == HelperFunction.GetSHA1(txtOldPwd.Text))
                ret = true;
            else
            {
                ret = false;
                MessageBox.Show(HelperFunction.GetMessageById(550));
            }

            return ret;
        }

        private bool IsValid()
        {
            bool ret;

            if (txtNewPwd.Text == txtConfirmPwd.Text)
                ret = true;
            else
            {
                ret = false;
                MessageBox.Show(HelperFunction.GetMessageById(500), HelperFunction.GetMessageById(501));
            }

            return ret;
        }
    }
}
