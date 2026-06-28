using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaAnShan.Pages
{
  
    public partial class PersonnelPage : UserControl
    {
        public event EventHandler OnDataChanged;

        private  string stringconnection = "Server=.;DataBase=MaAnShan;Uid=sa;password=123456";

        public PersonnelPage()
        {
            InitializeComponent();
            LoadData();
           
        }

        private void PersonnelPage_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEmployee addEmployee = new AddEmployee();
            // 订阅事件
            addEmployee.OnDataChanged += AddEmployee_OnDataChanged;
            addEmployee.ShowDialog(); // 使用 ShowDialog 可以阻塞，直到窗体关闭

        }

        public  void LoadData() {
            List<Employee> list = DataManger.GetAllEmployee();
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.DataSource = null;
            this.dataGridView1.DataSource = list;

        }
        // 事件处理方法
        private void AddEmployee_OnDataChanged(object sender, EventArgs e)
        {

            // 刷新当前 PersonnelPage 的数据
            LoadData();
            
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != dataGridView1.Columns.Count - 1 || e.RowIndex < 0)
                return;

            // 只绘制背景，不绘制默认内容（这样可以去掉文本）
            e.PaintBackground(e.ClipBounds, true);
            // e.PaintContent(e.ClipBounds); // 注释掉这行，不绘制文本

            int imgWidth = 16;
            int imgHeight = 16;
            int spacing = 10;
            int totalWidth = imgWidth * 2 + spacing;

            // 靠左显示，左边距设为 10 像素
            int leftMargin = 10;
            int startX = e.CellBounds.X + leftMargin;
            int centerY = e.CellBounds.Y + (e.CellBounds.Height - imgHeight) / 2;

            Image editImg = Properties.Resources.edit;
            Image deleteImg = Properties.Resources.delete;

            Rectangle editRect = new Rectangle(startX, centerY, imgWidth, imgHeight);
            e.Graphics.DrawImage(editImg, editRect);

            Rectangle deleteRect = new Rectangle(startX + imgWidth + spacing, centerY, imgWidth, imgHeight);
            e.Graphics.DrawImage(deleteImg, deleteRect);

            e.Handled = true;
        }

        // 点击事件（仍用 CellClick，但更推荐 CellMouseClick）
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != dataGridView1.Columns.Count - 1 || e.RowIndex < 0)
                return;

            // 获取点击的单元格区域（用于判断图标点击）
            Point screenPos = Control.MousePosition;
            Point clientPos = dataGridView1.PointToClient(screenPos);
            Rectangle cellBounds = dataGridView1.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            int imgWidth = 16, imgHeight = 16, spacing = 10, leftMargin = 10;
            int startX = cellBounds.X + leftMargin;
            int centerY = cellBounds.Y + (cellBounds.Height - imgHeight) / 2;
            Rectangle editRect = new Rectangle(startX, centerY, imgWidth, imgHeight);
            Rectangle deleteRect = new Rectangle(startX + imgWidth + spacing, centerY, imgWidth, imgHeight);

            // 获取当前行的“序号”列值（主键）
            // 假设列名为 "SerialNumber"，请根据实际列名修改
            string serialValue = dataGridView1.Rows[e.RowIndex].Cells["EmployeeId"].Value?.ToString();
            if (string.IsNullOrEmpty(serialValue))
                return;  // 或者处理异常

            if (editRect.Contains(clientPos))
            {
                EditRow(serialValue);   // 传递序号（字符串或转为int）
            }
            else if (deleteRect.Contains(clientPos))
            {
                DeleteRow(serialValue); // 传递序号
            }
        }

        private void EditRow(string serial)
        {
            string employeeid = serial;
            EditEmployee editEmployee=new EditEmployee(employeeid);
            editEmployee.OnDataChanged += AddEmployee_OnDataChanged;
            editEmployee.ShowDialog();
        }

        private void DeleteRow(string serial)
        {
            DialogResult result = MessageBox.Show($"确定要删除序号为 {serial} 的记录吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                SqlConnection sqlConnection = new SqlConnection(stringconnection);
                sqlConnection.Open();
                string sql = "delete from employee where employeeid=@id";
                int id = Convert.ToInt32(serial);
                SqlCommand sqlCommand = new SqlCommand(sql,sqlConnection);
                sqlCommand.Parameters.AddWithValue("@id",id);
                sqlCommand.ExecuteNonQuery();
                MessageBox.Show("删除成功");
                LoadData();
            }
            // else 用户点击否，不执行
        }
        // 导入Excel数据
        private void excelimport_Click(object sender, EventArgs e)
        {
            List<Employee> list = ReadExcelToPersonnels("C:\\Users\\86150\\Desktop\\Employee数据.xlsx");
            // 导入数据插到数据库里面
            string sql = "insert into employee(employeename,employeecount,employeepassword,employeework,employeeaddress) values (@name,@count,@password,@work,@address)";
            SqlConnection sqlConnection = new SqlConnection(stringconnection);
            sqlConnection.Open();
            SqlCommand sqlCommand = new SqlCommand(sql,sqlConnection);
            foreach (Employee item in list)
            {
                sqlCommand.Parameters.Clear();
                sqlCommand.Parameters.AddWithValue("@name",item.EmployeeName);
                sqlCommand.Parameters.AddWithValue("@count",item.EmployeeCount);
                sqlCommand.Parameters.AddWithValue("@password",item.EmployeePassword);
                sqlCommand.Parameters.AddWithValue("@work", item.EmployeeWork);
                sqlCommand.Parameters.AddWithValue("@address",item.EmployeeAddress);
                sqlCommand.ExecuteNonQuery();
                LoadData();
            }
            


        }
        /// <summary>
		/// 读取Excel表格，返回List<PersonnelTModel>模型数据
		/// </summary>
		/// <param name="filePath">Excel文件路径</param>
		/// <returns></returns>
		public static List<Employee> ReadExcelToPersonnels(string filePath)
        {
            List<Employee> list = new List<Employee>();

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                //读取工作簿对象 .xlsx（Excel 2007+，XSSF） .xls（Excel 2003，HSSF）
                //IWorkbook workbook = new HSSFWorkbook(); // 2003
                IWorkbook workbook = new XSSFWorkbook(fs);
                //读取工作簿对象下的Sheet页面对象
                ISheet sheet = workbook.GetSheetAt(0);

                //循环遍历所有行数据（直接跳过第一行）
                for (int i = sheet.FirstRowNum; i <= sheet.LastRowNum; i++)
                {
                    if (i == 0)
                        continue;

                    IRow row = sheet.GetRow(i);
                    if (row == null) continue;

                    Employee model = new Employee()
                    {
             
                        EmployeeName = row.GetCell(0).ToString(),
                        EmployeePassword = row.GetCell(2).ToString(),
                        EmployeeCount = row.GetCell(1).ToString(),
                        EmployeeWork=row.GetCell(3).ToString(),
                        EmployeeAddress=row.GetCell(4).ToString(),
                    };

                    list.Add(model);
                }
            }
            return list;
        }
        //导出excel数据
        private void excelexport_Click(object sender, EventArgs e)
        {//获取数据库的数据
            List<Employee> list = DataManger.GetAllEmployee();
            ExportPersonnelToExcel(list, "C:\\Users\\86150\\Desktop\\Employee数据.xlsx");

        }
        /// <summary>
		/// 导出List<PersonnelTModel>模型数据到Excel
		/// </summary>
		/// <param name="list"></param>
		/// <param name="filePath"></param>
		public static void ExportPersonnelToExcel(List<Employee> list, string filePath)
        {
            //创建xlsx格式的工作簿
            IWorkbook workbook = new XSSFWorkbook(); // xlsx
            ISheet sheet = workbook.CreateSheet("Personnel");

            //创建表头
            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("序号");
            headerRow.CreateCell(1).SetCellValue("姓名");
            headerRow.CreateCell(2).SetCellValue("账号");
            headerRow.CreateCell(3).SetCellValue("密码");
            headerRow.CreateCell(4).SetCellValue("工作");
            headerRow.CreateCell(5).SetCellValue("地址");

            //已有表头，直接从第二行开始创建
            int i = 1;
            foreach (var model in list)
            {
                IRow row = sheet.CreateRow(i);

                row.CreateCell(0).SetCellValue(model.EmployeeId);
                row.CreateCell(1).SetCellValue(model.EmployeeName);
                row.CreateCell(2).SetCellValue(model.EmployeeCount);
                row.CreateCell(3).SetCellValue(model.EmployeePassword);
                row.CreateCell(4).SetCellValue(model.EmployeeWork);
                row.CreateCell(5).SetCellValue(model.EmployeeAddress);
                //每次创建一行，i++，下次创建下一行
                i++;
            }

            //写入文件
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                workbook.Write(fs);
            }
        }



    }
}
