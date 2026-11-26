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
            textBox1 = new TextBox();
            dataGridView1 = new DataGridView();
            tableLayoutPanel3 = new TableLayoutPanel();
            button1 = new Button();
            logoutbtn = new RoundedButton();
            panel2 = new Panel();
            dataGridView2 = new DataGridView();
            Bayarbtn = new RoundedButton();
            sisiLengkungPanel2 = new SisiLengkungPanel();
            label2 = new Label();
            sisiLengkungPanel1 = new SisiLengkungPanel();
            Keranjangbtn = new RoundedButton();
            sisiLengkungPanel3 = new SisiLengkungPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tableLayoutPanel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(logoutbtn);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1039, 150);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1039, 150);
            label1.TabIndex = 3;
            label1.Text = "Menu Kasir";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Bottom;
            textBox1.Location = new Point(3, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Cari Barang...";
            textBox1.Size = new Size(513, 31);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 45);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(513, 409);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.LightSlateGray;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(dataGridView1, 0, 1);
            tableLayoutPanel3.Controls.Add(textBox1, 0, 0);
            tableLayoutPanel3.Controls.Add(panel2, 1, 1);
            tableLayoutPanel3.Controls.Add(label2, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 150);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 9.368192F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 90.6318054F));
            tableLayoutPanel3.Size = new Size(1039, 457);
            tableLayoutPanel3.TabIndex = 35;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(906, 65);
            button1.Name = "button1";
            button1.Size = new Size(130, 36);
            button1.TabIndex = 32;
            button1.Text = "Keluar-Admin";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // logoutbtn
            // 
            logoutbtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            logoutbtn.BackColor = Color.White;
            logoutbtn.CornerRadius = 10;
            logoutbtn.ForeColor = Color.Red;
            logoutbtn.Location = new Point(907, 102);
            logoutbtn.Name = "logoutbtn";
            logoutbtn.Size = new Size(125, 36);
            logoutbtn.TabIndex = 31;
            logoutbtn.Text = "Log Out";
            logoutbtn.UseVisualStyleBackColor = false;
            logoutbtn.Click += roundedButton3_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(Keranjangbtn);
            panel2.Controls.Add(sisiLengkungPanel3);
            panel2.Controls.Add(Bayarbtn);
            panel2.Controls.Add(dataGridView2);
            panel2.Controls.Add(sisiLengkungPanel2);
            panel2.Controls.Add(sisiLengkungPanel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(522, 45);
            panel2.Name = "panel2";
            panel2.Size = new Size(514, 409);
            panel2.TabIndex = 33;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(169, -6);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(345, 308);
            dataGridView2.TabIndex = 34;
            // 
            // Bayarbtn
            // 
            Bayarbtn.BackColor = Color.White;
            Bayarbtn.CornerRadius = 10;
            Bayarbtn.Location = new Point(357, 338);
            Bayarbtn.Name = "Bayarbtn";
            Bayarbtn.Size = new Size(148, 47);
            Bayarbtn.TabIndex = 35;
            Bayarbtn.Text = "Bayar";
            Bayarbtn.UseVisualStyleBackColor = false;
            Bayarbtn.Click += roundedButton2_Click_2;
            // 
            // sisiLengkungPanel2
            // 
            sisiLengkungPanel2.BackColor = Color.Lime;
            sisiLengkungPanel2.CornerRadius = 15;
            sisiLengkungPanel2.Location = new Point(357, 329);
            sisiLengkungPanel2.Name = "sisiLengkungPanel2";
            sisiLengkungPanel2.Size = new Size(148, 56);
            sisiLengkungPanel2.TabIndex = 36;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Right;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(694, 5);
            label2.Name = "label2";
            label2.Size = new Size(342, 31);
            label2.TabIndex = 34;
            label2.Text = "- Isi keranjang -";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sisiLengkungPanel1
            // 
            sisiLengkungPanel1.BackColor = Color.LightGray;
            sisiLengkungPanel1.CornerRadius = 15;
            sisiLengkungPanel1.Location = new Point(153, 0);
            sisiLengkungPanel1.Name = "sisiLengkungPanel1";
            sisiLengkungPanel1.Size = new Size(377, 317);
            sisiLengkungPanel1.TabIndex = 37;
            // 
            // Keranjangbtn
            // 
            Keranjangbtn.BackColor = Color.White;
            Keranjangbtn.CornerRadius = 15;
            Keranjangbtn.Location = new Point(169, 338);
            Keranjangbtn.Name = "Keranjangbtn";
            Keranjangbtn.Size = new Size(144, 47);
            Keranjangbtn.TabIndex = 39;
            Keranjangbtn.Text = "Keranjang Jual";
            Keranjangbtn.UseVisualStyleBackColor = false;
            Keranjangbtn.Click += roundedButton1_Click_1;
            // 
            // sisiLengkungPanel3
            // 
            sisiLengkungPanel3.BackColor = Color.Orange;
            sisiLengkungPanel3.CornerRadius = 15;
            sisiLengkungPanel3.Location = new Point(169, 329);
            sisiLengkungPanel3.Name = "sisiLengkungPanel3";
            sisiLengkungPanel3.Size = new Size(144, 56);
            sisiLengkungPanel3.TabIndex = 38;
            // 
            // MenuKasir
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1039, 607);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(panel1);
            MaximizeBox = false;
            Name = "MenuKasir";
            Text = "MenuKasir";
            WindowState = FormWindowState.Maximized;
            MaximizedBoundsChanged += MenuKasir_Load;
            FormClosed += MenuKasir_FormClosed;
            Load += MenuKasir_Load_1;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBox1;
        private DataGridView dataGridView1;
        private TableLayoutPanel tableLayoutPanel3;
        private LatihanProyek1.RoundedButton logoutbtn;
        private Button button1;
        private Panel panel2;
        private DataGridView dataGridView2;
        private RoundedButton Bayarbtn;
        private SisiLengkungPanel sisiLengkungPanel2;
        private Label label2;
        private SisiLengkungPanel sisiLengkungPanel1;
        private RoundedButton Keranjangbtn;
        private SisiLengkungPanel sisiLengkungPanel3;
    }
}