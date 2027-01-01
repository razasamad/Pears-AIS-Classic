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

        public static DataTable GetEmployees(int employeeType, string employeeCode = "", string employeeName = "")
        {
            DataTable table =
                ChocosDb.ExecuteDataSet(SPsName.Get_Employee, employeeCode.Trim(), employeeName.Trim(), employeeType).Tables[0];

            return table;
        }
    }
}
