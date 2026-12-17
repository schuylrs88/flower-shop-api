namespace FlowerShop.Api.Contracts;

public record EmployeeResponse(int Id, string LastName, string FirstName, string? MiddleName,
    string Phone, string Role, string Login, bool IsBlocked);

public class CreateEmployeeRequest
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "florist";
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UpdateEmployeeRequest
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Role { get; set; } = "florist";
    public bool IsBlocked { get; set; }
}