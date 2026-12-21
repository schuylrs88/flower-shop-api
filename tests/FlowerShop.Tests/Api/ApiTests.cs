using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FlowerShop.Api.Contracts.Auth;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace FlowerShop.Tests.Api;

public class ApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> LoginAsync(string login, string password)
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(login, password));
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("accessToken").GetString()!;
    }

    [Fact]
    public async Task GetOrders_WithoutToken_Returns401() // T-11
    {
        var resp = await _client.GetAsync("/api/orders");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithAdmin_Returns201() // T-08
    {
        var token = await LoginAsync("ig_alex", "12345678");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.PostAsJsonAsync("/api/products", new
        {
            name = "Тестовый товар",
            category = "flower",
            price = 100.00m,
            stockQty = 5,
            minStock = 1
        });

        Assert.Equal(HttpStatusCode.Created, resp.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_InvalidPrice_Returns400() // T-09
    {
        var token = await LoginAsync("ig_alex", "12345678");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.PostAsJsonAsync("/api/products", new
        {
            name = "X",
            category = "flower",
            price = -1m,
            stockQty = 5
        });

        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact]
    public async Task GetProduct_NotFound_Returns404() // T-10
    {
        var token = await LoginAsync("ig_alex", "12345678");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.GetAsync("/api/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_WithManager_Returns403() // T-12
    {
        var token = await LoginAsync("evgenia", "87654321");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.DeleteAsync("/api/products/1");
        Assert.Equal(HttpStatusCode.Forbidden, resp.StatusCode);
    }

    [Fact]
    public async Task GetStockReport_WithAdmin_Returns200() // T-13
    {
        var token = await LoginAsync("ig_alex", "12345678");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.GetAsync("/api/reports/stock");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }
}