using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using BO = ChMME.BO;

namespace ChMME
{
    public partial class frmSalary : Form
    {
        private int selectedValue;

        public frmSalary()
        {
            InitializeComponent();
        }

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ExpenseBusiness.SaveSalary(salaryDateDateTimePicker.Value, Convert.ToInt32(salariedEmployeeComboBox.SelectedValue), Convert.ToDouble(salaryAmountTextBox.Text));
                MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void frmSalary_Load(object sender, EventArgs e)
        {
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;

            try
            {
                DataTable salariedEmployeeTable = EmployeeBusiness.GetEmployees(employeeType: 2);
                DataRow row = salariedEmployeeTable.NewRow();
                row["pkEmployeeId"] = 0;
                row["EmployeeName"] = "[Select Employee]";
                salariedEmployeeTable.Rows.InsertAt(row, 0);

                salariedEmployeeBindingSource.DataSource = salariedEmployeeTable;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            ClearFields(true);
            salaryDateDateTimePicker.Focus();
        }

        private void ClearFields(bool isClearAll = false)
        {/*
            if (isClearAll)
            {
                designNameTextBox.Text =
                fabricNameTextBox.Text = string.Empty;
                operatorComboBox.SelectedIndex =
                helperComboBox.SelectedIndex = 0;

                if (billNumberComboBox.Items.Count > 0)
                    billNumberComboBox.SelectedIndex = 0;
            }

            colorCodeTextBox.Text =
            headOffTextBox.Text =
            numberOfRoundsTextBox.Text =
            sequenceTextBox.Text =
            zariTextBox.Text =
            stitchPerYardTextBox.Text =
            numberOfSuitsTextBox.Text =
            totalYardTextBox.Text =
            currentStitchTextBox.Text = string.Empty;

            if (operatorComboBox.Items.Count > 0)
                operatorComboBox.SelectedIndex = 0;
            if (helperComboBox.Items.Count > 0)
                helperComboBox.SelectedIndex = 0;*/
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

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void frmSalary_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Salary);
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                ExpenseBusiness.DeleteSalary(selectedValue);
                selectedValue = 0;
                grdSearch.Rows.RemoveAt(grdSearch.SelectedRows[0].Index);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime baseDate = salaryDateDateTimePicker.Value;

                DateTime fromDate = baseDate.AddDays(-baseDate.Day + 1);
                DateTime toDate = baseDate.AddMonths(1).AddDays(-baseDate.Day);

                grdSearch.DataSource =
                    ExpenseBusiness.GetEmployeeSalary(fromDate, toDate, Convert.ToInt32(salariedEmployeeComboBox.SelectedValue));

                if (grdSearch.Rows.Count > 0)
                {
                    grdSearch.Columns["PkSalaryId"].Visible = false;
                    SetFieldsEnable(grid: true);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                selectedValue = Convert.ToInt32(grdSearch["PkSalaryId", e.RowIndex].Value);

                SetFieldsEnable(true, true, true, true, true, true, true, true, true, true,
                    true, true, true, true, true, true, true, true, true);

                SetButtonsEnable(add: true, remove: true, save: false, search: true);
            }
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            ClearFields(true);
            SetFieldsEnable(true, true, true, true, true, true, true, true,
                true, true, true, true, true, true, true, true, true, true, true);
            SetButtonsEnable(save: true, search: true);
        }
    }
}
