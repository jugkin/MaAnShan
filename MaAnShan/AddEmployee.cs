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
    public partial class AddEmployee : Form
    {
        public event EventHandler OnDataChanged;
        private  string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";//数据库的地址
        public AddEmployee()
        {
            InitializeComponent();
            comboBox1.DataSource = Enum.GetValues(typeof(RoleEnum));
            comboBox1.SelectedIndex = -1;
            // RoleEnum selected = (RoleEnum)comboBox1.SelectedItem;表示如何展示枚举
            //int value = (int)selected;


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string name = textBox1.Text;
            string count = textBox2.Text;
            string password = textBox3.Text;
            string work = textBox4.Text;
            string address = textBox5.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("输入名称");
                return;
            }
            if (string.IsNullOrEmpty(count))
            {
                MessageBox.Show("输入账号");
                return;

            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("输入密码");
                return;
            }
            if (string.IsNullOrEmpty(work))
            {
                MessageBox.Show("输入工作");
                return;
            }
            if (string.IsNullOrEmpty(address))
            {
                MessageBox.Show("输入地址");
                return;
            }
            string sql = "insert into employee(employeename,employeecount,employeepassword,roleid,employeework,employeeaddress) values(@name,@count,@password,@roleid,@work,@address)";
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            sqlConnection.Open();
            SqlCommand sqlCommand=new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@name", name);
            sqlCommand.Parameters.AddWithValue ("@count", count);
            sqlCommand.Parameters.AddWithValue("@password",password);
            sqlCommand.Parameters.AddWithValue("@roleid", comboBox1.SelectedItem);
            sqlCommand.Parameters.AddWithValue("@work", work);
            sqlCommand.Parameters.AddWithValue("@address",address);
            sqlCommand.ExecuteNonQuery();
            MessageBox.Show("添加完毕");
            OnDataChanged?.Invoke(this, EventArgs.Empty);
            this.Close();
            



           
            
            




        }
    }
}
