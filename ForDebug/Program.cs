using IntrnetClub.Core;
using Npgsql.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ForDebug
{
    public class Program
    {
        static void Main(string[] args)
        {
            DataContext dataContext = new DataContext();

            // Для отладки: пересоздаём схему из модели, чтобы применились FK.
            // EnsureCreated() не обновляет уже существующую БД.
            dataContext.Database.EnsureDeleted();
            dataContext.Database.EnsureCreated();
        }
    }
}
