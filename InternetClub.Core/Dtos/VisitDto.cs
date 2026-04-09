namespace InternetClub.Core.Dtos;

public class VisitDto
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int ServiceId { get; set; }

    public int StuffId { get; set; }

    public TimeOnly StartDateTime { get; set; }

    public int Duration { get; set; }

    public decimal TotalPrice { get; set; }

    public ClientDto? Client { get; set; }
    public ServiceDto? Service { get; set; }
    public StuffDto? Stuff { get; set; }
}