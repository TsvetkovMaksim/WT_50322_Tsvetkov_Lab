using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Tsvetkov.Domain.Entities
{
    public class Dancer
    {
        public int Id { get; set; } // id танцорв 
        public string Name { get; set; } // имя танцора
        public string Surname { get; set; } // фамилия 
        public int Height { get; set; } // рост
        public int Age { get; set; } // возраст   

        // Навигационные свойства 
        /// <summary> 
        /// группа танцоры 
        /// </summary> 
        public int CategoryId { get; set; }
        [JsonIgnore]
        public Category? Category { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
    }
}
