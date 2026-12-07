using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using завдання2.Dtos;
using завдання2.Models;

namespace LW4.IntegrationTests;

public class EventsControllerTests : IClassFixture<CustomWebApplicationFactory>, IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public EventsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public async Task InitializeAsync()
    {
        await _factory.ResetDatabaseAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task GetAll_ReturnsOkAndSeededEvents()
    {
        // Arrange (database seeded in InitializeAsync)

        // Act
        var response = await _client.GetAsync("/api/events");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var events = await response.Content.ReadFromJsonAsync<List<EventResponseDto>>(_jsonOptions);
        Assert.NotNull(events);
        Assert.Equal(4, events.Count);
    }

    [Fact]
    public async Task GetById_WithExistingId_ReturnsOkAndEvent()
    {
        // Arrange
        var allEvents = await _client.GetFromJsonAsync<List<EventResponseDto>>("/api/events", _jsonOptions);
        var target = allEvents!.First();

        // Act
        var response = await _client.GetAsync($"/api/events/{target.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fetched = await response.Content.ReadFromJsonAsync<EventResponseDto>(_jsonOptions);
        Assert.NotNull(fetched);
        Assert.Equal(target.Id, fetched.Id);
        Assert.Equal(target.Name, fetched.Name);
    }

    [Fact]
    public async Task GetById_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        var missingId = ObjectId.GenerateNewId().ToString();

        // Act
        var response = await _client.GetAsync($"/api/events/{missingId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_WithInvalidObjectId_ReturnsBadRequest()
    {
        // Arrange
        const string invalidId = "invalid-id-123";

        // Act
        var response = await _client.GetAsync($"/api/events/{invalidId}");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithValidRequestAndAdminToken_ReturnsCreatedAndPersistsInDatabase()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var request = new CreateEventDto
        {
            Name = "Integration Test Concert",
            Description = "Live performance created during integration test",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(25),
            Venue = "Stereo Plaza, Kyiv"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/events", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<EventResponseDto>(_jsonOptions);
        Assert.NotNull(created);
        Assert.Equal(request.Name, created.Name);
        Assert.False(string.IsNullOrWhiteSpace(created.Id));

        // Verify persistence in Mongo2Go
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var collection = db.GetCollection<EventsDocument>("events");
        var stored = await collection.Find(e => e.Id == created.Id).FirstOrDefaultAsync();
        Assert.NotNull(stored);
        Assert.Equal("Integration Test Concert", stored.Name);
    }

    [Fact]
    public async Task Create_WithInvalidDto_ReturnsBadRequestAndDoesNotPersist()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var invalidRequest = new CreateEventDto
        {
            Name = "",
            Description = "",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(-5),
            Venue = "AB"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/events", invalidRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var count = await db.GetCollection<EventsDocument>("events")
            .CountDocumentsAsync(Builders<EventsDocument>.Filter.Empty);
        Assert.Equal(4, count);
    }

    [Fact]
    public async Task Create_WithoutAuthToken_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = null;
        var request = new CreateEventDto
        {
            Name = "Unauthorized Event",
            Description = "Should be rejected",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(10),
            Venue = "Main Hall, Kyiv"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/events", request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithValidRequestAndAdminToken_ReturnsOkAndUpdatesDatabase()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var allEvents = await _client.GetFromJsonAsync<List<EventResponseDto>>("/api/events", _jsonOptions);
        var target = allEvents!.First();

        var updateDto = new UpdateEventDto
        {
            Name = "Updated Event Title",
            Description = "Updated event description",
            EventStatus = EventStatus.Postponed,
            EventDate = DateTime.UtcNow.AddDays(40),
            Venue = "Updated Arena, Lviv"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/events/{target.Id}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<EventResponseDto>(_jsonOptions);
        Assert.NotNull(updated);
        Assert.Equal("Updated Event Title", updated.Name);
        Assert.Equal(EventStatus.Postponed, updated.EventStatus);

        // Verify update in Mongo2Go
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var stored = await db.GetCollection<EventsDocument>("events")
            .Find(e => e.Id == target.Id)
            .FirstOrDefaultAsync();
        Assert.NotNull(stored);
        Assert.Equal("Updated Event Title", stored.Name);
        Assert.Equal(EventStatus.Postponed, stored.EventStatus);
    }

    [Fact]
    public async Task Update_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var missingId = ObjectId.GenerateNewId().ToString();
        var updateDto = new UpdateEventDto
        {
            Name = "Non-existing Event",
            Description = "Should return 404",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(15),
            Venue = "Main Stage, Kyiv"
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/events/{missingId}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_WithExistingIdAndAdminToken_ReturnsNoContentAndRemovesFromDatabase()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var allEvents = await _client.GetFromJsonAsync<List<EventResponseDto>>("/api/events", _jsonOptions);
        var target = allEvents!.First();

        // Act
        var response = await _client.DeleteAsync($"/api/events/{target.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify deletion in Mongo2Go
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
        var stored = await db.GetCollection<EventsDocument>("events")
            .Find(e => e.Id == target.Id)
            .FirstOrDefaultAsync();
        Assert.Null(stored);

        var getResponse = await _client.GetAsync($"/api/events/{target.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        await AuthorizeAsAdminAsync();
        var missingId = ObjectId.GenerateNewId().ToString();

        // Act
        var response = await _client.DeleteAsync($"/api/events/{missingId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task AuthorizeAsAdminAsync()
    {
        var token = await _factory.GetAdminAccessTokenAsync(_client);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }
}
