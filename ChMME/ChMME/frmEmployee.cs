using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;

namespace ChMME
{
    public partial class frmEmployee : Form
    {
        public frmEmployee()
        {
            InitializeComponent();
        }

        private void FillCombo()
        {
            string[] items = { "Operator", "Helper", "Manager", "Others" };
            ComboboxItem cbitem = new ComboboxItem();

            foreach (var item in items)
            {
                cbitem.Value = cbitem.Text = item;
                designationComboBox.Items.Add(cbitem);
            }
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            ClearFields(true);
            SetFieldsEnable();
            SetButtonsEnable(add: true, search: true);
            WindowState = FormWindowState.Maximized;
            grdSearch.DataSource = employeeBindingSource;

            designationComboBox.SelectedIndex = 0;
        }

        private void tsbtnAdd_Click(object sender, EventArgs e)
        {
            employeeBindingSource.SuspendBinding();
            ClearFields(true);
            SetFieldsEnable(false, true, true, true, true, true);
            SetButtonsEnable(save: true, search: true);
            employeeCodeTextBox.Text = GenerateCode();
        }

        private void tsbtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (employeeBindingSource.Position > -1 && employeeBindingSource.Current != null)
                {
                    employeeBindingSource.Position = grdSearch.SelectedRows[0].Index;
                    DataRowView row = (DataRowView)employeeBindingSource.Current;

                    if (MessageBox.Show(HelperFunction.GetMessageById(103), HelperFunction.GetMessageById(993), MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes &&
                        EmployeeBusiness.DeleteEmployee(int.Parse(row["PkEmployeeId"].ToString())))
                    {
                        employeeBindingSource.RemoveCurrent();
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

        private void tsbtnSave_Click(object sender, EventArgs e)
        {
            if (IsProperlyValidate())
            {
                try
                {
                    Employee emp = new Employee();

                    // update
                    if (employeeBindingSource.Position > -1 && employeeBindingSource.Current != null)
                    {
                        employeeBindingSource.EndEdit();
                        employeeBindingSource.Position = grdSearch.SelectedRows[0].Index;
                        DataRowView row = (DataRowView)employeeBindingSource.Current;

                        emp.PkEmployeeId = Convert.ToInt32(row["PkEmployeeId"]);
                        emp.Contact = row["Contact"].ToString();
                        emp.Designation = designationComboBox.SelectedText;
                        emp.Address = row["Address"].ToString();
                        emp.EmployeeCode = row["EmployeeCode"].ToString();
                        emp.EmployeeName = row["EmployeeName"].ToString();
                        emp.JoiningDate = DateTime.Parse(row["JoiningDate"].ToString());
                        emp.NIC = row["NIC"].ToString();

                        if (EmployeeBusiness.SaveEmployee(emp))
                            MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                    }
                    // insert
                    else
                    {
                        emp.PkEmployeeId = -1;

                        emp.Contact = contactTextBox.Text;
                        emp.Designation = designationComboBox.SelectedText;
                        emp.Address = addressTextBox.Text;
                        emp.EmployeeCode = employeeCodeTextBox.Text;
                        emp.EmployeeName = employeeNameTextBox.Text;
                        emp.JoiningDate = DateTime.Parse(joiningDateDateTimePicker.Text);
                        emp.NIC = nICTextBox.Text;

                        if (EmployeeBusiness.SaveEmployee(emp))
                            MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));

                        tsbtnAdd_Click(sender, e);
                    }
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void tsbtnSearch_Click(object sender, EventArgs e)
        {
            employeeBindingSource.EndEdit();
            employeeBindingSource.ResumeBinding();

            ClearFields();
            SetButtonsEnable(search: true, add: true, save: true, remove: true);
            DataTable table = EmployeeBusiness.GetEmployees(-1, employeeCodeTextBox.Text, employeeNameTextBox.Text);

            if (table.Rows.Count > 0)
            {
                employeeBindingSource.Filter = SetFilter();

                try
                {
                    employeeBindingSource.DataSource = null;
                }
                catch
                { }

                employeeBindingSource.DataSource = table;

                grdSearch.DataSource = employeeBindingSource;
                grdSearch.Columns[0].Visible = false;
                SetFieldsEnable(grid: true);
            }
            else
            {
                SetFieldsEnable();
            }
        }

        private void grdSearch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (grdSearch.SelectedRows.Count > 0 && e.RowIndex >= 0)
            {
                employeeBindingSource.Position = grdSearch.SelectedRows[0].Index;
                designationComboBox.SelectedIndex =
                    designationComboBox.Items.IndexOf(((DataRowView)employeeBindingSource.Current)["Designation"]);

                employeeCodeTextBox.DataBindings.DefaultDataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged;
                SetFieldsEnable(false, true, true, true, true, true, true);
            }
        }

        #region Method
        private string SetFilter()
        {
            StringBuilder filter = new StringBuilder();
            bool isConcatenate = false;

            if (employeeCodeTextBox.Text != string.Empty)
            {
                filter.Append(string.Format("EmployeeCode = '{0}'", employeeCodeTextBox.Text));
                isConcatenate = true;
            }
            if (employeeNameTextBox.Text != string.Empty)
            {
                if (isConcatenate == true) filter.Append("AND ");
                filter.Append(string.Format("EmployeeName like '%{0}%'", employeeNameTextBox.Text));
            }

            return (filter.ToString() != string.Empty) ? filter.ToString() : null;
        }

        private bool IsProperlyValidate()
        {
            bool isProperlyValidate = true;

            return isProperlyValidate;
        }

        private void SetButtonsEnable(bool add = false, bool remove = false, bool save = false, bool search = false)
        {
            tsbtnAdd.Enabled = add;
            tsbtnDelete.Enabled = remove;
            tsbtnSave.Enabled = save;
            tsbtnSearch.Enabled = search;
        }

        private void SetFieldsEnable(bool code = true, bool designation = false, bool contact = false, bool address = false, bool joining = false, bool nic = false, bool grid = false)
        {
            employeeCodeTextBox.Enabled = code;
            designationComboBox.Enabled = designation;
            contactTextBox.Enabled = contact;
            addressTextBox.Enabled = address;
            joiningDateDateTimePicker.Enabled = joining;
            nICTextBox.Enabled = nic;
            gbSearchResult.Visible = grid;
        }

        private void ClearFields(bool isClearAll = false)
        {
            if (isClearAll)
            {
                employeeCodeTextBox.Text =
                employeeNameTextBox.Text = string.Empty;
            }

            contactTextBox.Text =
            addressTextBox.Text =
            joiningDateDateTimePicker.Text =
            nICTextBox.Text = string.Empty;

            designationComboBox.SelectedIndex = 1;
        }

        private string GenerateCode()
        {
            string id = string.Empty;
            int ind = 1;
            //int removeChar = 4;

            for (int i = 0; i < 2; i++)
            {
                id += (Guid.NewGuid().ToString().Split('-'))[ind++];
            }

            //return id.Remove(id.Length - removeChar, removeChar).ToUpper();
            return id.ToUpper();
        }
        #endregion

        private void frmEmployee_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Employee);
        }

        private void tsbtnClear_Click(object sender, EventArgs e)
        {
            ClearFields(true);
        }
    }
}