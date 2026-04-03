namespace Championship
{
    partial class AddParticipationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddParticipationForm));
            label1 = new Label();
            cmbEvent = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            cmbParticipant = new ComboBox();
            btnSave = new Button();
            txtRank = new TextBox();
            label4 = new Label();
            pictureBox2 = new PictureBox();
            btnHome = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label1.Location = new Point(117, 77);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 0;
            label1.Text = "الفعالية";
            // 
            // cmbEvent
            // 
            cmbEvent.BackColor = Color.OliveDrab;
            cmbEvent.FormattingEnabled = true;
            cmbEvent.Location = new Point(69, 111);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(178, 23);
            cmbEvent.TabIndex = 1;
            cmbEvent.SelectedIndexChanged += cmbEvent_SelectedIndexChanged_2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label2.Location = new Point(129, 149);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 2;
            label2.Text = "المشارك";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label3.Location = new Point(129, 216);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 3;
            label3.Text = "التقييم";
            // 
            // cmbParticipant
            // 
            cmbParticipant.BackColor = Color.OliveDrab;
            cmbParticipant.FormattingEnabled = true;
            cmbParticipant.Location = new Point(69, 181);
            cmbParticipant.Name = "cmbParticipant";
            cmbParticipant.Size = new Size(178, 23);
            cmbParticipant.TabIndex = 5;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.OliveDrab;
            btnSave.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(69, 293);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(177, 33);
            btnSave.TabIndex = 25;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // txtRank
            // 
            txtRank.BackColor = Color.OliveDrab;
            txtRank.Location = new Point(69, 239);
            txtRank.Name = "txtRank";
            txtRank.Size = new Size(178, 23);
            txtRank.TabIndex = 26;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Dubai", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.ImageAlign = ContentAlignment.MiddleRight;
            label4.Location = new Point(349, 181);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(385, 128);
            label4.TabIndex = 29;
            label4.Text = "في هذه الصفحة يتم اختيار الفعالية من القائمة  💕\r\n ثم تحديد اسم المشارك أو الفريق\r\n وبعدها إدخال التقييم أو المركز \r\nوعند الانتهاء، اضغط على زر \"حفظ\" لتسجيل النتيجة.";
            label4.TextAlign = ContentAlignment.TopCenter;
            label4.UseMnemonic = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(322, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(212, 127);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 30;
            pictureBox2.TabStop = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.OliveDrab;
            btnHome.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(477, 348);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(177, 51);
            btnHome.TabIndex = 31;
            btnHome.Text = "الرجوع للصفحة الرئيسية";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // AddParticipationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHome);
            Controls.Add(pictureBox2);
            Controls.Add(label4);
            Controls.Add(txtRank);
            Controls.Add(btnSave);
            Controls.Add(cmbParticipant);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbEvent);
            Controls.Add(label1);
            Name = "AddParticipationForm";
            Text = "إضافة مشاركة";
            Load += AddParticipationForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbEvent;
        private Label label2;
        private Label label3;
        private ComboBox cmbParticipant;
        private Button btnSave;
        private TextBox txtRank;
        private Label label4;
        private PictureBox pictureBox2;
        private Button btnHome;
    }
}