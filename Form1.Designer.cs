namespace Anthima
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
            Logingbtn = new Button();
            Logid = new TextBox();
            Logname = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Logingbtn
            // 
            Logingbtn.Font = new Font("Baskerville Old Face", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Logingbtn.Location = new Point(437, 273);
            Logingbtn.Name = "Logingbtn";
            Logingbtn.Size = new Size(83, 29);
            Logingbtn.TabIndex = 0;
            Logingbtn.Text = "Loging\r\n";
            Logingbtn.UseVisualStyleBackColor = true;
            Logingbtn.Click += Logingbtn_Click;
            // 
            // Logid
            // 
            Logid.Location = new Point(324, 230);
            Logid.Name = "Logid";
            Logid.PasswordChar = '*';
            Logid.Size = new Size(196, 27);
            Logid.TabIndex = 1;
            Logid.TextChanged += Logid_TextChanged;
            // 
            // Logname
            // 
            Logname.Location = new Point(324, 175);
            Logname.Name = "Logname";
            Logname.Size = new Size(196, 27);
            Logname.TabIndex = 2;
            Logname.TextChanged += Logname_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MediumTurquoise;
            label1.Font = new Font("Tahoma", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(206, 75);
            label1.Name = "label1";
            label1.Size = new Size(359, 28);
            label1.TabIndex = 3;
            label1.Text = "Hospital management system";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MediumTurquoise;
            label2.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(206, 176);
            label2.Name = "label2";
            label2.Size = new Size(102, 22);
            label2.TabIndex = 4;
            label2.Text = "Username";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.MediumTurquoise;
            label3.Font = new Font("Tahoma", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(211, 230);
            label3.Name = "label3";
            label3.Size = new Size(97, 22);
            label3.TabIndex = 5;
            label3.Text = "Password";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(581, 122);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(167, 197);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.ai_agent_hospital;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Logname);
            Controls.Add(Logid);
            Controls.Add(Logingbtn);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Logingbtn;
        private TextBox Logid;
        private TextBox Logname;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
    }
}
