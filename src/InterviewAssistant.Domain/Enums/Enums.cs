namespace InterviewAssistant.Domain.Enums;

/// <summary>
/// Режим захвата аудио
/// </summary>
public enum AudioCaptureMode
{
    /// <summary>
    /// Захват всего системного аудио
    /// </summary>
    SystemAudio,

    /// <summary>
    /// Захват аудио конкретного приложения
    /// </summary>
    ApplicationAudio,

    /// <summary>
    /// Захват с микрофона
    /// </summary>
    Microphone
}

/// <summary>
/// Тип собеседования
/// </summary>
public enum InterviewType
{
    /// <summary>
    /// Техническое собеседование
    /// </summary>
    Technical,

    /// <summary>
    /// HR собеседование
    /// </summary>
    HR,

    /// <summary>
    /// Системный дизайн
    /// </summary>
    SystemDesign,

    /// <summary>
    /// Live coding
    /// </summary>
    LiveCoding
}

/// <summary>
/// Уровень сложности вопроса
/// </summary>
public enum QuestionDifficulty
{
    Junior,
    Middle,
    Senior,
    Lead
}

/// <summary>
/// Статус сессии
/// </summary>
public enum SessionStatus
{
    NotStarted,
    Recording,
    Processing,
    Paused,
    Completed,
    Error
}
