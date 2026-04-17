using Microsoft.EntityFrameworkCore.Query.Internal;
using SportclubStart.Entities;
using System.Runtime.InteropServices;

namespace SportclubStart
{
    public partial class Form1 : Form
    {
        DBFuncs db = new DBFuncs();

        int? varId = null;

        enum tables
        {
            Attendances,
            Sportsmen,
            Coaches,
            Reports
        }

        enum uiMode
        {
            Create,
            Edit,
            View
        }
        enum reportMode
        {
            Truants,
            Coaches,
            Activity
        }

        public Form1()
        {
            InitializeComponent();
            starter();
        }

        void starter()
        {
            loadData(tables.Attendances);
            comboBox1.SelectedIndex = 0;
            cmbFuncsSport.SelectedIndex = 0;
            cmbFuncsCoach.SelectedIndex = 0;

            spawnAttendances(uiMode.Create);
        }

        void loadData(tables mode)
        {
            switch (mode)
            {
                case tables.Attendances:
                    dataGridView1.DataSource = db.Attendances
                        .Select(a => new
                        {
                            a.Id,
                            SportsmanName = a.Sportsman.FullName,
                            CoachName = a.Coach.FullName,
                            a.TrainingDate,
                            a.isAttended
                        })
                        .ToList();
                    break;
                case tables.Sportsmen:
                    dataGridView1.DataSource = db.Sportsmen.ToList();
                    break;
                case tables.Coaches:
                    dataGridView1.DataSource = db.Coaches.ToList();
                    break;
                case tables.Reports:

                    break;
            }
        }

        void spawnAttendances(uiMode mode)
        {
            tableAttendances.Controls.Clear();
            tableAttendances.RowCount = 6;
            tableAttendances.ColumnCount = 2;

            var lblSportsman = new Label() { Text = "Спортсмен", Dock = DockStyle.Fill };
            var cmbSportsman = new ComboBox()
            {
                DataSource = db.Sportsmen.ToList(),
                ValueMember = "Id",
                DisplayMember = "FullName",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill
            };

            var lblCoaches = new Label() { Text = "Тренер", Dock = DockStyle.Fill };
            var cmbCoaches = new ComboBox()
            {
                DataSource = db.Coaches.ToList(),
                ValueMember = "Id",
                DisplayMember = "FullName",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Dock = DockStyle.Fill
            };

            var lblDate = new Label() { Text = "Дата занятия", Dock = DockStyle.Fill };
            var dateDate = new DateTimePicker() { };

            var lblAttend = new Label() { Text = "Присутствовал(а)", Dock = DockStyle.Fill };
            var checkAttend = new CheckBox() { Dock = DockStyle.Fill };

            switch (mode)
            {
                case uiMode.Create:

                    Button btnCreate = new Button() { Text = "Добавить", Dock = DockStyle.Fill };
                    btnCreate.Click += (s, e) =>
                    {
                        Attendance attendance = new Attendance()
                        {
                            SportsmanId = db.Sportsmen.FirstOrDefault(s => s.Id == (int?)cmbSportsman.SelectedValue)?.Id,
                            CoachId = db.Coaches.FirstOrDefault(c => c.Id == (int?)cmbCoaches.SelectedValue)?.Id,
                            TrainingDate = dateDate.Value,
                            isAttended = checkAttend.Checked
                        };
                        db.AddAttendance(attendance);
                        loadData(tables.Attendances);
                    };
                    tableAttendances.Controls.Add(btnCreate, 0, 5);

                    break;
                case uiMode.Edit:
                    Button btnEdit = new Button() { Text = "Редактировать", Dock = DockStyle.Fill };
                    btnEdit.Click += (s, e) =>
                    {
                        Attendance attendance = new Attendance()
                        {
                            SportsmanId = db.Sportsmen.FirstOrDefault(s => s.Id == (int?)cmbSportsman.SelectedValue)?.Id,
                            CoachId = db.Coaches.FirstOrDefault(c => c.Id == (int?)cmbCoaches.SelectedValue)?.Id,
                            TrainingDate = dateDate.Value,
                            isAttended = checkAttend.Checked
                        };
                        db.EditAttendance(varId, attendance);
                        loadData(tables.Attendances);
                    };

                    Button btnDelete = new Button() { Text = "Удалить", Dock = DockStyle.Fill };
                    btnDelete.Click += (s, e) =>
                    {
                        db.DeleteAttendance(varId);
                        varId = null;
                        loadData(tables.Attendances);
                    };
                    tableAttendances.Controls.Add(btnEdit, 0, 5);
                    tableAttendances.Controls.Add(btnDelete, 1, 5);



                    break;
            }

            tableAttendances.Controls.Add(lblSportsman, 0, 0);
            tableAttendances.Controls.Add(cmbSportsman, 1, 0);

            tableAttendances.Controls.Add(lblCoaches, 0, 1);
            tableAttendances.Controls.Add(cmbCoaches, 1, 1);

            tableAttendances.Controls.Add(lblDate, 0, 2);
            tableAttendances.SetColumnSpan(dateDate, 2);
            tableAttendances.Controls.Add(dateDate, 0, 3);

            tableAttendances.Controls.Add(lblAttend, 0, 4);
            tableAttendances.Controls.Add(checkAttend, 1, 4);
        }

