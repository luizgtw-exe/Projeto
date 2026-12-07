using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using EstoquePedidos.Application.Contracts;
using Xunit;

namespace EstoquePedidos.Api.Tests;

public sealed class ProductApiTests
{
    private static readonly JsonSerializerOptions ApiJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task CreateProduct_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/products", ValidProduct("SKU-UNAUTH"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedUser_CanCreateAndReadProduct()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        await AuthenticateAsync(client);

        using var createResponse = await client.PostAsJsonAsync("/api/products", ValidProduct("SKU-001"));
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);
        Assert.Equal(12, created.Stock);

        using var readResponse = await client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
        var read = await readResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal("Caderno", read?.Name);
    }

    [Fact]
    public async Task DuplicateSku_ReturnsConflict()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        await AuthenticateAsync(client);

        using var first = await client.PostAsJsonAsync("/api/products", ValidProduct("SKU-DUP"));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        using var duplicate = await client.PostAsJsonAsync("/api/products", ValidProduct("SKU-DUP"));

        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task UserCannotReadAnotherUsersOrder_ReturnsForbidden()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        await AuthenticateAsync(client);
        using var productResponse = await client.PostAsJsonAsync("/api/products", ValidProduct("SKU-OWNER"));
        var product = await productResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(product);
        using var orderResponse = await client.PostAsJsonAsync("/api/orders", new
        {
            items = new[] { new { productId = product.Id, quantity = 1 } }
        });
        Assert.Equal(HttpStatusCode.Created, orderResponse.StatusCode);
        var order = await orderResponse.Content.ReadFromJsonAsync<OrderResponse>(ApiJsonOptions);
        Assert.NotNull(order);

        await AuthenticateAsync(client);
        using var otherUserResponse = await client.GetAsync($"/api/orders/{order.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, otherUserResponse.StatusCode);
    }

    private static object ValidProduct(string sku) => new
    {
        name = "Caderno",
        sku,
        description = "Caderno universitário",
        price = 19.90m,
        stock = 12
    };

    private static async Task AuthenticateAsync(HttpClient client)
    {
        using var register = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Equipe Teste",
            email = $"{Guid.NewGuid():N}@example.test",
            password = "Senha-forte-123"
        });
        register.EnsureSuccessStatusCode();
        var auth = await register.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(auth);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
    }
}
