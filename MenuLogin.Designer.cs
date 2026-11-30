namespace LatihanProyek1
{
    partial class MenuLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuLogin));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel3 = new Panel();
            roundedButton1 = new RoundedButton();
            pictureBox1 = new PictureBox();
            Password = new TextBox();
            Username = new TextBox();
            panel2 = new Panel();
            label1 = new Label();
            sisiLengkungPanel1 = new SisiLengkungPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.LightBlue;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 607);
            panel1.TabIndex = 1;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(56, 69);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(175, 175);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 20F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(300, 158);
            label2.TabIndex = 0;
            label2.Text = "SMK MART";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Location = new Point(424, 188);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(520, 290);
            tableLayoutPanel1.TabIndex = 6;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.None;
            panel3.BackColor = SystemColors.ButtonFace;
            panel3.Controls.Add(roundedButton1);
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(Password);
            panel3.Controls.Add(Username);
            panel3.Location = new Point(299, 161);
            panel3.Name = "panel3";
            panel3.Size = new Size(740, 450);
            panel3.TabIndex = 5;
            // 
            // roundedButton1
            // 
            roundedButton1.BackColor = Color.Silver;
            roundedButton1.CornerRadius = 15;
            roundedButton1.Cursor = Cursors.Hand;
            roundedButton1.Location = new Point(294, 310);
            roundedButton1.Name = "roundedButton1";
            roundedButton1.Size = new Size(193, 57);
            roundedButton1.TabIndex = 7;
            roundedButton1.Text = "Masuk";
            roundedButton1.UseVisualStyleBackColor = false;
            roundedButton1.Click += roundedButton1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BackColor = Color.LightGray;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(327, 27);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(120, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Password
            // 
            Password.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Password.Location = new Point(60, 238);
            Password.Name = "Password";
            Password.PlaceholderText = "Password";
            Password.Size = new Size(642, 31);
            Password.TabIndex = 1;
            Password.UseSystemPasswordChar = true;
            Password.TextChanged += Password_TextChanged;
            Password.Enter += Password_Enter;
            Password.KeyDown += Password_KeyDown;
            // 
            // Username
            // 
            Username.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Username.Location = new Point(60, 180);
            Username.Name = "Username";
            Username.PlaceholderText = "Username";
            Username.Size = new Size(642, 31);
            Username.TabIndex = 0;
            Username.TextChanged += Username_TextChanged;
            Username.KeyDown += Username_KeyDown;
            Username.Leave += Username_Leave;
            // 
            // panel2
            // 
            panel2.BackColor = Color.LightBlue;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1039, 150);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(526, 8);
            label1.Name = "label1";
            label1.Size = new Size(300, 82);
            label1.TabIndex = 0;
            label1.Text = "Log In";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // sisiLengkungPanel1
            // 
            sisiLengkungPanel1.Anchor = AnchorStyles.None;
            sisiLengkungPanel1.BackColor = Color.Gray;
            sisiLengkungPanel1.CornerRadius = 15;
            sisiLengkungPanel1.Location = new Point(299, 138);
            sisiLengkungPanel1.Name = "sisiLengkungPanel1";
            sisiLengkungPanel1.Size = new Size(740, 469);
            sisiLengkungPanel1.TabIndex = 2;
            // 
            // MenuLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSlateGray;
            ClientSize = new Size(1039, 607);
            Controls.Add(panel3);
            Controls.Add(sisiLengkungPanel1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MenuLogin";
            Text = "Form1";
            Load += MenuLogin_Load;
            KeyDown += MenuLogin_KeyDown;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Panel panel3;
        private TextBox Password;
        private TextBox Username;
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private LatihanProyek1.RoundedButton roundedButton1;
        private LatihanProyek1.SisiLengkungPanel sisiLengkungPanel1;
        private PictureBox pictureBox2;
    }
}
