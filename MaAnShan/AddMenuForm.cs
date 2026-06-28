using MaAnShan.Pages;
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

    public partial class AddMenuForm : Form
    {
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";// 数据库的地址，名称，账号，密码

        MenuPage currentpage { get; set; }
        public AddMenuForm( MenuPage menuPage)
        {
            currentpage = menuPage;

            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {//添加对应数据
            string menucText=txtmenutext.Text;
            string menucImage = txtmenuimage.Text;
            string menucPage = txtmenupage.Text;
            if (string.IsNullOrEmpty(menucText)) {
                MessageBox.Show("填写菜单名称");
                return;
            }
            if (string.IsNullOrEmpty(menucImage))
            {
                MessageBox.Show("填写菜单图片名称");
            }
            if (string.IsNullOrEmpty(menucPage))
            {
                MessageBox.Show("填写菜单页面名称");
            }
            SqlConnection sqlConnection=new SqlConnection(stringconnection);
            string sql = "insert into menuc(menuctext,menucimage,menucpage) values(@menuctext,@menucimage,@menucpage)";
            sqlConnection.Open();
            SqlCommand sqlCommand=new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@menuctext",menucText);
            sqlCommand.Parameters.AddWithValue("@menucimage", menucImage);
            sqlCommand.Parameters.AddWithValue("@menucpage", menucPage);
            sqlCommand.ExecuteNonQuery();
            MessageBox.Show("数据添加完成");
            this.Close();//页面关闭
                         // 需要重新调用mengpage界面重新加载页面
            currentpage.loadmenu();
        }
    }
}
