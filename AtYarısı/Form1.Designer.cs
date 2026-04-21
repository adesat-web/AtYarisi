namespace AtYarısı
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            label5 = new Label();
            button1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            button2 = new Button();
            label6 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Ivory;
            label1.Location = new Point(0, -2);
            label1.Name = "label1";
            label1.Size = new Size(1098, 29);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.BackColor = Color.Ivory;
            label2.Location = new Point(0, 128);
            label2.Name = "label2";
            label2.Size = new Size(1098, 29);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.BackColor = Color.Ivory;
            label3.Location = new Point(0, 260);
            label3.Name = "label3";
            label3.Size = new Size(1098, 29);
            label3.TabIndex = 2;
            // 
            // label4
            // 
            label4.BackColor = Color.Ivory;
            label4.Location = new Point(0, 392);
            label4.Name = "label4";
            label4.Size = new Size(1098, 29);
            label4.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Green;
            pictureBox1.Image = Properties.Resources.at_hareketli_resim_0090;
            pictureBox1.Location = new Point(12, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(143, 97);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.at_hareketli_resim_0090;
            pictureBox2.Location = new Point(12, 160);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(143, 97);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.at_hareketli_resim_0090;
            pictureBox3.Location = new Point(12, 292);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(143, 97);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 6;
            pictureBox3.TabStop = false;
            // 
            // label5
            // 
            label5.BackColor = Color.Ivory;
            label5.Location = new Point(1095, -2);
            label5.Name = "label5";
            label5.Size = new Size(26, 423);
            label5.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.OliveDrab;
            button1.Location = new Point(12, 436);
            button1.Name = "button1";
            button1.Size = new Size(111, 41);
            button1.TabIndex = 8;
            button1.Text = "START";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // button2
            // 
            button2.BackColor = Color.OliveDrab;
            button2.Location = new Point(12, 483);
            button2.Name = "button2";
            button2.Size = new Size(111, 41);
            button2.TabIndex = 9;
            button2.Text = "RESTART";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.BackColor = Color.Black;
            label6.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label6.ForeColor = Color.White;
            label6.Location = new Point(149, 436);
            label6.Name = "label6";
            label6.Size = new Size(849, 88);
            label6.TabIndex = 10;
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.BackColor = Color.Black;
            label8.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label8.ForeColor = Color.White;
            label8.Location = new Point(1004, 436);
            label8.Name = "label8";
            label8.Size = new Size(115, 88);
            label8.TabIndex = 12;
            label8.Text = "0";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            ClientSize = new Size(1133, 553);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Label label5;
        private Button button1;
        private System.Windows.Forms.Timer timer1;
        private Button button2;
        private Label label6;
        private Label label8;
    }
}
