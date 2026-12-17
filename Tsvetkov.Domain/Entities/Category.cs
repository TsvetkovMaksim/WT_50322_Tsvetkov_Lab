using System;
using System.Collections.Generic;
using System.Text;

namespace Tsvetkov.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NormalizedName { get; set; }
    }
}
