using MaAnShan.Properties;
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

namespace MaAnShan.Pages
{
    public partial class MenuPage : UserControl
    {
        private string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";// 数据库的地址，名称，账号，密码
        public MenuPage()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void MenuPage_Load(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "select menucId,menucText,menucImage,menucPage from menuc";
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(sql, sqlConnection);
            SqlDataReader reader = sqlCommand.ExecuteReader();
            List<Menuc> listmenuc = new List<Menuc>();
            while (reader.Read())
            {
                listmenuc.Add(new Menuc()
                {
                    menucId = (int)reader["menucId"],
                    menucText = (string)reader["menucText"],
                    menucImage = (string)reader["menucImage"],
                    menucPage = (string)reader["menucPage"]
                });
            }
            this.dataGridView1.DataSource = listmenuc;
        }

        private void btnAddmenu_Click(object sender, EventArgs e)
        {// 打开添加菜单的页面
            AddMenuForm addMenuForm = new AddMenuForm(this);
            addMenuForm.ShowDialog();
        }

        public void loadmenu()
        { // 刷新界面
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            string sql = "select menucId,menucText,menucImage,menucPage from menuc";
            SqlCommand sqlCommand= new SqlCommand(sql, sqlConnection);
            sqlConnection.Open();
            List<Menuc> listmenuc = new List<Menuc>();
            SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read()) {
                listmenuc.Add(new Menuc()
                {
                    menucId = (int)reader["menucId"],
                    menucText = (string)reader["menucText"],
                    menucImage = (string)reader["menucImage"],
                    menucPage = (string)reader["menucPage"]
                });
            }
            this.dataGridView1.DataSource = listmenuc;
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["ColOperation"].Index && e.RowIndex >= 0)
            {
                e.PaintBackground(e.ClipBounds, true);

                // 定义小图标尺寸（例如 16x16）
                int iconSize = 16;      // 您可以根据需要调整，如14、18等
                int spacing = 6;        // 两个图标之间的间距

                Image editIcon = Resources.edit;
                Image deleteIcon = Resources.delete;

                // 计算总宽度和起始位置
                int totalWidth = iconSize * 2 + spacing;
                int startX = e.CellBounds.Left + (e.CellBounds.Width - totalWidth) / 2;
                int y = e.CellBounds.Top + (e.CellBounds.Height - iconSize) / 2;

                // 绘制编辑图标（缩小至 iconSize x iconSize）
                e.Graphics.DrawImage(editIcon, new Rectangle(startX, y, iconSize, iconSize));
                // 绘制删除图标
                e.Graphics.DrawImage(deleteIcon, new Rectangle(startX + iconSize + spacing, y, iconSize, iconSize));
                e.Handled = true;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 只处理操作列，且行索引有效（排除列头）
            if (e.ColumnIndex != dataGridView1.Columns["ColOperation"].Index || e.RowIndex < 0)
                return;
            int IconSize=16;
            int IconSpacing = 6;
            // 获取当前单元格的显示矩形（相对于 DataGridView 客户区）
            Rectangle cellRect = dataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);

            // 使用与绘制完全相同的计算方法，得到两个图标的点击区域
            int totalWidth = IconSize * 2 + IconSpacing;
            int startX = cellRect.Left + (cellRect.Width - totalWidth) / 2;
            int y = cellRect.Top + (cellRect.Height - IconSize) / 2;

            Rectangle editRect = new Rectangle(startX, y, IconSize, IconSize);
            Rectangle deleteRect = new Rectangle(startX + IconSize + IconSpacing, y, IconSize, IconSize);

            // 获取鼠标点击位置（屏幕坐标转 DataGridView 客户区坐标）
            Point clickPoint = dataGridView1.PointToClient(Cursor.Position);
            string menucid = dataGridView1.Rows[e.RowIndex].Cells["menucId"].Value.ToString();
            // 判断点击落在哪个区域
            if (editRect.Contains(clickPoint))
            {
               EditMenuc editMenuc= new EditMenuc(this, menucid);
                editMenuc.ShowDialog();
            }
            else if (deleteRect.Contains(clickPoint))
            {
              DialogResult result=MessageBox.Show("是否要删除这行数据","删除警告提醒",MessageBoxButtons.YesNo);
                if (result != DialogResult.Yes)
                    return;
                // 删除数据
                SqlConnection sqlConnection = new SqlConnection(stringconnection);
                string sql = "delete from menuc where menucid=@id";
                sqlConnection.Open();
                SqlCommand sqlCommand=new SqlCommand(sql, sqlConnection);
                int id = Convert.ToInt32(menucid);
                sqlCommand.Parameters.AddWithValue("@id",id);
                sqlCommand.ExecuteNonQuery();
                loadmenu();
            }
        }
       


    }
}
