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
    public partial class EditEmployee : Form
    {
        public event EventHandler OnDataChanged;
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";// 数据库的地址，名称，账号，密码

        public int currentemployeeid { get; set; }
        public EditEmployee(string employeeid)
        {
            currentemployeeid = Convert.ToInt32(employeeid);
            InitializeComponent();
            comboBox1.DataSource = Enum.GetValues(typeof(RoleEnum));
            // RoleEnum selected = (RoleEnum)comboBox1.SelectedItem;表示如何展示枚举
            //int value = (int)selected;
        }

        private void EditEmployee_Load(object sender, EventArgs e)
        {
       
            SqlConnection sqlConnection= new SqlConnection(stringconnection);
            sqlConnection.Open();
            string sql = "select employeename,employeepassword,employeecount,roleid,employeework,employeeaddress from employee where employeeid=@id";
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@id",currentemployeeid);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read()) {
                textBox1.Text = (string)reader["employeename"];
                textBox2.Text= (string)reader["employeepassword"];
                textBox3.Text= (string)reader["employeecount"]; 
                textBox4.Text= (string)reader["employeework"];
                textBox5.Text= (string)reader["employeeaddress"];
                int roleId = Convert.ToInt32(reader["RoleId"]);
                if (Enum.IsDefined(typeof(RoleEnum), roleId))
                {
                    comboBox1.SelectedItem = (RoleEnum)roleId;
                }
                else
                {
                    // 如果数据库存了非法值，默认选第一项或留空
                    comboBox1.SelectedIndex = 1; // 默认学生
                }


            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            sqlConnection.Open();
            string sql = "update employee set employeename=@name,employeepassword=@password,RoleId=@roleid,employeecount=@count,employeework=@work,employeeaddress=@address where employeeid=@id";
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@name", textBox1.Text);
            sqlCommand.Parameters.AddWithValue("@password", textBox2.Text);
            sqlCommand.Parameters.AddWithValue("@roleid", comboBox1.SelectedItem);
            sqlCommand.Parameters.AddWithValue("@count", textBox3.Text);
            sqlCommand.Parameters.AddWithValue("@work", textBox4.Text);
            sqlCommand.Parameters.AddWithValue("@address", textBox5.Text);
            sqlCommand.Parameters.AddWithValue("@id", currentemployeeid);
            sqlCommand.ExecuteNonQuery();
            MessageBox.Show("修改完成");
            OnDataChanged?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
