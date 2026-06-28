using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaAnShan
{
    public partial class LoginForm : Form
    {
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string count = textcount.Text;
            string password = textpassword.Text;
            if (string.IsNullOrWhiteSpace(count))
            {
                MessageBox.Show("用户名不能为空，请重新输入。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textcount.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("密码不能为空，请重新输入。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textpassword.Focus();
                return;
            }
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            sqlConnection.Open();
            string sql1 = "select count(*) from  employee where employeecount=@count and employeepassword=@password ";
            string sql2 = "select * from employee where employeecount=@count and employeepassword=@password";
            SqlCommand sqlCommand = new SqlCommand(sql1, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@count", count);
            sqlCommand.Parameters.AddWithValue("@password", password);
            object result = sqlCommand.ExecuteScalar();
            if ((int)result > 0)
            {
                SqlCommand commabd = new SqlCommand(sql2, sqlConnection);
                commabd.Parameters.AddWithValue("@count", count);
                commabd.Parameters.AddWithValue("@password", password);
                SqlDataReader reader = commabd.ExecuteReader();

                while (reader.Read())
                {
                    Employee employee = new Employee();
                    employee.EmployeeId = (int)reader["employeeid"];
                    employee.EmployeeName = (string)reader["employeename"];
                    employee.EmployeeCount = (string)reader["employeecount"];
                    employee.EmployeePassword = (string)reader["employeepassword"];
                    employee.EmployeeWork = (string)reader["employeework"];
                    employee.EmployeeAddress = (string)reader["employeeaddress"];
                    GlobalClass.Instance.currentemployee = employee;

                }

                MessageBox.Show("登录成功", "提示");
                LoginForm.ActiveForm.Hide();
                Form1 form1 = new Form1();
                form1.Show();

            }
            else
            {

                MessageBox.Show("用户名或密码错误，请重新输入。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }


        }
    }
}
