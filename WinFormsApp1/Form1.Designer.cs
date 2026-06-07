namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label1 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            enemyLabel = new Label();
            playerLabel = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(612, 907);
            panel1.Name = "panel1";
            panel1.Size = new Size(700, 80);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Malgun Gothic", 40.25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(612, 822);
            label1.Name = "label1";
            label1.Size = new Size(196, 72);
            label1.TabIndex = 1;
            label1.Text = "START";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Interval = 16;
            timer1.Tick += timer1_Tick;
            // 
            // enemyLabel
            // 
            enemyLabel.AutoSize = true;
            enemyLabel.BackColor = Color.Transparent;
            enemyLabel.Font = new Font("Malgun Gothic", 40.75F, FontStyle.Bold);
            enemyLabel.ForeColor = SystemColors.ButtonHighlight;
            enemyLabel.Location = new Point(837, 250);
            enemyLabel.Name = "enemyLabel";
            enemyLabel.Size = new Size(300, 74);
            enemyLabel.TabIndex = 2;
            enemyLabel.Text = "Enemy HP";
            // 
            // playerLabel
            // 
            playerLabel.AutoSize = true;
            playerLabel.BackColor = Color.Transparent;
            playerLabel.Font = new Font("Malgun Gothic", 40.75F, FontStyle.Bold);
            playerLabel.ForeColor = SystemColors.ButtonHighlight;
            playerLabel.Location = new Point(1063, 820);
            playerLabel.Name = "playerLabel";
            playerLabel.Size = new Size(249, 74);
            playerLabel.TabIndex = 3;
            playerLabel.Text = "Your HP";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_xul1g8xul1g8xul1_removebg_preview;
            pictureBox1.Location = new Point(555, 327);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(728, 508);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaptionText;
            label2.Font = new Font("Malgun Gothic", 159.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Yellow;
            label2.Location = new Point(457, 61);
            label2.Name = "label2";
            label2.Size = new Size(0, 282);
            label2.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaptionText;
            label3.Font = new Font("Malgun Gothic", 159.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(192, 0, 0);
            label3.Location = new Point(531, 61);
            label3.Name = "label3";
            label3.Size = new Size(0, 282);
            label3.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Malgun Gothic", 23F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(30, 156);
            label4.Name = "label4";
            label4.Size = new Size(1862, 168);
            label4.TabIndex = 7;
            label4.Text = resources.GetString("label4.Text");
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Malgun Gothic", 40.25F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(153, 822);
            label5.Name = "label5";
            label5.Size = new Size(465, 72);
            label5.TabIndex = 8;
            label5.Text = "PRESS SPACE TO";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.Click += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1904, 1041);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(playerLabel);
            Controls.Add(enemyLabel);
            Controls.Add(label1);
            Controls.Add(panel1);
            DoubleBuffered = true;
            KeyPreview = true;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private System.Windows.Forms.Timer timer1;
        private Label enemyLabel;
        private Label playerLabel;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
