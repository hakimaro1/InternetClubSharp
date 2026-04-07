using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetClub.Core.Dtos
{
    public class ClientDto
    {
        public int Id { get; set; }  //Уникальный ID клиента

        public string LastName { get; set; } = string.Empty;//Фамилия 

        public string FirstName { get; set; } = string.Empty;//Имя

        public string Phone { get; set; } = string.Empty;//Телефон

        public string Email { get; set; } = string.Empty;//Емайл

        public int RegistrationDate { get; set; }//Дата регистрации (например, UnixTimeSeconds)

        public decimal Balance { get; set; }//Балланс счета

        public List<VisitDto> Visits { get; set; } = new();



    }
}
