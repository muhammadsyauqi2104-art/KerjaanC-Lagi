using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using LatihanProyek01;

namespace LatihanProyek1
{
    public partial class RiwayatRestock : Form
    {
        public RiwayatRestock()
        {
            InitializeComponent();
            DataGridView grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.EditMode = DataGridViewEditMode.EditProgrammatically;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DataSource = KerjaDatabase.AmbilRiwayatRestock();
            Controls.Add(grid);
            grid.BringToFront();
        }
    }
}
