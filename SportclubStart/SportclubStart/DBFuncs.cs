using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Sqlite;
using Microsoft.EntityFrameworkCore;
using SportclubStart.Entities;


namespace SportclubStart
{
    public class DBFuncs: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = base.db");
        }

        public DbSet<Sportsman> Sportsmen { get; set; }

        public DbSet<Coach> Coaches {  get; set; }

        public DbSet<Attendance> Attendances { get; set; }

        public DBFuncs()
        {
            Database.EnsureCreated();
            baseCreatings();
        
        }

        private void baseCreatings()
        {
            if (!Sportsmen.Any())
            {
                Sportsmen.Add(new Sportsman() { FullName = "Ванечка Ерохин", Birthday = new DateTime(2003, 10, 15), ParentPhone = "+7 777 999 71 71" });
                Sportsmen.Add(new Sportsman() { FullName = "Вячеслав Сычёв", Birthday = new DateTime(2004, 2, 29), ParentPhone = "+7 777 999 71 71" });
            }
            if (!Coaches.Any())
            {
                Coaches.Add(new Coach() { FullName = "Басурманов Игорь Владимирович", SportType = "Самбо" });
                Coaches.Add(new Coach() { FullName = "Алексеев Николай Олегович", SportType = "Танцы" });
            }
            SaveChanges();
        }


        public void AddSportsman(Sportsman newbie)
        {
            Sportsmen.Add(newbie);
            SaveChanges();
        }

        public void EditSportsman(int? id, Sportsman sportsman)
        {
            var old = Sportsmen.Find(id);
            old.FullName = sportsman.FullName;
            old.Birthday = sportsman.Birthday;
            old.ParentPhone = sportsman.ParentPhone;
            SaveChanges();
        }

        public void DeleteSportsman(int? id)
        {
            var todel = Sportsmen.Find(id);
            Sportsmen.Remove(todel);
            SaveChanges();
        }

        public void AddCoach(Coach newbie)
        {
            Coaches.Add(newbie);
            SaveChanges();
        }

        public void EditCoach(int? id, Coach coach)
        {
            var old = Coaches.Find(id);
            old.FullName = coach.FullName;
            old.SportType = coach.SportType;
            SaveChanges();
        }

        public void DeleteCoach(int? id)
        {
            var todel = Coaches.Find(id);
            Coaches.Remove(todel);
            SaveChanges();
        }



        public void AddAttendance(Attendance newbie)
        {
            Attendances.Add(newbie);
            SaveChanges();
        }

        public void EditAttendance(int? id, Attendance newat)
        {
            var old = Attendances.Find(id);
            old.SportsmanId = newat.SportsmanId;
            old.CoachId = newat.CoachId;
            old.isAttended = newat.isAttended;
            old.TrainingDate = newat.TrainingDate;
            SaveChanges();
        }

        public void DeleteAttendance(int? id)
        {
            var todel = Attendances.Find(id);
            Attendances.Remove(todel);
            SaveChanges();
        }

    }
}
