using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Championship
{
    // نموذج تسجيل مشارك فردي
    public partial class RegisterIndividualForm : Form
    {
        // مسار ملف المشاركين
        string path = "Data/participants.csv";

        // المُنشئ
        public RegisterIndividualForm()
        {
            InitializeComponent();
        }

        // حدث الضغط على العنوان
        private void label1_Click(object sender, EventArgs e)
        {

        }

        // زر حفظ المشارك
        private void btnSave_Click(object sender, EventArgs e)
        {
            // التحقق من صحة الاسم
            if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("القيمة غير صحيحة، يرجى إدخال اسم صحيح بدون أرقام");
                return;
            }

            // التأكد أن ملف البيانات موجود
            if (!File.Exists(path))
                File.Create(path).Close();

            // قراءة المشاركين من الملف
            var lines = File.ReadAllLines(path);

            // حساب عدد المشاركين الفرديين
            int individualCount = lines.Count(l => l.Split(',')[2] == "Individual");

            // التحقق من الحد الأقصى للمشاركين
            if (individualCount >= 20)
            {
                MessageBox.Show("تم الوصول للحد الأقصى 20 مشارك فردي");
                return;
            }

            // قراءة بيانات المشاركين
            var participants = File.ReadAllLines(path)
                .Select(line => line.Split(','))
                .ToList();

            // التحقق من تكرار الرقم
            bool idExists = participants.Any(p => p[0] == txtId.Text);

            // التحقق من تكرار الاسم
            bool nameExists = participants.Any(p => p[1] == txtName.Text);

            // رسالة عند تكرار الرقم
            if (idExists)
            {
                MessageBox.Show("رقم المشارك موجود مسبقًا");
                return;
            }

            // رسالة عند تكرار الاسم
            if (nameExists)
            {
                MessageBox.Show("اسم المشارك موجود مسبقًا");
                return;
            }

            // تخزين بيانات المشارك
            File.AppendAllText(path,
                $"{txtId.Text},{txtName.Text},Individual{Environment.NewLine}");

            // رسالة نجاح التسجيل
            MessageBox.Show("تم التسجيل بنجاح");

            // إغلاق الصفحة
            this.Close();
        }

        // حدث تحميل الصفحة
        private void RegisterIndividualForm_Load(object sender, EventArgs e)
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