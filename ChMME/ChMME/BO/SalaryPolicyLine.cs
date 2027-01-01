using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Text;
using System.Xml.Linq;

namespace ChMME.BO
{
    class SalaryPolicyLine
    {
        #region Member Variables
        string _EmployeeName;
        public string EmployeeName
        {
            get { return _EmployeeName; }
            set { _EmployeeName = value; }
        }

        int _EmployeeID;
        public int EmployeeID
        {
            get { return _EmployeeID; }
            set { _EmployeeID = value; }
        }

        string _EmployeeSalary;
        public string EmployeeSalary
        {
            get { return _EmployeeSalary; }
            set { _EmployeeSalary = value; }
        }

        List<string> _EmployeesName = new List<string>();
        List<string> _EmployeesSalary = new List<string>();
        #endregion

        #region Properties
        public List<string> EmployeesName
        {
            get { return _EmployeesName; }
            set { _EmployeesName = value; }
        }

        public List<string> EmployeesSalary
        {
            get { return _EmployeesSalary; }
            set { _EmployeesSalary = value; }
        }
        #endregion

        #region Methods
        /// <summary>
        /// SetSalaryPolicy transforms Grid data into XML Format
        /// </summary>
        /// <param name="grdEmployeeSalary"></param>
        /// <returns></returns>
        public static String SetSalaryPolicy(DataGridView grdEmployeeSalary)
        {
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

        public DataTable GetSalaryPolicy(SalaryPolicyLine employeeSalary)
        {
            DataTable list = new DataTable();
            int index = 0;

            foreach (string record in employeeSalary.EmployeesName)
            {
                list.Rows.Add(record, employeeSalary.EmployeesSalary[index++]);
            }

            return list;
        }
        #endregion
    }
}
