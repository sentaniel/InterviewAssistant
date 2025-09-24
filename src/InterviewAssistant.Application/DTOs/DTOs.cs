using InterviewAssistant.Domain.Enums;

namespace InterviewAssistant.Application.DTOs;

/// <summary>
/// DTO для создания новой сессии собеседования
/// </summary>
public record CreateInterviewSessionDto
{
    public string Title { get; init; } = string.Empty;
    public InterviewType Type { get; init; }
    public string Company { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public List<string> Technologies { get; init; } = new();
    public string Notes { get; init; } = string.Empty;
}

/// <summary>
/// DTO для отображения сессии собеседования
/// </summary>
public record InterviewSessionDto
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public InterviewType Type { get; init; }
    public string Company { get; init; } = string.Empty;
    public string Position { get; init; } = string.Empty;
    public DateTime StartTime { get; init; }
    public DateTime? EndTime { get; init; }
    public SessionStatus Status { get; init; }
    public TimeSpan Duration { get; init; }
    public List<string> Technologies { get; init; } = new();
    public int QuestionCount { get; init; }
    public string Notes { get; init; } = string.Empty;
}

/// <summary>
/// DTO для вопроса собеседования
/// </summary>
public record InterviewQuestionDto
{
    public Guid Id { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public QuestionDifficulty Difficulty { get; init; }
    public string Category { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public List<AIResponseDto> AIResponses { get; init; } = new();
    public string UserNotes { get; init; } = string.Empty;
}

/// <summary>
/// DTO для ответа ИИ
/// </summary>
public record AIResponseDto
{
    public string Text { get; init; } = string.Empty;
    public double Confidence { get; init; }
    public string[] Keywords { get; init; } = Array.Empty<string>();
    public string Category { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
}

/// <summary>
/// DTO для предложения кода
/// </summary>
public record CodeSuggestionDto
{
    public string Code { get; init; } = string.Empty;
    public string Explanation { get; init; } = string.Empty;
    public string Language { get; init; } = string.Empty;
    public double Confidence { get; init; }
    public string[] Tags { get; init; } = Array.Empty<string>();
}

/// <summary>
/// DTO для настроек захвата аудио
/// </summary>
public record AudioCaptureSettingsDto
{
    public AudioCaptureMode Mode { get; init; }
    public int SampleRate { get; init; } = 44100;
    public int Channels { get; init; } = 2;
    public string DeviceName { get; init; } = string.Empty;
    public bool NoiseReduction { get; init; } = true;
}

/// <summary>
/// DTO для настроек ИИ
/// </summary>
public record AISettingsDto
{
    public string Provider { get; init; } = "OpenAI";
    public string Model { get; init; } = "gpt-4";
    public double Temperature { get; init; } = 0.7;
    public int MaxTokens { get; init; } = 1000;
    public string Language { get; init; } = "ru";
    public bool IncludeContext { get; init; } = true;
}
