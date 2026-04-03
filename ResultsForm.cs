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
    public partial class ResultsForm : Form
    {

        string eventPath = "Data/events.csv";
        string participantPath = "Data/participants.csv";
        string participationPath = "Data/participations.csv";

        public ResultsForm()
        {
            InitializeComponent();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Name", "اسم المشارك");
            dataGridView1.Columns.Add("Points", "النقاط");
            dataGridView1.Columns.Add("Rank", "المركز");
            LoadEvents();
        }

        void LoadEvents()
        {
            var events = File.ReadAllLines("Data/events.csv")
       .Select(line => line.Split(','))
       .Select(e => new
       {
           Id = e[0],
           Name = e[1]
       })
       .ToList();

            cmbEvent.DataSource = events;
            cmbEvent.DisplayMember = "Name";   // الذي يظهر للمستخدم
            cmbEvent.ValueMember = "Id";       // القيمة الحقيقية
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            var participations = File.ReadAllLines(participationPath);
            var participants = File.ReadAllLines(participantPath);

            string selectedEventId = cmbEvent.SelectedValue.ToString();

            var results = participations
                .Select(line => line.Split(','))
                .Where(p => p[0] == selectedEventId)
                .Select(p => new
                {
                    Id = p[1],
                    Points = int.Parse(p[3])
                })
                .ToList();

            foreach (var r in results)
            {
                var participantLine = participants
                    .Select(line => line.Split(','))
                    .FirstOrDefault(p => p[0] == r.Id);

                if (participantLine == null)
                    continue;

                var name = participantLine[1];

                bool alreadyExists = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Any(row => row.Cells[0].Value?.ToString() == name);

                if (alreadyExists)
                    continue;

                dataGridView1.Rows.Add(name, r.Points, "");
            }

            // إعادة ترتيب النتائج حسب النقاط
            var rows = dataGridView1.Rows
                .Cast<DataGridViewRow>()
                .Where(r => !r.IsNewRow)
                .OrderByDescending(r => int.Parse(r.Cells[1].Value.ToString()))
                .ToList();

            dataGridView1.Rows.Clear();

            int position = 1;

            foreach (var row in rows)
            {
                dataGridView1.Rows.Add(
                    row.Cells[0].Value,
                    row.Cells[1].Value,
                    "المركز " + position
                );

                position++;
            }
        }


        private void ResultsForm_Load(object sender, EventArgs e)
        {
            LoadEvents();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbEvent_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ResultsForm_Load_1(object sender, EventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["MainForm"].Show();
        }
    }
}