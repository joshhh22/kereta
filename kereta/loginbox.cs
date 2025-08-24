using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kereta
{
    public partial class loginbox : UserControl
    {
        public loginbox()
        {
            InitializeComponent();
        }



        public string _label = "default value";

        public bool isPassword = false; 

        public string label
        {
            get { return _label; }
            set { _label = value; }
        }

        public bool IsPassword
        {
            get { return isPassword; }
            set { isPassword = value; }
        }

        public string TextValue
        {
            get { return textBox.Text; }
            set { textBox.Text = value; }
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            label1.Text = _label;

            if (isPassword)
            {
                textBox.UseSystemPasswordChar = true;
            }
            else
            {
                textBox.UseSystemPasswordChar = false;
            }
        }

        public TextBox GetTextBox()
        {
            return this.textBox; // ganti sesuai nama TextBox di loginbox kamu
        }

    }
}
