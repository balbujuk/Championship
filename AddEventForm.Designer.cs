
namespace Championship
{
    partial class AddEventForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEventForm));
            cmbEventType = new ComboBox();
            Labe3 = new Label();
            Labe2 = new Label();
            Label = new Label();
            cmbParticipationType = new ComboBox();
            Labe4 = new Label();
            btnSave = new Button();
            txtEventId = new TextBox();
            txtEventName = new TextBox();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            btnHome = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // cmbEventType
            // 
            cmbEventType.BackColor = Color.OliveDrab;
            cmbEventType.FormattingEnabled = true;
            cmbEventType.Location = new Point(80, 247);
            cmbEventType.Name = "cmbEventType";
            cmbEventType.Size = new Size(178, 25);
            cmbEventType.TabIndex = 10;
            cmbEventType.SelectedIndexChanged += cmbEventType_SelectedIndexChanged;
            // 
            // Labe3
            // 
            Labe3.AutoSize = true;
            Labe3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Labe3.Location = new Point(140, 224);
            Labe3.Name = "Labe3";
            Labe3.Size = new Size(83, 20);
            Labe3.TabIndex = 9;
            Labe3.Text = "نوع الفعالية";
            // 
            // Labe2
            // 
            Labe2.AutoSize = true;
            Labe2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Labe2.Location = new Point(140, 160);
            Labe2.Name = "Labe2";
            Labe2.Size = new Size(87, 20);
            Labe2.TabIndex = 8;
            Labe2.Text = "اسم الفعالية";
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Label.Location = new Point(132, 87);
            Label.Name = "Label";
            Label.Size = new Size(83, 20);
            Label.TabIndex = 7;
            Label.Text = "رقم الفعالية";
            // 
            // cmbParticipationType
            // 
            cmbParticipationType.BackColor = Color.OliveDrab;
            cmbParticipationType.FormattingEnabled = true;
            cmbParticipationType.Location = new Point(80, 318);
            cmbParticipationType.Name = "cmbParticipationType";
            cmbParticipationType.Size = new Size(178, 25);
            cmbParticipationType.TabIndex = 12;
            cmbParticipationType.SelectedIndexChanged += cmbParticipationType_SelectedIndexChanged;
            // 
            // Labe4
            // 
            Labe4.AutoSize = true;
            Labe4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            Labe4.Location = new Point(132, 286);
            Labe4.Name = "Labe4";
            Labe4.Size = new Size(91, 20);
            Labe4.TabIndex = 13;
            Labe4.Text = "نوع المشاركة";
            Labe4.Click += label4_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.OliveDrab;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(66, 387);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(215, 33);
            btnSave.TabIndex = 24;
            btnSave.Text = "حفظ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click_1;
            // 
            // txtEventId
            // 
            txtEventId.BackColor = Color.OliveDrab;
            txtEventId.Location = new Point(80, 120);
            txtEventId.Name = "txtEventId";
            txtEventId.Size = new Size(178, 25);
            txtEventId.TabIndex = 25;
            // 
            // txtEventName
            // 
            txtEventName.BackColor = Color.OliveDrab;
            txtEventName.Location = new Point(80, 186);
            txtEventName.Name = "txtEventName";
            txtEventName.Size = new Size(178, 25);
            txtEventName.TabIndex = 26;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Dubai", 14.2499981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.ImageAlign = ContentAlignment.MiddleRight;
            label1.Location = new Point(375, 199);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(361, 128);
            label1.TabIndex = 28;
            label1.Text = "في هذه الصفحة يتم إدخال رقم واسم الفعالية\r\n ثم تحديد نوعها ونوع المشاركة (فردية أو جماعية)\r\nبعد الانتهاء، اضغط على \"حفظ\"\r\n لإضافة الفعالية إلى النظام ❣️";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.UseMnemonic = false;
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(343, 33);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(212, 127);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 29;
            pictureBox2.TabStop = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.OliveDrab;
            btnHome.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(462, 369);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(177, 51);
            btnHome.TabIndex = 30;
            btnHome.Text = "الرجوع للصفحة الرئيسية";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // AddEventForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 510);
            Controls.Add(btnHome);
            Controls.Add(pictureBox2);
            Controls.Add(label1);
            Controls.Add(txtEventName);
            Controls.Add(txtEventId);
            Controls.Add(btnSave);
            Controls.Add(Labe4);
            Controls.Add(cmbParticipationType);
            Controls.Add(cmbEventType);
            Controls.Add(Labe3);
            Controls.Add(Labe2);
            Controls.Add(Label);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "AddEventForm";
            Text = "إضافة فعالية";
            Load += AddEventForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void AddEventForm_Load(object sender, EventArgs e)
        {
            
        }

        private void label4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private ComboBox cmbEventType;
        private Label Labe3;
        private Label Labe2;
        private Label Label;
        private ComboBox cmbParticipationType;
        private Label Labe4;
        private Button btnSave;
        private TextBox txtEventId;
        private TextBox txtEventName;
        private Label label1;
        private PictureBox pictureBox2;
        private Button btnHome;
    }
}