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
        }

        private void MenUC_Load(object sender, EventArgs e)
        {

        }
        public string MenucText
        {
            get { return label1.Text; }
            set{ this.label1.Text = value; }
        }
    }
}