        void spawnSportsmen(uiMode mode)
        {
            tableSport.Controls.Clear();

            var lblName = new Label() { Text = "Имя", Dock = DockStyle.Fill };
            var txtName = new TextBox() { Dock = DockStyle.Fill };

            var lblBirth = new Label() { Text = "День рождения" };
            var dateBirth = new DateTimePicker() { Dock = DockStyle.Fill };

            var lblPhone = new Label() { Text = "Телефон родителя", Dock = DockStyle.Fill };
            var txtPhone = new TextBox() { Dock = DockStyle.Fill };

            switch (mode)
            {
                case uiMode.Create:
                    Button btnCreate = new Button() { Text = "Добавить", Dock = DockStyle.Fill };
                    btnCreate.Click += (s, e) =>
                    {
                        Sportsman sportsman = new Sportsman()
                        {
                            FullName = txtName.Text,
                            Birthday = dateBirth.Value,
                            ParentPhone = txtPhone.Text
                        };
                        db.AddSportsman(sportsman);
                        loadData(tables.Sportsmen);
                    };
                    tableSport.Controls.Add(btnCreate, 0, 4);

                    break;

                case uiMode.Edit:
                    Button btnEdit = new Button() { Text = "Редактировать", Dock = DockStyle.Fill };
                    btnEdit.Click += (s, e) =>
                    {
                        Sportsman sportsman = new Sportsman()
                        {
                            FullName = txtName.Text,
                            Birthday = dateBirth.Value,
                            ParentPhone = txtPhone.Text
                        };
                        db.EditSportsman(varId, sportsman);
                        loadData(tables.Sportsmen);
                    };

                    Button btnDelete = new Button() { Text = "Удалить", Dock = DockStyle.Fill };
                    btnDelete.Click += (s, e) =>
                    {
                        db.DeleteSportsman(varId);
                        varId = null;
                        loadData(tables.Sportsmen);
                    };
                    tableSport.Controls.Add(btnEdit, 0, 4);
                    tableSport.Controls.Add(btnDelete, 1, 4);

                    break;
            }

            tableSport.Controls.Add(lblName, 0, 0);
            tableSport.Controls.Add(txtName, 1, 0);

            tableSport.Controls.Add(lblBirth, 0, 1);
            tableSport.SetColumnSpan(dateBirth, 2);
            tableSport.Controls.Add(dateBirth, 0, 2);

            tableSport.Controls.Add(lblPhone, 0, 3);
            tableSport.Controls.Add(txtPhone, 1, 3);
        }

        void spawnCoaches(uiMode mode)
        {
            tableCoach.Controls.Clear();

            var lblName = new Label() { Text = "Имя", Dock = DockStyle.Fill };
            var txtName = new TextBox() { Dock = DockStyle.Fill };

            var lblType = new Label() { Text = "Вид спорта", Dock = DockStyle.Fill };
            var txtType = new TextBox() { Dock = DockStyle.Fill };

            switch (mode)
            {
                case uiMode.Create:
                    Button btnCreate = new Button() { Text = "Добавить", Dock = DockStyle.Fill };
                    btnCreate.Click += (s, e) =>
                    {
                        Coach coach = new Coach()
                        {
                            FullName = txtName.Text,
                            SportType = txtType.Text
                        };
                        db.AddCoach(coach);
                        loadData(tables.Coaches);
                    };
                    tableCoach.Controls.Add(btnCreate, 0, 2);

                    break;

                case uiMode.Edit:
                    Button btnEdit = new Button() { Text = "Редактировать", Dock = DockStyle.Fill };
                    btnEdit.Click += (s, e) =>
                    {
                        Coach coach = new Coach()
                        {
                            FullName = txtName.Text,
                            SportType = txtType.Text
                        };
                        db.EditCoach(varId, coach);
                        loadData(tables.Coaches);
                    };

                    Button btnDelete = new Button() { Text = "Удалить", Dock = DockStyle.Fill };
                    btnDelete.Click += (s, e) =>
                    {
                        db.DeleteCoach(varId);
                        varId = null;
                        loadData(tables.Coaches);
                    };
                    tableCoach.Controls.Add(btnEdit, 0, 2);
                    tableCoach.Controls.Add(btnDelete, 1, 2);

                    break;
            }

            tableCoach.Controls.Add(lblName, 0, 0);
            tableCoach.Controls.Add(txtName, 1, 0);

            tableCoach.Controls.Add(lblType, 0, 1);
            tableCoach.Controls.Add(txtType, 1, 1);
        }

