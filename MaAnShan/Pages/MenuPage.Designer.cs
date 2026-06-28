namespace MaAnShan.Pages
{
    partial class MenuPage
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnAddmenu = new System.Windows.Forms.Button();
            this.menucId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menucText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menucImage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menucPage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOperation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(765, 488);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.IndianRed;
            this.panel1.Controls.Add(this.btnAddmenu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.IndianRed;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(765, 50);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SeaShell;
            this.panel2.Controls.Add(this.dataGridView1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 50);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(765, 388);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 438);
            this.panel3.Margin = new System.Windows.Forms.Padding(0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(765, 50);
            this.panel3.TabIndex = 2;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.menucId,
            this.menucText,
            this.menucImage,
            this.menucPage,
            this.ColOperation});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 37;
            this.dataGridView1.Size = new System.Drawing.Size(765, 388);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dataGridView1_CellPainting);
            // 
            // btnAddmenu
            // 
            this.btnAddmenu.BackColor = System.Drawing.Color.White;
            this.btnAddmenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddmenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAddmenu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(87)))), ((int)(((byte)(162)))));
            this.btnAddmenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddmenu.Image = global::MaAnShan.Properties.Resources.plus;
            this.btnAddmenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddmenu.Location = new System.Drawing.Point(3, 3);
            this.btnAddmenu.Name = "btnAddmenu";
            this.btnAddmenu.Size = new System.Drawing.Size(127, 44);
            this.btnAddmenu.TabIndex = 0;
            this.btnAddmenu.Text = "添加";
            this.btnAddmenu.UseVisualStyleBackColor = false;
            this.btnAddmenu.Click += new System.EventHandler(this.btnAddmenu_Click);
            // 
            // menucId
            // 
            this.menucId.DataPropertyName = "menucId";
            this.menucId.HeaderText = "序号";
            this.menucId.MinimumWidth = 10;
            this.menucId.Name = "menucId";
            this.menucId.ReadOnly = true;
            // 
            // menucText
            // 
            this.menucText.DataPropertyName = "menucText";
            this.menucText.HeaderText = "菜单名称";
            this.menucText.MinimumWidth = 10;
            this.menucText.Name = "menucText";
            this.menucText.ReadOnly = true;
            this.menucText.Width = 200;
            // 
            // menucImage
            // 
            this.menucImage.DataPropertyName = "menucImage";
            this.menucImage.HeaderText = "菜单图片";
            this.menucImage.MinimumWidth = 10;
            this.menucImage.Name = "menucImage";
            this.menucImage.ReadOnly = true;
            this.menucImage.Width = 200;
            // 
            // menucPage
            // 
            this.menucPage.DataPropertyName = "menucPage";
            this.menucPage.HeaderText = "菜单页面";
            this.menucPage.MinimumWidth = 10;
            this.menucPage.Name = "menucPage";
            this.menucPage.ReadOnly = true;
            // 
            // ColOperation
            // 
            this.ColOperation.HeaderText = "操作";
            this.ColOperation.MinimumWidth = 10;
            this.ColOperation.Name = "ColOperation";
            this.ColOperation.ReadOnly = true;
            // 
            // MenuPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "MenuPage";
            this.Size = new System.Drawing.Size(765, 488);
            this.Load += new System.EventHandler(this.MenuPage_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnAddmenu;
        private System.Windows.Forms.DataGridViewTextBoxColumn menucId;
        private System.Windows.Forms.DataGridViewTextBoxColumn menucText;
        private System.Windows.Forms.DataGridViewTextBoxColumn menucImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn menucPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOperation;
    }
}
