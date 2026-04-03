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
    // نموذج تسجيل فريق
    public partial class RegisterTeamForm : Form
    {
        // مسار ملف الفرق
        string teamPath = "Data/teams.csv";

        // مسار ملف المشاركين
        string participantPath = "Data/participants.csv";

        // المُنشئ
        public RegisterTeamForm()
        {
            InitializeComponent();
        }

        // حدث دخول المجموعة
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        // حدث تغيير النص
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        // حدث تغيير النص
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        // حدث الضغط على عنوان
        private void label7_Click(object sender, EventArgs e)
        {

        }

        // حدث الضغط على عنوان
        private void label5_Click(object sender, EventArgs e)
        {

        }

        // حدث تغيير النص
        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        // حدث تغيير النص
        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        // حدث تغيير النص
        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        // حدث الضغط على عنوان
        private void label1_Click(object sender, EventArgs e)
        {

        }

        // حدث الضغط على عنوان
        private void label2_Click(object sender, EventArgs e)
        {

        }

        // حدث الضغط على عنوان
        private void label6_Click(object sender, EventArgs e)
        {

        }

        // زر حفظ الفريق
        private void btnSave_Click(object sender, EventArgs e)
        {
            // مصفوفة أسماء الفريق والأعضاء
            TextBox[] names = { txtTeamName, txtM1Name, txtM2Name, txtM3Name, txtM4Name, txtM5Name };

            // التحقق من صحة الأسماء
            foreach (TextBox t in names)
            {
                if (!string.IsNullOrWhiteSpace(t.Text) && t.Text.Any(char.IsDigit))
                {
                    MessageBox.Show("الرجاء إدخال أسماء صحيحة بدون أرقام");
                    return;
                }
            }

            // التحقق من وجود ملف الفرق
            if (!File.Exists(teamPath))
                File.Create(teamPath).Close();

            // قراءة الفرق المسجلة
            var teams = File.ReadAllLines(teamPath);

            // التحقق من الحد الأقصى للفرق
            if (teams.Length >= 4)
            {
                MessageBox.Show("لا يمكن تسجيل أكثر من 4 فرق");
                return;
            }

            // قائمة أعضاء الفريق
            List<(string Id, string Name)> members = new List<(string, string)>
{
    (txtM1Id.Text, txtM1Name.Text),
    (txtM2Id.Text, txtM2Name.Text),
    (txtM3Id.Text, txtM3Name.Text),
    (txtM4Id.Text, txtM4Name.Text),
    (txtM5Id.Text, txtM5Name.Text)
};

            // إزالة الأعضاء الفارغين
            members = members
                .Where(m => !string.IsNullOrWhiteSpace(m.Id))
                .ToList();

            // التحقق من عدد الأعضاء
            if (members.Count > 5)
            {
                MessageBox.Show("لا يمكن أن يزيد عدد الأعضاء عن 5");
                return;
            }

            // التحقق من الحد الأدنى للأعضاء
            if (members.Count <= 1)
            {
                MessageBox.Show("يجب إدخال عضوين على الأقل");
                return;
            }

            // قراءة المشاركين المسجلين
            var participants = File.Exists("Data/participants.csv")
    ? File.ReadAllLines("Data/participants.csv")
        .Select(line => line.Split(','))
        .ToList()
    : new List<string[]>();

            // الحصول على معرفات المشاركين الفرديين
            var individualIds = participants
                .Where(p => p[2] == "Individual")
                .Select(p => p[0])
                .ToList();

            // التحقق من تعارض العضوية
            bool conflict = members.Any(m => individualIds.Contains(m.Id));

            if (conflict)
            {
                MessageBox.Show("أحد الأعضاء مسجل كمشارك فردي");
                return;
            }

            // تحويل الأعضاء إلى نص
            string membersString = string.Join("-",
                   members.Select(m => $"{m.Id}:{m.Name}"));

            // حفظ الفريق في ملف الفرق
            File.AppendAllText("Data/teams.csv",
                $"{txtTeamId.Text},{txtTeamName.Text},{membersString}{Environment.NewLine}");

            // إضافة الفريق إلى ملف المشاركين
            File.AppendAllText("Data/participants.csv",
    $"{txtTeamId.Text},{txtTeamName.Text},Team{Environment.NewLine}");

            // رسالة نجاح التسجيل
            MessageBox.Show("تم تسجيل الفريق");

            // إغلاق الصفحة
            this.Close();
        }

        // زر الرجوع للصفحة الرئيسية
        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["MainForm"].Show();
        }
    }
}