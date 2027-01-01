using System;
using System.Data;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using System.Linq;

namespace ChMME
{
    public partial class frmSalaryPaymentPolicy : Form
    {
        public frmSalaryPaymentPolicy()
        {
            InitializeComponent();
        }

        #region Events
        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            grdEmployeeSalary.EndEdit();

            try
            {
                using (TransactionScope tran = new TransactionScope())
                {
                    if (SalaryPaymentPolicyBusiness.SaveSalaryPaymentPolicy(policyNumberTextBox.Text, SalaryPolicyLine.SetSalaryPolicy(grdEmployeeSalary)))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                    tran.Complete();
                }

                SetButtonsEnable(add: true, search: true);
            }

            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmPolicy_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;

            employeeBindingSource.DataSource = EmployeeBusiness.GetEmployees(-1);
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            salaryPolicyBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, false);
            SetButtonsEnable(save: true, search: true);

            policyNumberTextBox.Text = BaseBusiness.GenerateCode("PLN", "SalaryPaymentPolicy");
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (salaryPolicyBindingSource.Position > -1 && salaryPolicyBindingSource.Current != null)
                {
                    salaryPolicyBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)salaryPolicyBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == DialogResult.Yes &&
                        SalaryPaymentPolicyBusiness.DeleteSalaryPaymentPolicy(int.Parse(row["PkSalaryPaymentPolicyID"].ToString())))
                    {
                        salaryPolicyBindingSource.RemoveCurrent();
                        MessageBox.Show(HelperFunction.GetMessageById(101), HelperFunction.GetMessageById(991));
                    }

                    ClearFields(true);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            salaryPolicyBindingSource.EndEdit();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);

            try
            {
                DataTable table = SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicy(policyNumberTextBox.Text);

                if (table.Rows.Count > 0)
                {
                    try
                    { salaryPolicyBindingSource.DataSource = null; }
                    catch
                    { }

                    salaryPolicyBindingSource.DataSource = table;

                    SetFieldsEnable(grid: true);
                }
                else
                {
                    SetFieldsEnable();
                }
            }
            catch (Exception exp)
            { MessageBox.Show(exp.Message); }
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                salaryPolicyBindingSource.Position = grdSearch.SelectedRows[0].Index;

                try
                {
                    salaryPolicyLineBindingSource.DataSource =
                        SalaryPaymentPolicyBusiness.GetSalaryPaymentPolicyLine(Convert.ToInt32((salaryPolicyBindingSource.Current as DataRowView)["PkSalaryPaymentPolicyID"]));
                }
                catch { }

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);
            }
        }
        #endregion

        #region Method
        private string SetFilter()
        {
            string filter = "";

            return (filter.ToString() != string.Empty) ? filter.ToString() : null;
        }

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void SetFieldsEnable(bool partyName = true, bool designName = true, bool fabricName = true, bool operatorCombo = true,
            bool helperCombo = true, bool designStitch = false, bool colorCode = false, bool description = false, bool previousStitch = false,
            bool headOff = false, bool numberOfRounds = false, bool sequence = false, bool zari = false, bool stitchYard = false,
            bool suits = false, bool totalYard = false, bool totalStitch = false, bool currentStitch = false, bool grid = false)
        {/*
            partyNameCombobox.Enabled = partyName;
            designNameTextBox.Enabled = designName;
            fabricNameTextBox.Enabled = fabricName;
            cboOperator.Enabled = operatorCombo;
            cboHelper.Enabled = helperCombo;
            designStitchTextBox.Enabled = designStitch;
            colorCodeTextBox.Enabled = colorCode;
            descriptionTextBox.Enabled = description;
            headOffTextBox.Enabled = headOff;
            numberOfRoundsTextBox.Enabled = numberOfRounds;
            sequenceTextBox.Enabled = sequence;
            zariTextBox.Enabled = zari;
            stitchYardTextBox.Enabled = stitchYard;
            suitsTextBox.Enabled = suits;
            totalYardTextBox.Enabled = totalYard;
            totalStitchTextBox.Enabled = totalStitch;
            currentStitchTextBox.Enabled = currentStitch;*/

            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {
            policyNumberTextBox.Text =
            string.Empty;
        }
        #endregion

        private void grdEmployeeSalary_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
    }
}