        void spawnReports(reportMode mode)
        {
            tableReports.Controls.Clear();
            switch (mode)
            {
                case reportMode.Truants:
                    tableReports.RowCount = 6;
                    tableReports.ColumnCount = 2;
                    var lblDateStart = new Label() { Text = "C", Dock = DockStyle.Fill };
                    var dateStart = new DateTimePicker() { Dock = DockStyle.Fill };

                    var lblDateEnd = new Label() { Text = "По", Dock = DockStyle.Fill };
                    var dateEnd = new DateTimePicker() { Dock = DockStyle.Fill };

                    Button button = new Button() { Text = "Вывести", Dock = DockStyle.Fill };
                    button.Click += (s, e) =>
                    {
                        dataGridView1.DataSource = db.Attendances
                            .Where(a =>
                            a.isAttended == false &&
                            dateStart.Value <= a.TrainingDate && a.TrainingDate <= dateEnd.Value
                            )
                            .Select(a => new
                            {
                                a.Id,
                                SportsmanName = a.Sportsman.FullName,
                                CoachName = a.Coach.FullName,
                                a.TrainingDate,
                                a.isAttended
                            })
                            .ToList();
                    };

                    tableReports.Controls.Add(lblDateStart, 0, 0);
                    tableReports.SetColumnSpan(dateStart, 2);
                    tableReports.Controls.Add(dateStart, 0, 1);

                    tableReports.Controls.Add(lblDateEnd, 0, 2);
                    tableReports.SetColumnSpan(dateEnd, 2);
                    tableReports.Controls.Add(dateEnd, 0, 3);

                    tableReports.Controls.Add(button, 0, 4);

                    break;
                case reportMode.Coaches:
                    //var lblCoach = new Label() { Text = "Тренер:", Dock = DockStyle.Fill };
                    //var cmbCoach = new ComboBox()
                    //{
                    //    DataSource = db.Coaches.ToList(),
                    //    ValueMember = "Id",
                    //    DisplayMember = "FullName",
                    //    DropDownStyle = ComboBoxStyle.DropDownList,
                    //    Dock = DockStyle.Fill
                    //};

                    dataGridView1.DataSource = db.Attendances
                        .GroupBy(g => g.CoachId)
                        .Select(c => new
                        {
                            c.First().Coach.FullName,
                            c.First().Coach.SportType,
                            Lessons = c.Count(),
                            Percentile = c.Count(f=>f.isAttended==true) / c.Count() * 100
                        })
                        .ToList();
                    break;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    spawnAttendances(uiMode.Create);
                    break;
                case 1:
                    spawnAttendances(uiMode.Edit);
                    break;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            varId = (int)dataGridView1[0, e.RowIndex].Value;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            varId = null;
            switch (tabControl1.SelectedIndex)
            {
                case 0:
                    loadData(tables.Attendances);
                    break;
                case 1:
                    loadData(tables.Sportsmen);
                    break;
                case 2:
                    loadData(tables.Coaches);
                    break;
                case 3:
                    loadData(tables.Reports);
                    break;
            }
        }

        private void cmbFuncsSport_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbFuncsSport.SelectedIndex)
            {
                case 0:
                    spawnSportsmen(uiMode.Create);
                    break;
                case 1:
                    spawnSportsmen(uiMode.Edit);
                    break;
            }
        }

        private void cmbFuncsCoach_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbFuncsCoach.SelectedIndex)
            {
                case 0:
                    spawnCoaches(uiMode.Create);
                    break;
                case 1:
                    spawnCoaches(uiMode.Edit);
                    break;
            }
        }

        private void cmbReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(cmbReports.SelectedIndex)
            {
                case 0:
                    spawnReports(reportMode.Truants);
                    break;
                case 1:
                    spawnReports(reportMode.Coaches);
                    break;
                case 2:
                    spawnReports(reportMode.Activity);
                    break;
            }
        }
    }
}
