using System.Windows.Forms;

namespace kereta
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            gradient1 = new Gradient();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            loginbox1 = new loginbox();
            loginbox2 = new loginbox();
            label1 = new Label();
            linkLabel1 = new LinkLabel();
            linkLabel2 = new LinkLabel();
            label3 = new Label();
            eyetoggle1 = new kereta.Properties.eyetoggle();
            gradient1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // gradient1
            // 
            gradient1.Controls.Add(label2);
            gradient1.Controls.Add(pictureBox1);
            gradient1.gradientBottom = Color.FromArgb(210, 208, 160);
            gradient1.gradientTop = Color.FromArgb(94, 147, 108);
            gradient1.Location = new Point(-3, -4);
            gradient1.Name = "gradient1";
            gradient1.Size = new Size(269, 447);
            gradient1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Arial", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(59, 37);
            label2.Name = "label2";
            label2.Size = new Size(114, 34);
            label2.TabIndex = 7;
            label2.Text = "Tickets";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(46, -79);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(332, 541);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // loginbox1
            // 
            loginbox1.BackColor = Color.FromArgb(83, 125, 93);
            loginbox1.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginbox1.IsPassword = false;
            loginbox1.label = "Username";
            loginbox1.Location = new Point(290, 33);
            loginbox1.Margin = new Padding(4, 3, 4, 3);
            loginbox1.Name = "loginbox1";
            loginbox1.Padding = new Padding(0, 0, 0, 1);
            loginbox1.Size = new Size(206, 47);
            loginbox1.TabIndex = 2;
            // 
            // loginbox2
            // 
            loginbox2.BackColor = Color.FromArgb(83, 125, 93);
            loginbox2.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginbox2.IsPassword = false;
            loginbox2.label = "Password";
            loginbox2.Location = new Point(290, 105);
            loginbox2.Name = "loginbox2";
            loginbox2.Padding = new Padding(0, 0, 0, 1);
            loginbox2.Size = new Size(207, 47);
            loginbox2.TabIndex = 3;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(94, 147, 108);
            label1.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(290, 194);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(207, 38);
            label1.TabIndex = 4;
            label1.Text = "Login";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click_1;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Font = new Font("Arial", 9F);
            linkLabel1.ForeColor = Color.FromArgb(94, 147, 108);
            linkLabel1.LinkColor = Color.FromArgb(94, 147, 108);
            linkLabel1.Location = new Point(396, 155);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(101, 15);
            linkLabel1.TabIndex = 5;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Forget Password";
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.LinkColor = Color.FromArgb(94, 147, 108);
            linkLabel2.Location = new Point(435, 302);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(43, 15);
            linkLabel2.TabIndex = 6;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Sign In";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(290, 302);
            label3.Name = "label3";
            label3.Size = new Size(139, 15);
            label3.TabIndex = 8;
            label3.Text = " Don't have an Account ?";
            // 
            // eyetoggle1
            // 
            eyetoggle1.Location = new Point(499, 121);
            eyetoggle1.Name = "eyetoggle1";
            eyetoggle1.Size = new Size(29, 31);
            eyetoggle1.TabIndex = 9;
            eyetoggle1.TargetTextBox = null;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(540, 326);
            Controls.Add(eyetoggle1);
            Controls.Add(label3);
            Controls.Add(linkLabel2);
            Controls.Add(linkLabel1);
            Controls.Add(label1);
            Controls.Add(loginbox2);
            Controls.Add(loginbox1);
            Controls.Add(gradient1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            gradient1.ResumeLayout(false);
            gradient1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Gradient gradient1;
        private PictureBox pictureBox1;
        private loginbox loginbox1;
        private loginbox loginbox2;
        private Label label1;
        private Label label2;
        private LinkLabel linkLabel1;
        private LinkLabel linkLabel2;
        private Label label3;
        private PictureBox pictureBox2;
        private Properties.eyetoggle eyetoggle1;
    }
}
