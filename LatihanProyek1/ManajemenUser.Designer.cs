namespace LatihanProyek1
{
    partial class ManajemenUser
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
            panel2 = new Panel();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            TambahkanUser = new RoundedButton();
            roundedButton1 = new RoundedButton();
            roundedButton2 = new RoundedButton();
            roundedButton3 = new RoundedButton();
            textBox1 = new TextBox();
            sisiLengkungPanel1 = new SisiLengkungPanel();
            sisiLengkungPanel2 = new SisiLengkungPanel();
            sisiLengkungPanel3 = new SisiLengkungPanel();
            sisiLengkungPanel4 = new SisiLengkungPanel();
            sisiLengkungPanel5 = new SisiLengkungPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            sisiLengkungPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1039, 150);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Location = new Point(690, 152);
            panel2.Name = "panel2";
            panel2.Size = new Size(349, 404);
            panel2.TabIndex = 34;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1039, 150);
            label1.TabIndex = 2;
            label1.Text = "Manajemen User";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(11, 223);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(649, 372);
            dataGridView1.TabIndex = 3;
            // 
            // TambahkanUser
            // 
            TambahkanUser.BackColor = Color.White;
            TambahkanUser.CornerRadius = 10;
            TambahkanUser.ImageAlign = ContentAlignment.MiddleLeft;
            TambahkanUser.Location = new Point(753, 223);
            TambahkanUser.Name = "TambahkanUser";
            TambahkanUser.RightToLeft = RightToLeft.No;
            TambahkanUser.Size = new Size(233, 48);
            TambahkanUser.TabIndex = 4;
            TambahkanUser.Text = "Tambah User";
            TambahkanUser.UseVisualStyleBackColor = false;
            TambahkanUser.Click += roundedButton1_Click;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.White;
            roundedButton1.CornerRadius = 10;
            roundedButton1.Location = new Point(753, 317);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(233, 48);
            roundedButton1.TabIndex = 5;
            roundedButton1.Text = "Edit User";
            roundedButton1.UseVisualStyleBackColor = false;
            roundedButton1.Click += roundedButton1_Click_1;
            // 
            // roundedButton2
            // 
            roundedButton2.BackColor = Color.White;
            roundedButton2.CornerRadius = 10;
            roundedButton2.Location = new Point(753, 417);
            roundedButton2.Name = "roundedButton2";
            roundedButton2.Size = new Size(233, 48);
            roundedButton2.TabIndex = 6;
            roundedButton2.Text = "Hapus User";
            roundedButton2.UseVisualStyleBackColor = false;
            roundedButton2.Click += roundedButton2_Click;
            // 
            // roundedButton3
            // 
            roundedButton3.BackColor = Color.White;
            roundedButton3.CornerRadius = 10;
            roundedButton3.ForeColor = Color.Red;
            roundedButton3.Location = new Point(901, 562);
            roundedButton3.Name = "roundedButton3";
            roundedButton3.Size = new Size(126, 33);
            roundedButton3.TabIndex = 31;
            roundedButton3.Text = "Kembali";
            roundedButton3.UseVisualStyleBackColor = false;
            roundedButton3.Click += roundedButton3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(11, 182);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(650, 31);
            textBox1.TabIndex = 32;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.Enter += textBox1_Enter;
            // 
            // sisiLengkungPanel1
            // 
            sisiLengkungPanel1.BackColor = SystemColors.ButtonFace;
            sisiLengkungPanel1.Controls.Add(sisiLengkungPanel5);
            sisiLengkungPanel1.Controls.Add(sisiLengkungPanel4);
            sisiLengkungPanel1.Controls.Add(sisiLengkungPanel3);
            sisiLengkungPanel1.CornerRadius = 15;
            sisiLengkungPanel1.Location = new Point(715, 200);
            sisiLengkungPanel1.Name = "sisiLengkungPanel1";
            sisiLengkungPanel1.Size = new Size(300, 282);
            sisiLengkungPanel1.TabIndex = 33;
            sisiLengkungPanel1.Paint += sisiLengkungPanel1_Paint;
            // 
            // sisiLengkungPanel2
            // 
            sisiLengkungPanel2.BackColor = Color.Gray;
            sisiLengkungPanel2.CornerRadius = 15;
            sisiLengkungPanel2.Location = new Point(714, 183);
            sisiLengkungPanel2.Name = "sisiLengkungPanel2";
            sisiLengkungPanel2.Size = new Size(300, 299);
            sisiLengkungPanel2.TabIndex = 34;
            // 
            // sisiLengkungPanel3
            // 
            sisiLengkungPanel3.BackColor = Color.Lime;
            sisiLengkungPanel3.CornerRadius = 15;
            sisiLengkungPanel3.Location = new Point(38, 14);
            sisiLengkungPanel3.Name = "sisiLengkungPanel3";
            sisiLengkungPanel3.Size = new Size(233, 44);
            sisiLengkungPanel3.TabIndex = 1;
            // 
            // sisiLengkungPanel4
            // 
            sisiLengkungPanel4.BackColor = Color.FromArgb(0, 0, 192);
            sisiLengkungPanel4.CornerRadius = 15;
            sisiLengkungPanel4.Location = new Point(38, 108);
            sisiLengkungPanel4.Name = "sisiLengkungPanel4";
            sisiLengkungPanel4.Size = new Size(233, 44);
            sisiLengkungPanel4.TabIndex = 35;
            // 
            // sisiLengkungPanel5
            // 
            sisiLengkungPanel5.BackColor = Color.Red;
            sisiLengkungPanel5.CornerRadius = 15;
            sisiLengkungPanel5.Location = new Point(38, 210);
            sisiLengkungPanel5.Name = "sisiLengkungPanel5";
            sisiLengkungPanel5.Size = new Size(233, 44);
            sisiLengkungPanel5.TabIndex = 36;
            // 
            // ManajemenUser
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1039, 607);
            Controls.Add(textBox1);
            Controls.Add(roundedButton3);
            Controls.Add(roundedButton2);
            Controls.Add(roundedButton1);
            Controls.Add(TambahkanUser);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(sisiLengkungPanel1);
            Controls.Add(sisiLengkungPanel2);
            MaximizeBox = false;
            Name = "ManajemenUser";
            Text = "ManajemenUser";
            Load += ManajemenUser_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            sisiLengkungPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private DataGridView dataGridView1;
        private LatihanProyek1.RoundedButton TambahkanUser;
        private LatihanProyek1.RoundedButton roundedButton1;
        private LatihanProyek1.RoundedButton roundedButton2;
        private LatihanProyek1.RoundedButton roundedButton3;
        private TextBox textBox1;
        private SisiLengkungPanel sisiLengkungPanel1;
        private Panel panel2;
        private SisiLengkungPanel sisiLengkungPanel2;
        private SisiLengkungPanel sisiLengkungPanel3;
        private SisiLengkungPanel sisiLengkungPanel5;
        private SisiLengkungPanel sisiLengkungPanel4;
    }
}