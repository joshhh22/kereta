using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kereta.Properties
{
    public partial class eyetoggle : UserControl
    {
        private bool isPasswordHidden = true;

        public TextBox TargetTextBox { get; set; } // textbox yang akan dikontrol

        public eyetoggle()
        {
            InitializeComponent();
            pictureBox1.Image = Properties.Resources.matatutup;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (TargetTextBox == null) return;

            if (isPasswordHidden)
            {
                TargetTextBox.UseSystemPasswordChar = false;
                pictureBox1.Image = Properties.Resources.matabuka;
                isPasswordHidden = false;
            }
            else
            {
                TargetTextBox.UseSystemPasswordChar = true;
                pictureBox1.Image = Properties.Resources.matatutup;
                isPasswordHidden = true;
            }

        }
    }
}
