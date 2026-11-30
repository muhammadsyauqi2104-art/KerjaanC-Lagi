using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LatihanProyek1
{
    public partial class MenuAdmin : Form
    {
        string keluar = "";
        public MenuAdmin()
        {
            InitializeComponent();
        }

        private void Admin_Load(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel2_Click(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void MenuAdmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (keluar == "Login")
            {
                MenuLogin menuLogin = new();
                menuLogin.Show();
            }
            else
            {
                Application.Exit();
            }
        }
        private void button3_Click(Object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void roundedButton1_Click(object sender, EventArgs e)
        {
            keluar = "Login";
            this.Close();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sisiLengkungPanel3_Click(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void manajemenuserbtn_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            LaporanPenjualan laporan = new();
            laporan.ShowDialog(this);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ManajemenUser manajemenUser = new();
            manajemenUser.Show();
        }

        private void button4_Click_2(object sender, EventArgs e)
        {
            MenuKasir menuKasir = new(IsAdmin: true, menuAdmin: this);
            this.Hide();
            menuKasir.Show();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            MenuGudang menuGudang = new(IsAdmin: true, menuAdmin: this);
            this.Hide();
            menuGudang.Show();
        }


        private void tableLayoutPanel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel3_Click_1(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel5_Click_1(object sender, EventArgs e)
        {

        }

        private void sisiLengkungPanel1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void sisiLengkungPanel1_Click_2(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }
    }
}
