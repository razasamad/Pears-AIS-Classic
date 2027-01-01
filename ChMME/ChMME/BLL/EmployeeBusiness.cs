using System.Data;
using System;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class EmployeeBusiness : BaseBusiness
    {
        public static bool SaveEmployee(Employee e)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Employee,
                e.PkEmployeeId, e.EmployeeName.Trim(), e.EmployeeCode.Trim(), e.JoiningDate, e.NIC.Trim(), e.Contact.Trim(), e.Address.Trim(), e.Designation.Trim(),
                e.IsHelper);

            return affectedRows > 0;
        }

        public static bool DeleteEmployee(int employeeId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Employee, employeeId);

            return affectedRows > 0;
        }

        public static DataTable GetEmployees(string employeeCode = "", string employeeName = "", int employeeType = -1)
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Employee, employeeCode.Trim(), employeeName.Trim(), employeeType).Tables[0];

            return table;
        }
    }
}
