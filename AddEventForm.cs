using System;
using System.IO;
using System.Windows.Forms;

namespace Championship
{
    // نموذج إضافة فعالية جديدة
    public partial class AddEventForm : Form
    {
        // مسار ملف الفعاليات
        string path = "Data/events.csv";

        // المُنشئ
        public AddEventForm()
        {
            InitializeComponent();

            // تعبئة قائمة نوع الفعالية
            cmbEventType.Items.AddRange(new string[] { "اكادمية", "رياضية", "مهارات" });

            // تعبئة قائمة نوع المشاركة
            cmbParticipationType.Items.AddRange(new string[] { "Individual", "Team" });
        }

        // زر حفظ الفعالية
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            // التحقق من وجود ملف الفعاليات
            if (!File.Exists(path))
                File.Create(path).Close();

            // حفظ بيانات الفعالية في الملف
            File.AppendAllText(path,
                $"{txtEventId.Text}," +
                $"{txtEventName.Text}," +
                $"{cmbEventType.Text}," +
                $"{cmbParticipationType.Text}{Environment.NewLine}");

            // رسالة تأكيد الإضافة
            MessageBox.Show("تم إضافة الفعالية");

            // إغلاق الصفحة
            this.Close();
        }

        // حدث الضغط على العنوان
        private void label1_Click(object sender, EventArgs e)
        {

        }

        // حدث تغيير نوع الفعالية
        private void cmbEventType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // زر الرجوع للصفحة الرئيسية
        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["MainForm"].Show();
        }

        private void cmbParticipationType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}