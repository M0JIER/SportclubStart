using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SportclubStart.Entities
{
    public class Sportsman
    {
        public int Id { get; set;  }

        [Required(ErrorMessage = "Имя не заполнено")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Дата рождения не заполнена")]
        public DateTime? Birthday { get; set; }

        [Required(ErrorMessage = "Телефон не заполнен")]
        public string? ParentPhone { get; set; }
    }
}
