using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetClub.Core.Dtos
{
    public class ServiceDto
    {
        public int Id { get; set; }//Уникальный ID услуги

        public string Title { get; set; } = string.Empty;//Название тарифа

        public decimal PriceMinutes { get; set; }//Стоимость за минуту

        public List<VisitDto> Visits { get; set; } = new();
    }
}
