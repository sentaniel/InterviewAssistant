using System.Reactive.Linq;
using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Domain.ValueObjects;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Reactive.Subjects;
using System.Text;

namespace InterviewAssistant.Infrastructure.ExternalServices;

/// <summary>
/// Сервис преобразования речи в текст с использованием Azure Cognitive Services
/// </summary>
public class AzureSpeechToTextService : ISpeechToTextService, IDisposable
{
    private readonly ILogger<AzureSpeechToTextService> _logger;
    private readonly IConfiguration _configuration;
    private readonly Subject<string> _transcriptionSubject;
    
    private SpeechRecognizer? _speechRecognizer;
    private AudioConfig? _audioConfig;
    private bool _isDisposed;

    public AzureSpeechToTextService(
        ILogger<AzureSpeechToTextService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        _transcriptionSubject = new Subject<string>();
        RealTimeTranscription = _transcriptionSubject.AsObservable();
    }

    public IObservable<string> RealTimeTranscription { get; }

    public async Task<string> ConvertSpeechToTextAsync(AudioFrame audio)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(AzureSpeechToTextService));

        try
        {
            _logger.LogDebug("Преобразование аудио в текст");

            var subscriptionKey = _configuration["Azure:Speech:SubscriptionKey"];
            var region = _configuration["Azure:Speech:Region"];

            if (string.IsNullOrEmpty(subscriptionKey) || string.IsNullOrEmpty(region))
            {
                throw new InvalidOperationException("Azure Speech Service не настроен. Проверьте конфигурацию.");
            }

            var config = SpeechConfig.FromSubscription(subscriptionKey, region);
            config.SpeechRecognitionLanguage = "ru-RU"; // Можно сделать настраиваемым
            
            // Создаем временный файл для аудио данных
            var tempFile = Path.GetTempFileName();
            await File.WriteAllBytesAsync(tempFile, audio.Data);

            try
            {
                using var audioConfig = AudioConfig.FromWavFileInput(tempFile);
                using var recognizer = new SpeechRecognizer(config, audioConfig);

                var result = await recognizer.RecognizeOnceAsync();

                return result.Reason switch
                {
                    ResultReason.RecognizedSpeech => result.Text,
                    ResultReason.NoMatch => "",
                    ResultReason.Canceled => 
                        throw new InvalidOperationException($"Распознавание отменено: {CancellationDetails.FromResult(result).Reason}"),
                    _ => ""
                };
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при преобразовании речи в текст");
            return "";
        }
    }

    public async Task StartContinuousRecognitionAsync()
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(AzureSpeechToTextService));

        try
        {
            _logger.LogInformation("Запуск непрерывного распознавания речи");

            await StopRecognitionAsync();

            var subscriptionKey = _configuration["Azure:Speech:SubscriptionKey"];
            var region = _configuration["Azure:Speech:Region"];

            if (string.IsNullOrEmpty(subscriptionKey) || string.IsNullOrEmpty(region))
            {
                throw new InvalidOperationException("Azure Speech Service не настроен. Проверьте конфигурацию.");
            }

            var config = SpeechConfig.FromSubscription(subscriptionKey, region);
            config.SpeechRecognitionLanguage = "ru-RU";

            _audioConfig = AudioConfig.FromDefaultMicrophoneInput();
            _speechRecognizer = new SpeechRecognizer(config, _audioConfig);

            _speechRecognizer.Recognized += OnSpeechRecognized;
            _speechRecognizer.Recognizing += OnSpeechRecognizing;
            _speechRecognizer.Canceled += OnRecognitionCanceled;
            _speechRecognizer.SessionStarted += OnSessionStarted;
            _speechRecognizer.SessionStopped += OnSessionStopped;

            await _speechRecognizer.StartContinuousRecognitionAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запуске непрерывного распознавания");
            throw;
        }
    }

    public async Task StopRecognitionAsync()
    {
        if (_speechRecognizer != null)
        {
            _logger.LogInformation("Остановка распознавания речи");

            try
            {
                await _speechRecognizer.StopContinuousRecognitionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ошибка при остановке распознавания");
            }

            _speechRecognizer.Dispose();
            _speechRecognizer = null;
        }

        _audioConfig?.Dispose();
        _audioConfig = null;
    }

    private void OnSpeechRecognized(object? sender, SpeechRecognitionEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.Result.Text))
        {
            _logger.LogDebug("Распознан текст: {Text}", e.Result.Text);
            _transcriptionSubject.OnNext(e.Result.Text);
        }
    }

    private void OnSpeechRecognizing(object? sender, SpeechRecognitionEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.Result.Text))
        {
            _logger.LogDebug("Промежуточный текст: {Text}", e.Result.Text);
            // Можно отправлять промежуточные результаты с префиксом
            _transcriptionSubject.OnNext($"[Распознается...] {e.Result.Text}");
        }
    }

    private void OnRecognitionCanceled(object? sender, SpeechRecognitionCanceledEventArgs e)
    {
        _logger.LogWarning("Распознавание отменено: {Reason}, детали: {ErrorDetails}", 
            e.Reason, e.ErrorDetails);
    }

    private void OnSessionStarted(object? sender, SessionEventArgs e)
    {
        _logger.LogInformation("Сессия распознавания запущена");
    }

    private void OnSessionStopped(object? sender, SessionEventArgs e)
    {
        _logger.LogInformation("Сессия распознавания остановлена");
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            StopRecognitionAsync().Wait();
            _transcriptionSubject?.Dispose();
            _isDisposed = true;
        }
    }
}
