using InterviewAssistant.Domain.Entities;
using InterviewAssistant.Domain.Enums;
using InterviewAssistant.Domain.ValueObjects;
using System.Reactive;

namespace InterviewAssistant.Domain.Interfaces;

/// <summary>
/// Интерфейс для захвата аудио
/// </summary>
public interface IAudioCaptureService
{
    /// <summary>
    /// Начать захват аудио
    /// </summary>
    Task<bool> StartCaptureAsync(AudioCaptureMode mode);

    /// <summary>
    /// Остановить захват аудио
    /// </summary>
    Task StopCaptureAsync();

    /// <summary>
    /// Поток аудио данных
    /// </summary>
    IObservable<AudioFrame> AudioStream { get; }

    /// <summary>
    /// Статус захвата
    /// </summary>
    bool IsCapturing { get; }
}

/// <summary>
/// Интерфейс для преобразования речи в текст
/// </summary>
public interface ISpeechToTextService
{
    /// <summary>
    /// Конвертировать аудио в текст
    /// </summary>
    Task<string> ConvertSpeechToTextAsync(AudioFrame audio);

    /// <summary>
    /// Поток распознавания речи в реальном времени
    /// </summary>
    IObservable<string> RealTimeTranscription { get; }

    /// <summary>
    /// Начать непрерывное распознавание
    /// </summary>
    Task StartContinuousRecognitionAsync();

    /// <summary>
    /// Остановить распознавание
    /// </summary>
    Task StopRecognitionAsync();
}

/// <summary>
/// Интерфейс для работы с ИИ помощником
/// </summary>
public interface IAIAssistantService
{
    /// <summary>
    /// Получить помощь по вопросу собеседования
    /// </summary>
    Task<AIResponse> GetInterviewHelpAsync(string question, InterviewSession context);

    /// <summary>
    /// Проанализировать задачу по программированию
    /// </summary>
    Task<CodeSuggestion> AnalyzeCodeChallengeAsync(string code, Screenshot? screenshot = null);

    /// <summary>
    /// Получить подсказки по технологии
    /// </summary>
    Task<AIResponse> GetTechnologyTipsAsync(string technology, QuestionDifficulty level);
}

/// <summary>
/// Интерфейс для захвата экрана
/// </summary>
public interface IScreenCaptureService
{
    /// <summary>
    /// Сделать скриншот экрана
    /// </summary>
    Task<Screenshot> CaptureScreenAsync(System.Drawing.Rectangle? region = null);

    /// <summary>
    /// Сделать скриншот окна
    /// </summary>
    Task<Screenshot> CaptureWindowAsync(string windowTitle);

    /// <summary>
    /// Непрерывный захват экрана
    /// </summary>
    IObservable<Screenshot> ContinuousCapture { get; }

    /// <summary>
    /// Начать непрерывный захват
    /// </summary>
    Task StartContinuousCaptureAsync(TimeSpan interval);

    /// <summary>
    /// Остановить захват
    /// </summary>
    Task StopCaptureAsync();
}

/// <summary>
/// Репозиторий для сессий собеседований
/// </summary>
public interface IInterviewSessionRepository
{
    Task<InterviewSession?> GetByIdAsync(Guid id);
    Task<IEnumerable<InterviewSession>> GetAllAsync();
    Task<IEnumerable<InterviewSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Guid> CreateAsync(InterviewSession session);
    Task UpdateAsync(InterviewSession session);
    Task DeleteAsync(Guid id);
}

/// <summary>
/// Репозиторий для профилей пользователей
/// </summary>
public interface IUserProfileRepository
{
    Task<UserProfile?> GetByIdAsync(Guid id);
    Task<UserProfile?> GetByEmailAsync(string email);
    Task<Guid> CreateAsync(UserProfile profile);
    Task UpdateAsync(UserProfile profile);
    Task DeleteAsync(Guid id);
}
