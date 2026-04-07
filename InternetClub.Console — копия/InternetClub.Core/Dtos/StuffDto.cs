using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetClub.Core.Dtos
{
    public class StuffDto
    {
        public int Id { get; set; }//Уникальный ID сотрудника

        public string FullName { get; set; } = string.Empty;//ФИО сотрудника

        public int Enum { get; set; }//Должность (код)

        public List<VisitDto> Visits { get; set; } = new();
    }
}
