using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Text;
using System.Xml.Linq;

namespace ChMME.BO
{
    class SalaryPolicy
    {
        string _PolicyNumber;
        public string PolicyNumber
        {
            get { return _PolicyNumber; }
            set { _PolicyNumber = value; }
        }

        int _FkEmployeeID;
        public int FkEmployeeID
        {
            get { return _FkEmployeeID; }
            set { _FkEmployeeID = value; }
        }

        int _MonthlySalaryAmount;
        public int MonthlySalaryAmount
        {
            get { return _MonthlySalaryAmount; }
            set { _MonthlySalaryAmount = value; }
        }

        List<string> _EmployeeName = new List<string>();
        List<string> _EmployeeSalary = new List<string>();

        public List<string> EmployeeName
        {
            get { return _EmployeeName; }
            set { _EmployeeName = value; }
        }

        public List<string> EmployeeSalary
        {
            get { return _EmployeeSalary; }
            set { _EmployeeSalary = value; }
        }

        #region Methods
        public String SetSalaryPolicy(DataGridView grdEmployeeSalary)
        {
            //EmployeeSalaryPolicy list = new EmployeeSalaryPolicy();
            //int index = 0;

            //foreach (DataGridViewRow row in grdEmployeeSalary.Rows)
            //{
            //    list.EmployeeName[index] = Convert.ToString(row.Cells["EmployeeNameColumn"].Value);
            //    list.EmployeeSalary[index] = Convert.ToString(row.Cells["EmployeeSalaryColumn"].Value);

            //    index++;
            //}

            XElement list = new XElement("policies");

            foreach (DataGridViewRow row in grdEmployeeSalary.Rows)
            {
                string empId = Convert.ToString(row.Cells["EmployeeNameColumn"].Value);
                string sal = Convert.ToString(row.Cells["EmployeeSalaryColumn"].Value);

                if (!string.IsNullOrEmpty(empId) && !string.IsNullOrEmpty(sal))
                {
                    XElement policy = new XElement("policy",
                                            new XAttribute("EmployeeID", empId),
                                            new XAttribute("SalaryAmount", sal),
                                            new XAttribute("PolicyID", string.Empty),
                                            new XAttribute("LastUpdatedDate", string.Empty));

                    list.Add(policy);
                }
            }

            return list.ToString(SaveOptions.DisableFormatting);
        }

        public DataTable GetSalaryPolicy(SalaryPolicy employeeSalary)
        {
            DataTable list = new DataTable();
            int index = 0;

            foreach (string record in employeeSalary.EmployeeName)
            {
                list.Rows.Add(record, employeeSalary.EmployeeSalary[index++]);
            }

            return list;
        }
        #endregion
    }
}
