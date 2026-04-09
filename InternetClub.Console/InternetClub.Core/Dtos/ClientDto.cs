namespace InternetClub.Core.Dtos;

public class ClientDto
{
    public int Id { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public int RegistrationDate { get; set; }

    public decimal Balance { get; set; }

    public List<VisitDto> Visits { get; set; } = new();
}