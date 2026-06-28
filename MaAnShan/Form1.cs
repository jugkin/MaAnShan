using MaAnShan.Pages;
using MaAnShan.Properties;
using MaAnShan.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace MaAnShan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";// 数据库的地址，名称，账号，密码

        public event EventHandler AllClick;
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("点击学习");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void menUC2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("1234");
        }



        private void menUC1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("12345");
        }

        private void menUC1_AllClick(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            HomePage homePage = new HomePage();
            this.panel2.Controls.Add(homePage);


        }

        private void menUC2_AllClick(object sender, EventArgs e)
        {
            MessageBox.Show("这是我定义的一个点击事件2");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 链接数据库
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "select menucId,menucText,menucImage,menucPage from menuc";
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            sqlConnection.Open();
            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read())
            {
                MenUC menUC = new MenUC();
                //reader[" menucId"];
                menUC.MenucText = (string)reader["menucText"];
                string menucPage = (string)reader["menucPage"]; // 提前读取
                menUC.MenucImage = GetBitmapmenUC((string)reader["menucImage"]);// 这里就是调用反射这个方法，传入字符串，如果找到就是对应的图片，没有就用默认的图片
                menUC.AllClick += (newSender, newE) =>
                {
                    // 再次根据反射，得到想要的page类型
                    LoadPage(menucPage);
                };


                flowLayoutPanel1.Controls.Add(menUC);

            }
            reader.Close();
            sqlConnection.Close();

        }
        // 通过反射来找到对应的属性，在通过属性来找到对应的对象
        public Bitmap GetBitmapmenUC(string name)
        {
            Type type = typeof(Resources);//从这个类型开始找
            PropertyInfo prop = type.GetProperty(name, BindingFlags.Static | BindingFlags.NonPublic);
            if (prop != null && prop.PropertyType == typeof(Bitmap))
            {
                return (Bitmap)prop.GetValue(null);
            }
            return Resources.home;//没有就返回默认的图片
        }
        public void LoadPage(string pageName)
        {
            // 假设所有页面类都在当前程序集
            var assembly = Assembly.GetExecutingAssembly();

            // 获取命名空间 + 类名，拼接成全限定名
            // 例如："MaAnShanTeachersCollege.HomePage"
            string fullTypeName = $"{this.GetType().Namespace}.Pages.{pageName}";

            // 根据名字找类型
            Type pageType = assembly.GetType(fullTypeName);

            if (pageType == null)
            {
                MessageBox.Show($"未找到页面类型: {fullTypeName}");
                return;
            }

            // 创建实例
            // Activator.CreateInstance 用于动态创建对象
            var page = Activator.CreateInstance(pageType) as UserControl;

            if (page == null)
            {
                MessageBox.Show($"无法创建页面实例: {pageName}");
                return;
            }

            // 将页面放入容器 (假设你有一个名为 panelMain 的 Panel 控件)
            panel2.Controls.Clear(); // 先清空之前的内容
            page.Dock = DockStyle.Fill; // 让页面填满容器
            panel2.Controls.Add(page); // 添加新页面
        }







        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            MenuPage menuPage= new MenuPage();
            panel2.Controls.Clear();
            menuPage.Dock= DockStyle.Fill;
            this.panel2.Controls.Add(menuPage);
        }
    }
}
