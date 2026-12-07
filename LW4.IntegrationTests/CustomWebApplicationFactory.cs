using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;
using завдання2.Data;
using завдання2.Dtos;

namespace LW4.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private MongoDbRunner? _runner;
    public const string TestDatabaseName = "tickets_integration_tests";

    public Task InitializeAsync()
    {
        _runner = MongoDbRunner.Start(singleNodeReplSet: false);
        return Task.CompletedTask;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        if (_runner is null)
            throw new InvalidOperationException("MongoDbRunner has not been initialized.");

        builder.UseSetting("MongoDb:ConnectionString", _runner.ConnectionString);
        builder.UseSetting("MongoDb:DatabaseName", TestDatabaseName);
    }

    public async Task ResetDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();

        await db.DropCollectionAsync("events");
        await db.DropCollectionAsync("ticket_tiers");
        await db.DropCollectionAsync("ticket_orders");
        await db.DropCollectionAsync("users");

        var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();
        await seeder.SeedAsync();
    }

    public async Task<string> GetAdminAccessTokenAsync(HttpClient client)
    {
        var login = new LoginRequestDto
        {
            Email = "admin@ticketing.local",
            Password = "Admin123!"
        };

        var response = await client.PostAsJsonAsync("/api/auth/login", login);
        response.EnsureSuccessStatusCode();

        var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>(jsonOptions);
        return auth?.AccessToken
            ?? throw new InvalidOperationException("Не вдалося отримати JWT-токен адміністратора.");
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        _runner?.Dispose();
    }
}
