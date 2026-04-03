
namespace Championship
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnRegisterTeam = new Button();
            btnResults = new Button();
            btnAddParticipation = new Button();
            btnRegisterIndividual = new Button();
            btnAddEvent = new Button();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnRegisterTeam
            // 
            btnRegisterTeam.BackColor = Color.OliveDrab;
            btnRegisterTeam.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterTeam.Location = new Point(46, 133);
            btnRegisterTeam.Name = "btnRegisterTeam";
            btnRegisterTeam.Size = new Size(162, 61);
            btnRegisterTeam.TabIndex = 1;
            btnRegisterTeam.Text = "زر إضافة فريق";
            btnRegisterTeam.UseVisualStyleBackColor = false;
            btnRegisterTeam.Click += btnRegisterTeam_Click_1;
            // 
            // btnResults
            // 
            btnResults.BackColor = Color.OliveDrab;
            btnResults.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResults.Location = new Point(46, 335);
            btnResults.Name = "btnResults";
            btnResults.Size = new Size(162, 93);
            btnResults.TabIndex = 1;
            btnResults.Text = "زر إظهار النتائج";
            btnResults.UseVisualStyleBackColor = false;
            btnResults.Click += btnResults_Click;
            // 
            // btnAddParticipation
            // 
            btnAddParticipation.BackColor = Color.OliveDrab;
            btnAddParticipation.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddParticipation.Location = new Point(46, 265);
            btnAddParticipation.Name = "btnAddParticipation";
            btnAddParticipation.Size = new Size(162, 64);
            btnAddParticipation.TabIndex = 3;
            btnAddParticipation.Text = "زر إضافة مشاركة";
            btnAddParticipation.UseVisualStyleBackColor = false;
            btnAddParticipation.Click += btnAddParticipation_Click;
            // 
            // btnRegisterIndividual
            // 
            btnRegisterIndividual.BackColor = Color.OliveDrab;
            btnRegisterIndividual.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterIndividual.Location = new Point(46, 67);
            btnRegisterIndividual.Name = "btnRegisterIndividual";
            btnRegisterIndividual.Size = new Size(162, 61);
            btnRegisterIndividual.TabIndex = 0;
            btnRegisterIndividual.Text = "إضافة مشارك فردي";
            btnRegisterIndividual.UseVisualStyleBackColor = false;
            btnRegisterIndividual.Click += btnRegisterIndividual_Click;
            // 
            // btnAddEvent
            // 
            btnAddEvent.BackColor = Color.OliveDrab;
            btnAddEvent.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddEvent.Location = new Point(46, 200);
            btnAddEvent.Name = "btnAddEvent";
            btnAddEvent.Size = new Size(162, 64);
            btnAddEvent.TabIndex = 2;
            btnAddEvent.Text = "زر إضافة فعالية";
            btnAddEvent.UseVisualStyleBackColor = false;
            btnAddEvent.Click += btnAddEvent_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dubai", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(365, 188);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(359, 162);
            label1.TabIndex = 4;
            label1.Text = resources.GetString("label1.Text");
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.UseMnemonic = false;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(343, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(212, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 31;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Brown;
            label2.Location = new Point(101, 28);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 32;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(btnAddEvent);
            Controls.Add(btnRegisterIndividual);
            Controls.Add(btnResults);
            Controls.Add(btnAddParticipation);
            Controls.Add(btnRegisterTeam);
            Name = "MainForm";
            Text = "ادارة البطولة الطلابية V2.0";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        
        }

        #endregion

        private Button btnRegisterTeam;
        private Button btnResults;
        private Button btnAddParticipation;
        private Button btnRegisterIndividual;
        private Button btnAddEvent;
        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
    }
}
