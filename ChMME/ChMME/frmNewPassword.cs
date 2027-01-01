using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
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
            if (IsValid())
            {
                if (BaseBusiness.ChocosDb.ExecuteNonQuery(SPsName.Set_Login, HelperFunction.GetSHA1(txtNewPwd.Text)) > 0)
                    MessageBox.Show(HelperFunction.GetMessageById(995), HelperFunction.GetMessageById(994));
                Close();
            }
            else
            {
                MessageBox.Show(HelperFunction.GetMessageById(500), HelperFunction.GetMessageById(501));
                return;
            }
        }

        private void frmNewPassword_Load(object sender, EventArgs e)
        {
            txtOldPwd.Focus();
        }

        private bool IsValid()
        {
            return txtNewPwd.Text == txtConfirmPwd.Text;
        }
    }
}
