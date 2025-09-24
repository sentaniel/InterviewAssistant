using InterviewAssistant.Domain.Entities;
using InterviewAssistant.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace InterviewAssistant.Domain.Tests.Entities;

/// <summary>
/// Тесты для сущности InterviewSession
/// </summary>
public class InterviewSessionTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithCorrectDefaults()
    {
        // Act
        var session = new InterviewSession();

        // Assert
        session.Id.Should().NotBeEmpty();
        session.Status.Should().Be(SessionStatus.NotStarted);
        session.Questions.Should().NotBeNull().And.BeEmpty();
        session.Screenshots.Should().NotBeNull().And.BeEmpty();
        session.Technologies.Should().NotBeNull().And.BeEmpty();
        session.Notes.Should().BeEmpty();
        session.StartTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        session.EndTime.Should().BeNull();
    }

    [Fact]
    public void Start_WhenNotStarted_ShouldChangeStatusToRecording()
    {
        // Arrange
        var session = new InterviewSession();

        // Act
        session.Start();

        // Assert
        session.Status.Should().Be(SessionStatus.Recording);
    }

    [Fact]
    public void Start_WhenPaused_ShouldChangeStatusToRecording()
    {
        // Arrange
        var session = new InterviewSession();
        session.Start();
        session.Pause();

        // Act
        session.Start();

        // Assert
        session.Status.Should().Be(SessionStatus.Recording);
    }

    [Fact]
    public void Pause_WhenRecording_ShouldChangeStatusToPaused()
    {
        // Arrange
        var session = new InterviewSession();
        session.Start();

        // Act
        session.Pause();

        // Assert
        session.Status.Should().Be(SessionStatus.Paused);
    }

    [Fact]
    public void Pause_WhenNotRecording_ShouldNotChangeStatus()
    {
        // Arrange
        var session = new InterviewSession();

        // Act
        session.Pause();

        // Assert
        session.Status.Should().Be(SessionStatus.NotStarted);
    }

    [Fact]
    public void Complete_ShouldChangeStatusToCompletedAndSetEndTime()
    {
        // Arrange
        var session = new InterviewSession();
        var beforeComplete = DateTime.UtcNow;

        // Act
        session.Complete();

        // Assert
        session.Status.Should().Be(SessionStatus.Completed);
        session.EndTime.Should().NotBeNull();
        session.EndTime.Value.Should().BeOnOrAfter(beforeComplete);
    }

    [Fact]
    public void Duration_WhenSessionNotCompleted_ShouldReturnTimeSinceStart()
    {
        // Arrange
        var session = new InterviewSession();
        var startTime = DateTime.UtcNow.AddMinutes(-30);
        session.StartTime = startTime;

        // Act
        var duration = session.Duration;

        // Assert
        duration.Should().BeCloseTo(TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Duration_WhenSessionCompleted_ShouldReturnActualDuration()
    {
        // Arrange
        var session = new InterviewSession();
        var startTime = DateTime.UtcNow.AddHours(-1);
        var endTime = DateTime.UtcNow.AddMinutes(-30);
        session.StartTime = startTime;
        session.EndTime = endTime;

        // Act
        var duration = session.Duration;

        // Assert
        duration.Should().Be(TimeSpan.FromMinutes(30));
    }
}
