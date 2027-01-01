using System;
using System.Data;
using System.Windows.Forms;
using ChMME.BLL;
using ChMME.BO;
using ChMME.UserControls;

namespace ChMME
{
    public partial class frmEmployee : Form
    {
        private frmSearch searchWindow;

        public frmEmployee()
        {
            InitializeComponent();

            _ucControlStrip = new ucTopControlsStrip("Employee", AddRecord, SaveRecord, SearchRecord, pnlTopControls);
        }

        private void frmEmployee_FormClosing(object sender, FormClosingEventArgs e)
        {
            MdiInformer.CloseWindow(MdiInformer.Windows.Employee);
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            HelperFunction.SetSearchControlColor(employeeCodeTextBox, employeeNameTextBox);
            helpHandler.ClearControls();
            WindowState = FormWindowState.Maximized;

            designationComboBox.SelectedIndex = 0;
        }

        #region Core
        protected override void AddRecord()
        {
            employeeBindingSource.SuspendBinding();
            helpHandler.ClearControls();
            employeeCodeTextBox.Text = BaseBusiness.GenerateCode("Emp", "Employee");
        }

        protected override void SaveRecord()
        {
            try
            {
                Employee emp = new Employee();

                // update
                if (employeeBindingSource.Position > -1 && employeeBindingSource.Current != null)
                {
                    employeeBindingSource.EndEdit();
                    DataRowView row = (DataRowView)employeeBindingSource.Current;

                    emp.PkEmployeeId = searchWindow.SelectedKeyID;
                    emp.Contact = row["Contact"].ToString();
                    emp.Designation = designationComboBox.SelectedItem.ToString();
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
                    emp.Designation = designationComboBox.SelectedItem.ToString();
                    emp.Address = addressTextBox.Text;
                    emp.EmployeeCode = employeeCodeTextBox.Text;
                    emp.EmployeeName = employeeNameTextBox.Text;
                    emp.JoiningDate = DateTime.Parse(joiningDateDateTimePicker.Text);
                    emp.NIC = nICTextBox.Text;

                    if (EmployeeBusiness.SaveEmployee(emp))
                        MessageBox.Show(HelperFunction.GetMessageById(100), HelperFunction.GetMessageById(990));
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        protected override void SearchRecord()
        {
            employeeBindingSource.EndEdit();
            employeeBindingSource.ResumeBinding();

            helpHandler.ClearControls();

            try
            {
                searchWindow = new frmSearch("Employee", EmployeeBusiness.GetEmployees(-1, employeeCodeTextBox.Text, employeeNameTextBox.Text), BusinessGenerics.enmDBTable.Employee);
                searchWindow.ShowDialog();


                // if any record is selected
                if (searchWindow.SelectedKeyID > 0)
                {
                    _ucControlStrip.SetToUpdateMode();

                    employeeBindingSource.DataSource = searchWindow.DataSource;
                    employeeBindingSource.Position = searchWindow.SearchGrid.Grid.SelectedRows[0].Index;
                    designationComboBox.SelectedIndex = designationComboBox.Items.IndexOf(((DataRowView)employeeBindingSource.Current)["Designation"]);
                }
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
                _ucControlStrip.AllowToMaintainControlStatus();
            }
        }
        #endregion

        #region Method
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
        #endregion
    }
}