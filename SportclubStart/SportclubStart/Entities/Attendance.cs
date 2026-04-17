using System;
using System.Collections.Generic;
using System.Text;

namespace SportclubStart.Entities
{
    public class Attendance
    {
        public int Id { get; set; }

        public int? SportsmanId { get; set; }
        public Sportsman? Sportsman { get; set; }

        public int? CoachId { get; set; }
        public Coach? Coach { get; set; }

        public DateTime? TrainingDate { get; set; }

        public bool? isAttended { get; set; }
    }
}
