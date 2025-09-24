using InterviewAssistant.Application.DTOs;
using InterviewAssistant.Domain.Entities;
using InterviewAssistant.Domain.Enums;
using InterviewAssistant.Domain.ValueObjects;

namespace InterviewAssistant.Application.Interfaces;

/// <summary>
/// Сервис для управления сессиями собеседований
/// </summary>
public interface IInterviewSessionService
{
    Task<InterviewSessionDto> CreateSessionAsync(CreateInterviewSessionDto dto);
    Task<InterviewSessionDto?> GetSessionAsync(Guid id);
    Task<IEnumerable<InterviewSessionDto>> GetAllSessionsAsync();
    Task<IEnumerable<InterviewSessionDto>> GetRecentSessionsAsync(int count = 10);
    Task UpdateSessionAsync(Guid id, InterviewSessionDto dto);
    Task DeleteSessionAsync(Guid id);
    Task<bool> StartSessionAsync(Guid id);
    Task<bool> PauseSessionAsync(Guid id);
    Task<bool> CompleteSessionAsync(Guid id);
}

/// <summary>
/// Сервис для обработки аудио данных
/// </summary>
public interface IAudioProcessingService
{
    Task<bool> StartRecordingAsync(AudioCaptureSettingsDto settings);
    Task StopRecordingAsync();
    Task<string> ProcessAudioToTextAsync(AudioFrame audioFrame);
    IObservable<string> GetTranscriptionStream();
    bool IsRecording { get; }
}

/// <summary>
/// Сервис для работы с ИИ
/// </summary>
public interface IAIProcessingService
{
    Task<AIResponseDto> GetInterviewAssistanceAsync(string question, InterviewSessionDto session, AISettingsDto settings);
    Task<CodeSuggestionDto> GetCodeAssistanceAsync(string code, byte[]? screenshot = null, AISettingsDto settings = null);
    Task<AIResponseDto> AnalyzeQuestionAsync(string question, QuestionDifficulty targetLevel);
    Task<List<string>> ExtractKeywordsAsync(string text);
    Task<string> SummarizeSessionAsync(InterviewSessionDto session);
}

/// <summary>
/// Сервис для захвата и обработки скриншотов
/// </summary>
public interface IScreenProcessingService
{
    Task<Screenshot> CaptureCurrentScreenAsync();
    Task<Screenshot> CaptureActiveWindowAsync();
    Task<string> ExtractTextFromScreenshotAsync(Screenshot screenshot);
    Task<string> AnalyzeCodeFromScreenshotAsync(Screenshot screenshot);
    Task StartAutoCaptureAsync(TimeSpan interval);
    Task StopAutoCaptureAsync();
}

/// <summary>
/// Сервис уведомлений
/// </summary>
public interface INotificationService
{
    Task ShowNotificationAsync(string title, string message, NotificationType type = NotificationType.Info);
    Task ShowQuestionDetectedAsync(string question);
    Task ShowAIResponseReadyAsync();
    Task ShowErrorAsync(string error);
}

/// <summary>
/// Сервис настроек приложения
/// </summary>
public interface ISettingsService
{
    Task<T> GetSettingAsync<T>(string key, T defaultValue = default);
    Task SetSettingAsync<T>(string key, T value);
    Task<Dictionary<string, object>> GetAllSettingsAsync();
    Task ResetToDefaultsAsync();
    Task ExportSettingsAsync(string filePath);
    Task ImportSettingsAsync(string filePath);
}

/// <summary>
/// Сервис для экспорта данных
/// </summary>
public interface IExportService
{
    Task<string> ExportSessionToPdfAsync(InterviewSessionDto session, string outputPath);
    Task<string> ExportSessionToJsonAsync(InterviewSessionDto session, string outputPath);
    Task<string> ExportMultipleSessionsAsync(IEnumerable<InterviewSessionDto> sessions, string outputPath, ExportFormat format);
}

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error
}

public enum ExportFormat
{
    Pdf,
    Json,
    Csv,
    Html
}
