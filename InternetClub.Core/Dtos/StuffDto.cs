namespace InternetClub.Core.Dtos;

public class StuffDto
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public int Enum { get; set; }

    public List<VisitDto> Visits { get; set; } = new();
}