using System.Drawing;
using System.Windows.Forms;

namespace LatihanProyek1
{
    public static class DialogInput
    {
        public static bool TryGetText(string pesan, string judul, string nilaiAwal, out string hasil)
        {
            hasil = "";
            using Form form = new Form();
            Label label = new Label { Text = pesan, AutoSize = true, Location = new Point(12, 12) };
            TextBox input = new TextBox { Text = nilaiAwal, Location = new Point(12, 40), Width = 350 };
            Button ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Location = new Point(206, 78), Width = 75 };
            Button cancel = new Button { Text = "Batal", DialogResult = DialogResult.Cancel, Location = new Point(287, 78), Width = 75 };
            form.Text = judul;
            form.ClientSize = new Size(375, 120);
            form.Controls.AddRange(new Control[] { label, input, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            form.StartPosition = FormStartPosition.CenterParent;
            if (form.ShowDialog() != DialogResult.OK) return false;
            hasil = input.Text.Trim();
            return true;
        }
    }
}
