using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Championship
{
    // نموذج إضافة مشاركة في فعالية
    public partial class AddParticipationForm : Form
    {
        // مسارات ملفات البيانات
        string eventPath = "Data/events.csv";
        string participantPath = "Data/participants.csv";
        string participationPath = "Data/participations.csv";
        string rankPath = "Data/rankpoints.csv";

        // المُنشئ
        public AddParticipationForm()
        {
            InitializeComponent();

            // تحميل الفعاليات
            LoadData();

            // تحميل المشاركين
            LoadParticipantsByEventType();
        }

        // دالة تحميل الفعاليات
        void LoadData()
        {
            // قراءة ملف الفعاليات
            var events = File.ReadAllLines("Data/events.csv")
        .Select(line => line.Split(','))
        .Select(e => new
        {
            Id = e[0],
            Name = e[1],
            EventType = e[2] // Individual or Team
        })
        .ToList();

            // عرض الفعاليات في القائمة
            cmbEvent.DataSource = events;
            cmbEvent.DisplayMember = "Name";
            cmbEvent.ValueMember = "Id";
        }

        // زر حفظ المشاركة
        private void btnSave_Click_1(object sender, EventArgs e)
        {
            // التحقق من اختيار الفعالية والمشارك
            if (cmbEvent.SelectedValue == null || cmbParticipant.SelectedValue == null)
            {
                MessageBox.Show("الرجاء اختيار الفعالية والمشارك");
                return;
            }

            // قراءة المشاركات المسجلة
            var participations = File.Exists(participationPath)
            ? File.ReadAllLines(participationPath)
            : new string[] { };

            // حساب عدد مشاركات المشارك
            int count = participations.Count(p =>
                p.Split(',')[1] == cmbParticipant.Text);

            // التحقق من الحد الأقصى للمشاركات
            if (count >= 5)
            {
                MessageBox.Show("لا يمكن المشاركة بأكثر من 5 فعاليات");
                return;
            }

            // قراءة نوع الفعالية
            var events = File.ReadAllLines("Data/events.csv")
                .Select(line => line.Split(','))
                .ToList();

            // الحصول على الفعالية المختارة
            string selectedEventId = cmbEvent.SelectedValue.ToString();
            var eventData = events.First(e => e[0] == selectedEventId);

            // نوع المشاركة في الفعالية
            string eventParticipationType = eventData[3]; // Individual or Team

            // قراءة المشاركين
            var participants = File.ReadAllLines("Data/participants.csv")
                .Select(line => line.Split(','))
                .ToList();

            // الحصول على المشارك المختار
            string selectedParticipantId = cmbParticipant.SelectedValue.ToString();
            var participantData = participants.First(p => p[0] == selectedParticipantId);

            // نوع المشارك
            string participantType = participantData[2];

            // تنظيف النصوص
            eventParticipationType = eventParticipationType.Trim().ToLower();
            participantType = participantType.Trim().ToLower();

            // مقارنة نوع المشاركة
            if (eventParticipationType.Trim().ToLower() != participantType.Trim().ToLower())
            {
                MessageBox.Show("نوع المشاركة غير متوافق مع نوع الفعالية");
                return;
            }

            // قراءة ملف النقاط
            var rankLines = File.ReadAllLines(rankPath);

            // حساب النقاط حسب الترتيب
            int points = rankLines
                .Where(r => r.Split(',')[0] == txtRank.Text)
                .Select(r => int.Parse(r.Split(',')[1]))
                .FirstOrDefault();

            // التحقق من التكرار
            if (File.Exists("Data/participations.csv"))
            {
                // قراءة المشاركات
                var participation = File.ReadAllLines("Data/participations.csv");

                // التحقق إذا كان المشارك مسجل
                bool alreadyRegistered = participation.Any(line =>
                {
                    var parts = line.Split(',');

                    return parts[0] == selectedEventId &&
                           parts[1] == selectedParticipantId;
                });

                // رسالة التكرار
                if (alreadyRegistered)
                {
                    MessageBox.Show("هذا المشارك مسجل مسبقًا في هذه الفعالية");
                    return;
                }
            }

            // حفظ المشاركة
            File.AppendAllText(participationPath,
    $"{selectedEventId}," +
    $"{selectedParticipantId}," +
    $"{txtRank.Text}," +
    $"{points}{Environment.NewLine}");

            // رسالة نجاح
            MessageBox.Show("تم تسجيل المشاركة");

            // تفريغ حقل الترتيب
            txtRank.Text = null;
        }

        // حدث تغيير الفعالية
        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {
            // تحميل المشاركين حسب الفعالية
            LoadParticipantsByEventType();
        }

        // دالة تحميل المشاركين
        void LoadParticipantsByEventType()
        {
            // التحقق من وجود الملف
            if (!File.Exists(participantPath))
            {
                MessageBox.Show("لا يوجد مشاركين مسجلين");
                return;
            }

            // قراءة المشاركين
            var participants = File.ReadAllLines(participantPath)
                .Select(line => line.Split(','))
                .Where(p => p.Length >= 3)
                .Select(p => new
                {
                    Id = p[0],
                    Name = p[1],
                    Type = p[2]
                })
                .ToList();

            // عرض المشاركين في القائمة
            cmbParticipant.DataSource = null;
            cmbParticipant.DataSource = participants;
            cmbParticipant.DisplayMember = "Name";
            cmbParticipant.ValueMember = "Id";
        }

        // حدث تغيير المشارك
        private void cmbParticipant_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // حدث إضافي لتغيير الفعالية
        private void cmbEvent_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            // التحقق من اختيار الفعالية
            if (cmbEvent.SelectedValue == null)
            {
                MessageBox.Show("يرجى اختيار الفعالية أولاً");
                return;
            }

            // الحصول على معرف الفعالية
            string selectedEventId = cmbEvent.SelectedValue.ToString();
        }

        // تحميل الصفحة
        private void AddParticipationForm_Load(object sender, EventArgs e)
        {

        }

        // حدث إضافي لتغيير الفعالية
        private void cmbEvent_SelectedIndexChanged_2(object sender, EventArgs e)
        {

        }

        // زر الرجوع للصفحة الرئيسية
        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["MainForm"].Show();
        }
    }
}