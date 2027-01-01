using System;

namespace ChMME.BO
{
    class Employee
    {
        private int _pkEmployeeId;

        public int PkEmployeeId
        {
            get { return _pkEmployeeId; }
            set { _pkEmployeeId = value; }
        }

        private bool _isHelper;

        public bool IsHelper
        {
            get { return _isHelper; }
            set { _isHelper = value; }
        }

        private string _EmployeeName;

        public string EmployeeName
        {
            get { return _EmployeeName; }
            set { _EmployeeName = value; }
        }
        private string _EmployeeCode;

        public string EmployeeCode
        {
            get { return _EmployeeCode; }
            set { _EmployeeCode = value; }
        }
        private DateTime _JoiningDate;

        public DateTime JoiningDate
        {
            get { return _JoiningDate; }
            set { _JoiningDate = value; }
        }
        private string _NIC;

        public string NIC
        {
            get { return _NIC; }
            set { _NIC = value; }
        }
        private string _Contact;

        public string Contact
        {
            get { return _Contact; }
            set { _Contact = value; }
        }
        private string _Address;

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }
        private string _Designation;

        public string Designation
        {
            get { return _Designation; }
            set { _Designation = value; }
        }

    }
}
