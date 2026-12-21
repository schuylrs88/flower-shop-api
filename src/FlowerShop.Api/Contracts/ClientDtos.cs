namespace FlowerShop.Api.Contracts;

public record ClientResponse(int Id, string LastName, string FirstName, string? MiddleName,
    string Phone, string City, string Street, string House, string? Apartment,
    decimal BonusBalance, int EmployeeId);

public class CreateClientRequest
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string House { get; set; } = string.Empty;
    public string? Apartment { get; set; }
    public decimal BonusBalance { get; set; }
    public int? EmployeeId { get; set; }
}

public class UpdateClientRequest
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string House { get; set; } = string.Empty;
    public string? Apartment { get; set; }
    public decimal BonusBalance { get; set; }
}