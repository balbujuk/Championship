namespace Championship
{
    partial class RegisterIndividualForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterIndividualForm));
            btnSave = new Button();
            txtId = new TextBox();
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            btnHome = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.AutoSize = true;
            btnSave.BackColor = Color.OliveDrab;
            btnSave.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(43, 343);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(222, 40);
            btnSave.TabIndex = 0;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtId
            // 
            txtId.BackColor = Color.OliveDrab;
            txtId.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtId.Location = new Point(43, 189);
            txtId.Name = "txtId";
            txtId.Size = new Size(222, 35);
            txtId.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.BackColor = Color.OliveDrab;
            txtName.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(43, 272);
            txtName.Name = "txtName";
            txtName.Size = new Size(222, 35);
            txtName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 137);
            label1.Name = "label1";
            label1.Size = new Size(121, 30);
            label1.TabIndex = 4;
            label1.Text = "رقم المشارك";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 227);
            label2.Name = "label2";
            label2.Size = new Size(126, 30);
            label2.TabIndex = 5;
            label2.Text = "اسم المشارك";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Dubai", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.ImageAlign = ContentAlignment.MiddleRight;
            label3.Location = new Point(366, 159);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(371, 160);
            label3.TabIndex = 29;
            label3.Text = "في هذه الصفحة يتم إدخال بيانات المشارك الفردي\r\n من خلال كتابة رقم المشارك واسمه\r\n بعد الانتهاء من إدخال المعلومات\r\n اضغط على زر \"حفظ\" \r\nلإضافة المشارك إلى النظام 💕";
            label3.TextAlign = ContentAlignment.TopCenter;
            label3.UseMnemonic = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(271, 11);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(239, 145);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 31;
            pictureBox2.TabStop = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.OliveDrab;
            btnHome.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(474, 352);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(177, 51);
            btnHome.TabIndex = 32;
            btnHome.Text = "الرجوع للصفحة الرئيسية";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // RegisterIndividualForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(749, 451);
            Controls.Add(btnHome);
            Controls.Add(pictureBox2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Controls.Add(btnSave);
            Name = "RegisterIndividualForm";
            Text = "إضافة مشارك فردي ";
            Load += RegisterIndividualForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private TextBox txtId;
        private TextBox txtName;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox2;
        private Button btnHome;
    }
}