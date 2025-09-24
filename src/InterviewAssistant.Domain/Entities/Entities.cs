using InterviewAssistant.Domain.Enums;
using InterviewAssistant.Domain.ValueObjects;

namespace InterviewAssistant.Domain.Entities;

/// <summary>
/// Сессия собеседования
/// </summary>
public class InterviewSession
{
    public Guid Id { get; init; }
    public string Title { get; set; }
    public InterviewType Type { get; set; }
    public string Company { get; set; }
    public string Position { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public SessionStatus Status { get; set; }
    public List<string> Technologies { get; set; } = new();
    public List<InterviewQuestion> Questions { get; set; } = new();
    public List<Screenshot> Screenshots { get; set; } = new();
    public string Notes { get; set; } = string.Empty;
    
    public InterviewSession()
    {
        Id = Guid.NewGuid();
        StartTime = DateTime.UtcNow;
        Status = SessionStatus.NotStarted;
    }

    public TimeSpan Duration => (EndTime ?? DateTime.UtcNow) - StartTime;
    
    public void Start()
    {
        if (Status == SessionStatus.NotStarted || Status == SessionStatus.Paused)
        {
            Status = SessionStatus.Recording;
            if (StartTime == default)
                StartTime = DateTime.UtcNow;
        }
    }

    public void Pause()
    {
        if (Status == SessionStatus.Recording)
        {
            Status = SessionStatus.Paused;
        }
    }

    public void Complete()
    {
        Status = SessionStatus.Completed;
        EndTime = DateTime.UtcNow;
    }
}

/// <summary>
/// Вопрос собеседования
/// </summary>
public class InterviewQuestion
{
    public Guid Id { get; init; }
    public Guid SessionId { get; set; }
    public string QuestionText { get; set; }
    public QuestionDifficulty Difficulty { get; set; }
    public string Category { get; set; }
    public DateTime Timestamp { get; set; }
    public List<AIResponse> AIResponses { get; set; } = new();
    public List<AudioFrame> AudioData { get; set; } = new();
    public string UserNotes { get; set; } = string.Empty;

    public InterviewQuestion()
    {
        Id = Guid.NewGuid();
        Timestamp = DateTime.UtcNow;
    }

    public void AddAIResponse(AIResponse response)
    {
        AIResponses.Add(response);
    }
}

/// <summary>
/// Профиль пользователя
/// </summary>
public class UserProfile
{
    public Guid Id { get; init; }
    public string Name { get; set; }
    public string Email { get; set; }
    public List<string> TechnicalSkills { get; set; } = new();
    public List<string> PreferredLanguages { get; set; } = new();
    public QuestionDifficulty ExperienceLevel { get; set; }
    public Dictionary<string, object> Settings { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public UserProfile()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSettings(string key, object value)
    {
        Settings[key] = value;
        UpdatedAt = DateTime.UtcNow;
    }
}
