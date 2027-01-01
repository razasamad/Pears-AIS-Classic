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

        double _EmployeeSalary;
        public double EmployeeSalary
        {
            get { return _EmployeeSalary; }
            set { _EmployeeSalary = value; }
        }

        List<string> _EmployeesName = new List<string>();
        List<double> _EmployeesSalary = new List<double>();
        #endregion

        #region Properties
        public List<string> EmployeesName
        {
            get { return _EmployeesName; }
            set { _EmployeesName = value; }
        }

        public List<double> EmployeesSalary
        {
            get { return _EmployeesSalary; }
            set { _EmployeesSalary = value; }
        }
        #endregion

        #region Methods
        /// <summary>
        /// SetSalaryPolicy transforms Grid data into XML Format
        /// </summary>
        /// <param name="lines"></param>
        /// <returns></returns>
        public static String SetSalaryPolicy(IEnumerable<SalaryPolicyLine> lines)
        {
            XElement list = new XElement("policies");

            foreach (SalaryPolicyLine record in lines)
            {
                XElement policy = new XElement("policy",
                                        new XAttribute("EmployeeID", record.EmployeeID),
                                        new XAttribute("SalaryAmount", record.EmployeeSalary),
                                        new XAttribute("PolicyID", string.Empty));

                list.Add(policy);
            }

            return list.ToString(SaveOptions.DisableFormatting);
        }

        public DataTable GetSalaryPolicy(SalaryPolicyLine policyLine)
        {
            DataTable list = new DataTable();

            for (int index = 0; index < policyLine.EmployeesName.Count; index++)
            {
                list.Rows.Add(policyLine.EmployeeID, policyLine.EmployeesName, policyLine.EmployeesSalary[index++]);
            }

            return list;
        }
        #endregion
    }
}
