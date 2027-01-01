using System.Data;
using ChMME.BO;

namespace ChMME.BLL
{
    abstract class EmployeeBusiness : BaseBusiness
    {
        public static bool SaveEmployee(Employee e)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Save_Employee,
                e.PkEmployeeId,
                e.EmployeeName,
                e.EmployeeCode,
                e.JoiningDate,
                e.NIC,
                e.Contact,
                e.Address,
                e.Designation);

            return affectedRows > 0;
        }

        public static bool DeleteEmployee(int employeeId)
        {
            int affectedRows = ChocosDb.ExecuteNonQuery(SPsName.Del_Employee, employeeId);

            return affectedRows > 0;
        }

        /// <summary>
        /// Get Employee Records
        /// </summary>
        /// <param name="employeeType">By Employee Type: -1 = All Type Employee,  0 = Helper Type Employee,  1 = Operator Type Employee, 2 = All Except Operator Type</param>
        /// <param name="employeeCode">By Employee Code</param>
        /// <param name="employeeName">By Employee Name</param>
        /// <returns></returns>
        public static DataTable GetEmployees(int employeeType, string employeeCode = "", string employeeName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Employee, employeeCode.Trim(), employeeName.Trim(), employeeType).Tables[0];

            return table;
        }
    }
}
