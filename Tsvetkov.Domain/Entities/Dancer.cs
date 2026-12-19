using System;
using System.Collections.Generic;
using System.Text;

namespace Tsvetkov.Domain.Entities
{
    public class Dancer
    {
        public int Id { get; set; } // id танцорв 
        public string Name { get; set; } = string.Empty; // имя танцора
        public string Surname { get; set; } = string.Empty; // фамилия
        public int Height { get; set; } // рост
        public int Age { get; set; } // возраст   

        // Навигационные свойства 
        /// <summary> 
        /// группа танцоры 
        /// </summary> 
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Image { get; set; }
    }
}
