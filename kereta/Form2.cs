using System.Text.RegularExpressions;

namespace kereta
{
    public partial class Form2 : Form
    {
        private bool showPassword = false; // default password tersembunyi

        public Form2()
        {
            InitializeComponent();

            eyetoggle1.TargetTextBox = loginbox2.GetTextBox();
            eyetoggle2.TargetTextBox = loginbox4.GetTextBox();

            // Atur agar password awalnya tersembunyi
            loginbox2.IsPassword = true;
            loginbox4.IsPassword = true;

            // Hubungkan eyetoggle dengan textbox password
            eyetoggle1.TargetTextBox = loginbox2.GetTextBox();
            eyetoggle2.TargetTextBox = loginbox4.GetTextBox();

            // Tambahkan event click untuk toggle
            eyetoggle1.Click += (s, e) => TogglePassword(loginbox2);
            eyetoggle2.Click += (s, e) => TogglePassword(loginbox4);

        }

        private void TogglePassword(loginbox box)
        {
            box.IsPassword = !box.IsPassword;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Bisa tambahkan logika awal saat form load
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Misalnya nanti dipakai untuk logo / home
        }

        // Event tombol Login → buka Form4


        private bool IsPasswordValid(string password)
        {
            // Regex: min 8, 1 huruf besar, 1 angka, 1 spesial
            var regex = new Regex(@"^(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
            return regex.IsMatch(password);
        }



        // Event Sign In → buka Form2


        // Method untuk toggle show/hide password
        private void TogglePassword()
        {
            showPassword = !showPassword;
            loginbox2.IsPassword = !showPassword; // jika true → tersembunyi
        }

        private void loginbox2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            string username = loginbox1.GetTextBox().Text.Trim();
            string email = loginbox3.GetTextBox().Text.Trim();
            string password = loginbox2.GetTextBox().Text.Trim();
            string confirm = loginbox4.GetTextBox().Text.Trim();

            // Validasi input kosong
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Harap isi semua field!");
                return;
            }

            // Validasi password strength
            if (!IsPasswordValid(password))
            {
                MessageBox.Show("Password minimal 8 karakter, harus ada huruf besar, angka, dan simbol!");
                return;
            }

            // Validasi confirm password
            if (password != confirm)
            {
                MessageBox.Show("Password dan Confirm Password tidak sama!");
                return;
            }

            // Simpan ke file akun.txt
            string data = $"{username}|{email}|{password}";
            File.AppendAllText("akun.txt", data + Environment.NewLine);

            MessageBox.Show("Akun berhasil dibuat!");
            Form1 f1 = new Form1(); // buka login form
            f1.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Hide();
        }

        private void eyetoggle1_Load(object sender, EventArgs e)
        {
           
        }

        private void eyetoggle2_Load(object sender, EventArgs e)
        {
          
        }
    }
}
