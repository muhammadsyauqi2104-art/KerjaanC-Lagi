namespace LatihanProyek1
{
    partial class MenuKasir
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            roundedButton1 = new RoundedButton();
            logoutbtn = new RoundedButton();
            Keranjangbtn = new RoundedButton();
            sisiLengkungPanel2 = new SisiLengkungPanel();
            Bayarbtn = new RoundedButton();
            sisiLengkungPanel3 = new SisiLengkungPanel();
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            tableLayoutPanel3 = new TableLayoutPanel();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel4 = new Panel();
            label4 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            sisiLengkungPanel1 = new SisiLengkungPanel();
            dataGridView2 = new DataGridView();
            sisiLengkungPanel4 = new SisiLengkungPanel();
            hapusbarangbtn = new RoundedButton();
            panel1.SuspendLayout();
            sisiLengkungPanel2.SuspendLayout();
            sisiLengkungPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            sisiLengkungPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            sisiLengkungPanel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1428, 150);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(385, 150);
            label1.TabIndex = 3;
            label1.Text = "Menu Kasir";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.White;
            roundedButton1.CornerRadius = 10;
            roundedButton1.Dock = DockStyle.Fill;
            roundedButton1.Location = new Point(3, 3);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(124, 17);
            roundedButton1.TabIndex = 40;
            roundedButton1.Text = "Kembali-Admin";
            roundedButton1.UseVisualStyleBackColor = false;
            roundedButton1.Click += roundedButton1_Click_2;
            // 
            // logoutbtn
            // 
            logoutbtn.BackColor = Color.White;
            logoutbtn.CornerRadius = 10;
            logoutbtn.Dock = DockStyle.Fill;
            logoutbtn.ForeColor = Color.Red;
            logoutbtn.Location = new Point(3, 26);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(124, 17);
            logoutbtn.TabIndex = 31;
            logoutbtn.Text = "Log Out";
            logoutbtn.UseVisualStyleBackColor = false;
            logoutbtn.Click += roundedButton3_Click;
            // 
            // Keranjangbtn
            // 
            Keranjangbtn.BackColor = Color.White;
            Keranjangbtn.CornerRadius = 15;
            Keranjangbtn.Dock = DockStyle.Fill;
            Keranjangbtn.Location = new Point(0, 0);
            Keranjangbtn.Name = "Keranjangbtn";
            Keranjangbtn.Size = new Size(134, 40);
            Keranjangbtn.TabIndex = 39;
            Keranjangbtn.Text = "Keranjang Jual";
            Keranjangbtn.UseVisualStyleBackColor = false;
            Keranjangbtn.Click += roundedButton1_Click_1;
            Keranjangbtn.KeyPress += t;
            // 
            // sisiLengkungPanel2
            // 
            sisiLengkungPanel2.BackColor = Color.Lime;
            sisiLengkungPanel2.Controls.Add(Keranjangbtn);
            sisiLengkungPanel2.CornerRadius = 15;
            sisiLengkungPanel2.Dock = DockStyle.Fill;
            sisiLengkungPanel2.Location = new Point(3, 3);
            sisiLengkungPanel2.Name = "sisiLengkungPanel2";
            sisiLengkungPanel2.Size = new Size(134, 40);
            sisiLengkungPanel2.TabIndex = 36;
            // 
            // Bayarbtn
            // 
            Bayarbtn.BackColor = Color.White;
            Bayarbtn.CornerRadius = 10;
            Bayarbtn.Dock = DockStyle.Fill;
            Bayarbtn.Location = new Point(0, 0);
            Bayarbtn.Name = "Bayarbtn";
            Bayarbtn.Size = new Size(134, 40);
            Bayarbtn.TabIndex = 35;
            Bayarbtn.Text = "Bayar";
            Bayarbtn.UseVisualStyleBackColor = false;
            Bayarbtn.Click += roundedButton2_Click_2;
            // 
            // sisiLengkungPanel3
            // 
            sisiLengkungPanel3.BackColor = Color.Orange;
            sisiLengkungPanel3.Controls.Add(Bayarbtn);
            sisiLengkungPanel3.CornerRadius = 15;
            sisiLengkungPanel3.Dock = DockStyle.Fill;
            sisiLengkungPanel3.Location = new Point(143, 3);
            sisiLengkungPanel3.Name = "sisiLengkungPanel3";
            sisiLengkungPanel3.Size = new Size(134, 40);
            sisiLengkungPanel3.TabIndex = 38;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Bottom;
            textBox1.Location = new Point(3, 16);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Cari Barang...";
            textBox1.Size = new Size(708, 31);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AccessibleRole = AccessibleRole.None;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 53);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(708, 482);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.Scroll += dataGridView1_Scroll;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.LightSlateGray;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(dataGridView1, 0, 1);
            tableLayoutPanel3.Controls.Add(textBox1, 0, 0);
            tableLayoutPanel3.Controls.Add(label2, 1, 0);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel1, 1, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 150);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 9.368192F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 90.6318054F));
            tableLayoutPanel3.Size = new Size(1428, 538);
            tableLayoutPanel3.TabIndex = 35;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(814, 11);
            label2.Name = "label2";
            label2.Size = new Size(514, 39);
            label2.TabIndex = 34;
            label2.Text = "- Isi keranjang -";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(panel2, 0, 1);
            tableLayoutPanel1.Controls.Add(sisiLengkungPanel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(717, 53);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 82.39609F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 17.6039124F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(708, 482);
            tableLayoutPanel1.TabIndex = 35;
            // 
            // panel2
            // 
            panel2.Controls.Add(tableLayoutPanel2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 400);
            panel2.Name = "panel2";
            panel2.Size = new Size(702, 79);
            panel2.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60.54131F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39.45869F));
            tableLayoutPanel2.Controls.Add(panel4, 1, 0);
            tableLayoutPanel2.Controls.Add(panel3, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel5, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tableLayoutPanel2.Size = new Size(702, 79);
            tableLayoutPanel2.TabIndex = 0;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGray;
            panel4.Controls.Add(label4);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(428, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(271, 21);
            panel4.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(106, 25);
            label4.TabIndex = 1;
            label4.Text = "Total Harga:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.BackColor = Color.LightGray;
            panel3.Controls.Add(label3);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(419, 21);
            panel3.TabIndex = 0;
            panel3.Paint += panel3_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(163, 25);
            label3.TabIndex = 0;
            label3.Text = "Total Barang Dibeli:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138F));
            tableLayoutPanel4.Controls.Add(sisiLengkungPanel4, 2, 0);
            tableLayoutPanel4.Controls.Add(sisiLengkungPanel3, 1, 0);
            tableLayoutPanel4.Controls.Add(sisiLengkungPanel2, 0, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 30);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(419, 46);
            tableLayoutPanel4.TabIndex = 2;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(roundedButton1, 0, 0);
            tableLayoutPanel5.Controls.Add(logoutbtn, 0, 1);
            tableLayoutPanel5.Dock = DockStyle.Right;
            tableLayoutPanel5.Location = new Point(569, 30);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 2;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(130, 46);
            tableLayoutPanel5.TabIndex = 3;
            // 
            // sisiLengkungPanel1
            // 
            sisiLengkungPanel1.BackColor = Color.LightGray;
            sisiLengkungPanel1.Controls.Add(dataGridView2);
            sisiLengkungPanel1.CornerRadius = 15;
            sisiLengkungPanel1.Dock = DockStyle.Fill;
            sisiLengkungPanel1.Location = new Point(3, 3);
            sisiLengkungPanel1.Name = "sisiLengkungPanel1";
            sisiLengkungPanel1.Size = new Size(702, 391);
            sisiLengkungPanel1.TabIndex = 37;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(0, 0);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(702, 391);
            dataGridView2.TabIndex = 34;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick_1;
            // 
            // sisiLengkungPanel4
            // 
            sisiLengkungPanel4.BackColor = Color.Yellow;
            sisiLengkungPanel4.Controls.Add(hapusbarangbtn);
            sisiLengkungPanel4.CornerRadius = 15;
            sisiLengkungPanel4.Dock = DockStyle.Fill;
            sisiLengkungPanel4.Location = new Point(283, 3);
            sisiLengkungPanel4.Name = "sisiLengkungPanel4";
            sisiLengkungPanel4.Size = new Size(133, 40);
            sisiLengkungPanel4.TabIndex = 39;
            // 
            // hapusbarangbtn
            // 
            hapusbarangbtn.BackColor = Color.White;
            hapusbarangbtn.CornerRadius = 10;
            hapusbarangbtn.Dock = DockStyle.Fill;
            hapusbarangbtn.Location = new Point(0, 0);
            hapusbarangbtn.Name = "hapusbarangbtn";
            hapusbarangbtn.Size = new Size(133, 40);
            hapusbarangbtn.TabIndex = 36;
            hapusbarangbtn.Text = "Hapus barang";
            hapusbarangbtn.UseVisualStyleBackColor = false;
            // 
            // MenuKasir
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1428, 688);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(panel1);
            KeyPreview = true;
            MaximizeBox = false;
            Name = "MenuKasir";
            Text = "Menukasir";
            WindowState = FormWindowState.Maximized;
            MaximizedBoundsChanged += MenuKasir_Load;
            FormClosed += MenuKasir_FormClosed;
            Load += MenuKasir_Load_1;
            panel1.ResumeLayout(false);
            sisiLengkungPanel2.ResumeLayout(false);
            sisiLengkungPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            sisiLengkungPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            sisiLengkungPanel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel3;
        private LatihanProyek1.RoundedButton logoutbtn;
        private DataGridView dataGridView2;
        private Label label2;
        private SisiLengkungPanel sisiLengkungPanel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private RoundedButton Keranjangbtn;
        private RoundedButton Bayarbtn;
        private SisiLengkungPanel sisiLengkungPanel3;
        private SisiLengkungPanel sisiLengkungPanel2;
        private RoundedButton roundedButton1;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel3;
        private Panel panel4;
        private Label label4;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private SisiLengkungPanel sisiLengkungPanel4;
        private RoundedButton hapusbarangbtn;
    }
}
