using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using MongoDB.Bson;
using Moq;
using завдання2.Dtos;
using завдання2.Exceptions;
using завдання2.Mapping;
using завдання2.Models;
using завдання2.Repositories;
using завдання2.Services;

namespace LW4.UnitTests;

public class EventServiceTests
{
    private readonly Mock<IEventRepository> _mockRepo;
    private readonly IMapper _mapper;
    private readonly EventService _service;

    public EventServiceTests()
    {
        _mockRepo = new Mock<IEventRepository>();

        var config = new MapperConfiguration(
            cfg => cfg.AddProfile<MappingProfile>(),
            NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();

        _service = new EventService(_mockRepo.Object, _mapper);
    }

    [Fact]
    public async Task GetAllAsync_WhenEventsExist_ReturnsMappedDtosAndCallsRepositoryOnce()
    {
        // Arrange
        var events = new List<Event>
        {
            CreateSampleEvent(ObjectId.GenerateNewId().ToString(), "Rock Fest", EventStatus.Published, DateTime.UtcNow.AddDays(10)),
            CreateSampleEvent(ObjectId.GenerateNewId().ToString(), "Jazz Night", EventStatus.Postponed, DateTime.UtcNow.AddDays(20))
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(events);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Rock Fest", result[0].Name);
        Assert.Equal("Jazz Night", result[1].Name);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WhenRepositoryReturnsEmpty_ReturnsEmptyCollection()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Event>());

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Empty(result);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidExistingId_ReturnsMappedEvent()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var ev = CreateSampleEvent(id, "Tech Conf", EventStatus.Published, DateTime.UtcNow.AddDays(15));
        _mockRepo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(ev);

        // Act
        var result = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Tech Conf", result.Name);
        _mockRepo.Verify(r => r.GetByIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidObjectId_ThrowsBadRequestExceptionAndNeverCallsRepo()
    {
        // Arrange
        const string invalidId = "not-a-valid-object-id";

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _service.GetByIdAsync(invalidId));
        _mockRepo.Verify(r => r.GetByIdAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenEventDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        _mockRepo.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Event?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(id));
        _mockRepo.Verify(r => r.GetByIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithValidFutureEvent_CreatesAndReturnsEvent()
    {
        // Arrange
        var futureDate = DateTime.UtcNow.AddDays(30);
        var dto = new CreateEventDto
        {
            Name = "Symphony Gala",
            Description = "Classical music evening",
            EventStatus = EventStatus.Published,
            EventDate = futureDate,
            Venue = "National Opera, Kyiv"
        };

        var generatedId = ObjectId.GenerateNewId().ToString();
        _mockRepo
            .Setup(r => r.CreateAsync(It.IsAny<Event>()))
            .ReturnsAsync((Event e) =>
            {
                e.ID = generatedId;
                return e;
            });

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.Equal(generatedId, result.Id);
        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.Venue, result.Venue);
        _mockRepo.Verify(r => r.CreateAsync(It.Is<Event>(e => e.Name == dto.Name)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WithPastDate_ThrowsBadRequestExceptionAndNeverCallsRepo()
    {
        // Arrange
        var dto = new CreateEventDto
        {
            Name = "Past Concert",
            Description = "Already happened",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(-1),
            Venue = "Main Hall, Lviv"
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _service.CreateAsync(dto));
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Event>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WithValidDataAndExistingId_ReturnsUpdatedEvent()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var dto = new UpdateEventDto
        {
            Name = "Updated Concert",
            Description = "Updated description",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(45),
            Venue = "Palace of Sports, Kyiv"
        };

        _mockRepo
            .Setup(r => r.UpdateAsync(id, It.IsAny<Event>()))
            .ReturnsAsync((string eventId, Event e) =>
            {
                e.ID = eventId;
                return e;
            });

        // Act
        var result = await _service.UpdateAsync(id, dto);

        // Assert
        Assert.Equal(id, result.Id);
        Assert.Equal("Updated Concert", result.Name);
        _mockRepo.Verify(r => r.UpdateAsync(id, It.IsAny<Event>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithPastDate_ThrowsBadRequestExceptionAndNeverCallsRepo()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var dto = new UpdateEventDto
        {
            Name = "Invalid Update",
            Description = "Past date",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddHours(-2),
            Venue = "Venue Name"
        };

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _service.UpdateAsync(id, dto));
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<string>(), It.IsAny<Event>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenEventNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var dto = new UpdateEventDto
        {
            Name = "Missing Event",
            Description = "Does not exist",
            EventStatus = EventStatus.Published,
            EventDate = DateTime.UtcNow.AddDays(10),
            Venue = "Main Arena"
        };
        _mockRepo.Setup(r => r.UpdateAsync(id, It.IsAny<Event>())).ReturnsAsync((Event?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.UpdateAsync(id, dto));
        _mockRepo.Verify(r => r.UpdateAsync(id, It.IsAny<Event>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WithValidStatus_UpdatesAndReturnsEvent()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var updated = CreateSampleEvent(id, "Jazz Night", EventStatus.Cancelled, DateTime.UtcNow.AddDays(5));
        _mockRepo.Setup(r => r.UpdateStatusAsync(id, EventStatus.Cancelled)).ReturnsAsync(updated);

        // Act
        var result = await _service.UpdateStatusAsync(id, EventStatus.Cancelled);

        // Assert
        Assert.Equal(EventStatus.Cancelled, result.EventStatus);
        _mockRepo.Verify(r => r.UpdateStatusAsync(id, EventStatus.Cancelled), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_WithInvalidEnumValue_ThrowsBadRequestException()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        var invalidStatus = (EventStatus)999;

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _service.UpdateStatusAsync(id, invalidStatus));
        _mockRepo.Verify(r => r.UpdateStatusAsync(It.IsAny<string>(), It.IsAny<EventStatus>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithExistingId_CallsRepositoryDeleteOnce()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        _mockRepo.Setup(r => r.DeleteAsync(id)).ReturnsAsync(true);

        // Act
        await _service.DeleteAsync(id);

        // Assert
        _mockRepo.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenEventNotFound_ThrowsNotFoundException()
    {
        // Arrange
        var id = ObjectId.GenerateNewId().ToString();
        _mockRepo.Setup(r => r.DeleteAsync(id)).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.DeleteAsync(id));
        _mockRepo.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task GetStatisticsAsync_WithMixedEvents_CalculatesCorrectCountsAndNextDate()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var nextDate = now.AddDays(5);
        var events = new List<Event>
        {
            CreateSampleEvent("1", "Upcoming 2", EventStatus.Published, now.AddDays(12)),
            CreateSampleEvent("2", "Upcoming 1", EventStatus.Published, nextDate),
            CreateSampleEvent("3", "Past Published", EventStatus.Published, now.AddDays(-3)),
            CreateSampleEvent("4", "Cancelled", EventStatus.Cancelled, now.AddDays(7)),
            CreateSampleEvent("5", "Postponed", EventStatus.Postponed, now.AddDays(15)),
            CreateSampleEvent("6", "Completed", EventStatus.Completed, now.AddDays(-10))
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(events);

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert
        Assert.Equal(6, stats.TotalEvents);
        Assert.Equal(3, stats.PublishedCount);
        Assert.Equal(1, stats.CancelledCount);
        Assert.Equal(1, stats.PostponedCount);
        Assert.Equal(1, stats.CompletedCount);
        Assert.Equal(2, stats.UpcomingPublishedCount);
        Assert.Equal(nextDate, stats.NextUpcomingEventDate);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetStatisticsAsync_WhenNoEventsExist_ReturnsZeroCountsAndNullNextDate()
    {
        // Arrange
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<Event>());

        // Act
        var stats = await _service.GetStatisticsAsync();

        // Assert
        Assert.Equal(0, stats.TotalEvents);
        Assert.Equal(0, stats.PublishedCount);
        Assert.Equal(0, stats.UpcomingPublishedCount);
        Assert.Null(stats.NextUpcomingEventDate);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetUpcomingEventsAsync_WithValidDays_ReturnsOnlyPublishedInWindowOrderedByDate()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var events = new List<Event>
        {
            CreateSampleEvent("1", "Far Future", EventStatus.Published, now.AddDays(40)),
            CreateSampleEvent("2", "Soon Second", EventStatus.Published, now.AddDays(10)),
            CreateSampleEvent("3", "Cancelled Soon", EventStatus.Cancelled, now.AddDays(3)),
            CreateSampleEvent("4", "Past Event", EventStatus.Published, now.AddDays(-2)),
            CreateSampleEvent("5", "Soon First", EventStatus.Published, now.AddDays(2))
        };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(events);

        // Act
        var result = await _service.GetUpcomingEventsAsync(14);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Soon First", result[0].Name);
        Assert.Equal("Soon Second", result[1].Name);
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-30)]
    public async Task GetUpcomingEventsAsync_WithNonPositiveDays_ThrowsBadRequestException(int withinDays)
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _service.GetUpcomingEventsAsync(withinDays));
        _mockRepo.Verify(r => r.GetAllAsync(), Times.Never);
    }

    private static Event CreateSampleEvent(string id, string name, EventStatus status, DateTime date) => new()
    {
        ID = id,
        Name = name,
        Description = $"Description for {name}",
        EventStatus = status,
        EventDate = date,
        Venue = "Test Venue, Kyiv"
    };
}
