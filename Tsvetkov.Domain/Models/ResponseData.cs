using System;
using System.Collections.Generic;
using System.Text;
namespace Tsvetkov.Domain.Models
{
    //ResponseData – класс, описывающий формат данных, получаемых от сервисов
    public class ResponseData<T>
    {
        // запрашиваемые данные 
        public T Data { get; set; }
        // признак успешного завершения запроса 
        public bool Success { get; set; } = true;
        // сообщение в случае неуспешного завершения 
        public string? ErrorMessage { get; set; }
    }
}
