using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaAnShan
{
    public class DataManger
    {
        private static string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";
        public static List<Employee> GetAllEmployee()
        {
            List<Employee> list = new List<Employee>();
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "select Employeeid, EmployeeName, EmployeePassword, EmployeeCount,RoleID ,EmployeeWork, EmployeeAddress from employee";
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Employee()
                {
                    EmployeeId = (int)reader["Employeeid"],
                    EmployeeName = (string)reader["EmployeeName"],
                    EmployeeCount = (string)reader["EmployeeCount"],
                    EmployeePassword = (string)reader["EmployeePassword"],
                    RoleId = (int)reader["RoleID"],
                    EmployeeWork = (string)reader["EmployeeWork"],
                    EmployeeAddress = (string)reader["EmployeeAddress"],
                });
            }
            reader.Close();
            sqlConnection.Close();
            return list;
        }
        
    }
}
