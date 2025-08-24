using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace kereta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // atur loginbox2 agar jadi password box
            loginbox2.IsPassword = true;

            // hubungkan eyetoggle ke textbox password
            eyetoggle1.TargetTextBox = loginbox2.GetTextBox();

            // event klik untuk tombol login
            label1.Click += label1_Click_1;

            // event klik untuk "Forget Password"
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;

            // event klik untuk "Sign In"
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
        }

        // Event tombol Login


        // Method untuk cek login dari akun.txt
        private bool CekLogin(string user, string pass)
        {
            string filePath = "akun.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("File akun.txt tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // baca semua baris
            string[] allLines = File.ReadAllLines(filePath);

            foreach (string line in allLines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] data = line.Split('|');
                if (data.Length == 3)
                {
                    string u = data[0].Trim();
                    string e = data[1].Trim();
                    string p = data[2].Trim();

                    // samakan tanpa case-sensitive
                    if (string.Equals(u, user, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(p, pass, StringComparison.Ordinal))
                    {
                        return true; // login valid
                    }
                }
            }
            return false; // tidak ada yang cocok
        }



        private void label1_Click_1(object sender, EventArgs e)
        {
            string username = loginbox1.TextValue.Trim();
            string password = loginbox2.TextValue.Trim();

            if (CekLogin(username, password))
            {
                MessageBox.Show("Login berhasil!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }
    }
    
}
