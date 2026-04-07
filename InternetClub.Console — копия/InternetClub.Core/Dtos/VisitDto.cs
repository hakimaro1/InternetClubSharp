using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetClub.Core.Dtos
{
    public class VisitDto
    {
        public int Id { get; set; }//Уникальный ID посещения

        public int ClientId { get; set; }//Ссылка на клиента

        public int ServiceId { get; set; }//Ссылка на услугу/тариф

        public int StuffId { get; set; }//Сотрудник оформивший посещение

        public TimeOnly StartDateTime { get; set; }//Начало сеанса (time)

        public int Duration { get; set; }//Длительность (мин)

        public decimal TotalPrice { get; set; }//Итоговая сумма за посещение

        public ClientDto? Client { get; set; }
        public ServiceDto? Service { get; set; }
        public StuffDto? Stuff { get; set; }

        
    }
}