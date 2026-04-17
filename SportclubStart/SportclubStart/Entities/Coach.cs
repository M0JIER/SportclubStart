using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SportclubStart.Entities
{
    public class Coach
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Имя не заполнено")]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "Дисциплина не заполнена")]
        public string? SportType { get; set; }
    }
}
