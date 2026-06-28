using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaAnShan.UserControls
{
    public partial class MenUC : UserControl
    {
        public MenUC()
        {
            InitializeComponent();
            foreach (Control item in this.Controls)
            {
                item.Click += All_Click;
                // 添加当前菜单用户控件的移入事件
                item.MouseEnter += MenUC_MouseEnter;
                // 添加当前菜单用户控件的移出事件
                item.MouseLeave += MenUC_MouseLeave;

            }
            // 添加当前菜单用户控件的移入事件
            this.MouseEnter += MenUC_MouseEnter;
            // 添加当前菜单用户控件的移出事件
            this.MouseLeave += MenUC_MouseLeave;
        }

        private void MenUC_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = MenuPressColor;
        }

        private void MenUC_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = MenuHoverColor;
        }

        public event EventHandler AllClick;


        private void MenUC_Load(object sender, EventArgs e)
        {
        }

        [Description("图片")]
        public Image MenucImage
        {
            get { return pictureBox1.Image; }
            set { this.pictureBox1.Image= value; }
        }


        [Description("名称")]
        public string MenucText
        {
            get { return label1.Text; }
            set { this.label1.Text = value; }
        }

        [Description("控件基本颜色")]
        public Color  MenuBaseColor{
            get { return this.BackColor; }
            set { this.BackColor = value; }
        }
        [Description("鼠标移入颜色")]

        public Color MenuHoverColor { get; set;  }  
        [Description("鼠标移出颜色")]
        public Color MenuPressColor { get; set; }= Color.Black;



        private void All_Click(object sender, EventArgs e)
        {
            AllClick?.Invoke(this, EventArgs.Empty);
        }

    }
}
