namespace Championship
{
    // النموذج الرئيسي للتطبيق
    public partial class MainForm : Form
    {
        // المُنشئ
        public MainForm()
        {
            InitializeComponent();
        }

        // زر تسجيل مشارك فردي
        private void btnRegisterIndividual_Click(object sender, EventArgs e)
        {
            new RegisterIndividualForm().ShowDialog();
        }

        // زر تسجيل فريق
        private void btnRegisterTeam_Click(object sender, EventArgs e)
        {
            new RegisterTeamForm().ShowDialog();
        }

        // زر إضافة فعالية
        private void btnAddEvent_Click(object sender, EventArgs e)
        {
            new AddEventForm().ShowDialog();
        }

        // زر إضافة مشاركة في فعالية
        private void btnAddParticipation_Click(object sender, EventArgs e)
        {
            new AddParticipationForm().ShowDialog();
        }

        // زر عرض النتائج
        private void btnResults_Click(object sender, EventArgs e)
        {
            new ResultsForm().ShowDialog();
        }

        // زر تسجيل فريق (حدث إضافي)
        private void btnRegisterTeam_Click_1(object sender, EventArgs e)
        {
            RegisterTeamForm form = new RegisterTeamForm();
            form.Show();
        }

        // زر إضافة فعالية (حدث إضافي)
        private void btnAddEvent_Click_1(object sender, EventArgs e)
        {
            AddEventForm form = new AddEventForm();
            form.ShowDialog();
        }

        // حدث الضغط على الصورة الأولى
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        // حدث الضغط على الصورة الثانية
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        // حدث الضغط على العنوان
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}