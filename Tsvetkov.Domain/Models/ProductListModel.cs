using System;
using System.Collections.Generic;
using System.Text;

namespace Tsvetkov.Domain.Models
{
    //ProductListModel – класс, описывающий данные, используемые при получении и выводе на страницу списка объектов
    public class ListModel<T>
    {
        // запрошенный список объектов 
        public List<T> Items { get; set; } = new();
        // номер текущей страницы 
        public int CurrentPage { get; set; } = 1;
        // общее количество страниц 
        public int TotalPages { get; set; } = 1;
    }
}
