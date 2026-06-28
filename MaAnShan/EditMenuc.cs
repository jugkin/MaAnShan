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
    public partial class EditMenuc : Form
    {
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";// 数据库的地址，名称，账号，密码
        MenuPage currentpage { get; set; }
        int currentmenucid { get; set; }
        public EditMenuc(MenuPage menuPage, string menucid)
        {
            currentpage = menuPage;
            currentmenucid = Convert.ToInt32(menucid);
            InitializeComponent();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            string menuctxt = txtmenutext.Text;
            string menuciamge = txtmenuimage.Text;
            string menucpicture = txtmenupage.Text;
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "update menuc set menuctext=@text,menucimage=@image,menucpage=@page where menucid=@id ";
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@text", menuctxt);
            sqlCommand.Parameters.AddWithValue("@image",menuciamge);
            sqlCommand.Parameters.AddWithValue("@page",menucpicture );
            sqlCommand.Parameters.AddWithValue("@id", currentmenucid);
            sqlCommand.ExecuteNonQuery();
            currentpage.loadmenu();
            this.Close();
        }

        private void EditMenuc_Load(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "select menuctext,menucimage,menucpage from menuc where menucid=@id";
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlCommand.Parameters.AddWithValue("@id", currentmenucid);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read())
            {
                txtmenutext.Text = (string)reader["menuctext"];
                txtmenuimage.Text = (string)reader["menucimage"];
                txtmenupage.Text = (string)reader["menucpage"];
            }
        }
    }
}
