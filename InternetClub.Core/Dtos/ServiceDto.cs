namespace InternetClub.Core.Dtos;

public class ServiceDto
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public decimal PriceMinutes { get; set; }

    public List<VisitDto> Visits { get; set; } = new();
}