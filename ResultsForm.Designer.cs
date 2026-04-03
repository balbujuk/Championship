namespace Championship
{
    partial class ResultsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResultsForm));
            btnShow = new Button();
            cmbEvent = new ComboBox();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            label12 = new Label();
            pictureBox2 = new PictureBox();
            btnHome = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.BackColor = Color.OliveDrab;
            btnShow.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShow.Location = new Point(428, 348);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(133, 57);
            btnShow.TabIndex = 28;
            btnShow.Text = "أظهر النتيجة";
            btnShow.UseVisualStyleBackColor = false;
            btnShow.Click += btnShow_Click;
            // 
            // cmbEvent
            // 
            cmbEvent.BackColor = Color.OliveDrab;
            cmbEvent.FormattingEnabled = true;
            cmbEvent.Location = new Point(411, 282);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(187, 23);
            cmbEvent.TabIndex = 27;
            cmbEvent.SelectedIndexChanged += cmbEvent_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            label3.Location = new Point(622, 281);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 26;
            label3.Text = "اختر الفعالية";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.Silver;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 242);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(344, 191);
            dataGridView1.TabIndex = 29;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // label12
            // 
            label12.Font = new Font("Dubai", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(372, 60);
            label12.Name = "label12";
            label12.Size = new Size(346, 133);
            label12.TabIndex = 31;
            label12.Text = "في هذه الصفحة يتم اختيار الفعالية من القائمة\r\n ثم الضغط على زر \r\n\"إظهار النتيجة\"\r\n لعرض نتائج المشاركين في الجزء السفلي من الشاشة \r\nحيث يتم توضيح النقاط والترتيب لكل مشارك أو فريق ❣️";
            label12.TextAlign = ContentAlignment.TopCenter;
            label12.UseMnemonic = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(44, 85);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(240, 137);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 32;
            pictureBox2.TabStop = false;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.OliveDrab;
            btnHome.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.Location = new Point(581, 353);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(137, 52);
            btnHome.TabIndex = 34;
            btnHome.Text = "الرجوع للصفحة الرئيسية";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(747, 445);
            Controls.Add(btnHome);
            Controls.Add(pictureBox2);
            Controls.Add(label12);
            Controls.Add(dataGridView1);
            Controls.Add(btnShow);
            Controls.Add(cmbEvent);
            Controls.Add(label3);
            Name = "ResultsForm";
            Text = "النتائج";
            Load += ResultsForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnShow;
        private ComboBox cmbEvent;
        private Label label3;
        private DataGridView dataGridView1;
        private Label label12;
        private PictureBox pictureBox2;
        private Button btnHome;
    }
}