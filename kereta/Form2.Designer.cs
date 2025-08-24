using System.Windows.Forms;

namespace kereta
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            gradient1 = new Gradient();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            loginbox1 = new loginbox();
            loginbox2 = new loginbox();
            label1 = new Label();
            linkLabel2 = new LinkLabel();
            label3 = new Label();
            eyetoggle1 = new kereta.Properties.eyetoggle();
            loginbox3 = new loginbox();
            loginbox4 = new loginbox();
            eyetoggle2 = new kereta.Properties.eyetoggle();
            pictureBox3 = new PictureBox();
            gradient1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // gradient1
            // 
            gradient1.Controls.Add(label2);
            gradient1.Controls.Add(pictureBox3);
            gradient1.gradientBottom = Color.FromArgb(210, 208, 160);
            gradient1.gradientTop = Color.FromArgb(94, 147, 108);
            gradient1.Location = new Point(-3, -4);
            gradient1.Name = "gradient1";
            gradient1.Size = new Size(237, 447);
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
            pictureBox1.Location = new Point(122, -59);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(332, 541);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // loginbox1
            // 
            loginbox1.BackColor = Color.FromArgb(83, 125, 93);
            loginbox1.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginbox1.IsPassword = false;
            loginbox1.label = "Username";
            loginbox1.Location = new Point(247, 22);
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
            loginbox2.Location = new Point(246, 138);
            loginbox2.Name = "loginbox2";
            loginbox2.Padding = new Padding(0, 0, 0, 1);
            loginbox2.Size = new Size(207, 47);
            loginbox2.TabIndex = 3;
            loginbox2.Load += loginbox2_Load;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(94, 147, 108);
            label1.Font = new Font("Arial", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(247, 256);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.No;
            label1.Size = new Size(207, 38);
            label1.TabIndex = 4;
            label1.Text = "Sign In";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click_1;
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.LinkColor = Color.FromArgb(94, 147, 108);
            linkLabel2.Location = new Point(435, 302);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(37, 15);
            linkLabel2.TabIndex = 6;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Login";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(290, 302);
            label3.Name = "label3";
            label3.Size = new Size(148, 15);
            label3.TabIndex = 8;
            label3.Text = "Already have an Account ?";
            // 
            // eyetoggle1
            // 
            eyetoggle1.Location = new Point(456, 154);
            eyetoggle1.Name = "eyetoggle1";
            eyetoggle1.Size = new Size(29, 31);
            eyetoggle1.TabIndex = 9;
            eyetoggle1.TargetTextBox = null;
            eyetoggle1.Load += eyetoggle1_Load;
            // 
            // loginbox3
            // 
            loginbox3.BackColor = Color.FromArgb(83, 125, 93);
            loginbox3.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginbox3.IsPassword = false;
            loginbox3.label = "Email";
            loginbox3.Location = new Point(247, 75);
            loginbox3.Margin = new Padding(4, 3, 4, 3);
            loginbox3.Name = "loginbox3";
            loginbox3.Padding = new Padding(0, 0, 0, 1);
            loginbox3.Size = new Size(206, 47);
            loginbox3.TabIndex = 10;
            // 
            // loginbox4
            // 
            loginbox4.BackColor = Color.FromArgb(83, 125, 93);
            loginbox4.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            loginbox4.IsPassword = false;
            loginbox4.label = "Confirm Password";
            loginbox4.Location = new Point(248, 191);
            loginbox4.Margin = new Padding(4, 3, 4, 3);
            loginbox4.Name = "loginbox4";
            loginbox4.Padding = new Padding(0, 0, 0, 1);
            loginbox4.Size = new Size(206, 47);
            loginbox4.TabIndex = 11;
            // 
            // eyetoggle2
            // 
            eyetoggle2.Location = new Point(456, 207);
            eyetoggle2.Name = "eyetoggle2";
            eyetoggle2.Size = new Size(29, 31);
            eyetoggle2.TabIndex = 12;
            eyetoggle2.TargetTextBox = null;
            eyetoggle2.Load += eyetoggle2_Load;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(-127, -32);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(497, 541);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 13;
            pictureBox3.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(540, 326);
            Controls.Add(eyetoggle2);
            Controls.Add(loginbox4);
            Controls.Add(loginbox3);
            Controls.Add(eyetoggle1);
            Controls.Add(label3);
            Controls.Add(linkLabel2);
            Controls.Add(label1);
            Controls.Add(loginbox2);
            Controls.Add(loginbox1);
            Controls.Add(gradient1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            Text = "Form1";
            Load += Form1_Load;
            gradient1.ResumeLayout(false);
            gradient1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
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
        private LinkLabel linkLabel2;
        private Label label3;
        private PictureBox pictureBox2;
        private Properties.eyetoggle eyetoggle1;
        private loginbox loginbox3;
        private loginbox loginbox4;
        private Properties.eyetoggle eyetoggle2;
        private PictureBox pictureBox3;
    }
}
