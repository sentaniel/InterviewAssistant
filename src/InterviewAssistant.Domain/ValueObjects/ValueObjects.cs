namespace InterviewAssistant.Domain.ValueObjects;

/// <summary>
/// Фрейм аудио данных
/// </summary>
public record AudioFrame
{
    public byte[] Data { get; init; }
    public int SampleRate { get; init; }
    public int Channels { get; init; }
    public DateTime Timestamp { get; init; }
    public TimeSpan Duration { get; init; }

    public AudioFrame(byte[] data, int sampleRate = 44100, int channels = 2)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        SampleRate = sampleRate;
        Channels = channels;
        Timestamp = DateTime.UtcNow;
        Duration = TimeSpan.FromSeconds((double)data.Length / (sampleRate * channels * 2)); // 16-bit samples
    }
}

/// <summary>
/// Скриншот экрана
/// </summary>
public record Screenshot
{
    public byte[] Data { get; init; }
    public DateTime Timestamp { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public string WindowTitle { get; init; }

    public Screenshot(byte[] data, int width, int height, string windowTitle = "")
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        Width = width;
        Height = height;
        WindowTitle = windowTitle;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Ответ от ИИ
/// </summary>
public record AIResponse
{
    public string Text { get; init; }
    public double Confidence { get; init; }
    public string[] Keywords { get; init; }
    public string Category { get; init; }
    public DateTime Timestamp { get; init; }

    public AIResponse(string text, double confidence = 0.0, string[]? keywords = null, string category = "")
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Confidence = Math.Clamp(confidence, 0.0, 1.0);
        Keywords = keywords ?? Array.Empty<string>();
        Category = category;
        Timestamp = DateTime.UtcNow;
    }
}

/// <summary>
/// Предложение для кода
/// </summary>
public record CodeSuggestion
{
    public string Code { get; init; }
    public string Explanation { get; init; }
    public string Language { get; init; }
    public double Confidence { get; init; }
    public string[] Tags { get; init; }

    public CodeSuggestion(string code, string explanation, string language, double confidence = 0.0, string[]? tags = null)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Explanation = explanation ?? "";
        Language = language ?? "text";
        Confidence = Math.Clamp(confidence, 0.0, 1.0);
        Tags = tags ?? Array.Empty<string>();
    }
}
