namespace FlowerShop.Api.Contracts.Auth;

public record LoginRequest(string Login, string Password);
public record LoginResponse(string AccessToken, string Role, string FullName);
public record MeResponse(int Id, string Login, string Role, string FullName);