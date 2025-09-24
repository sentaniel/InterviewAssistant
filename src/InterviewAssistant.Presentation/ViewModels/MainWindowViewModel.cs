using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InterviewAssistant.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.ObjectModel;

namespace InterviewAssistant.Presentation.ViewModels;

/// <summary>
/// ViewModel для главного окна
/// </summary>
public partial class MainWindowViewModel : ObservableObject
{
    private readonly ILogger<MainWindowViewModel> _logger;
    private readonly IInterviewSessionService _sessionService;
    private readonly IAudioProcessingService _audioService;
    private readonly IScreenProcessingService _screenService;
    private readonly IAIProcessingService _aiService;

    [ObservableProperty]
    private string currentPageTitle = "Interview Assistant";

    [ObservableProperty]
    private bool isRecording = false;

    [ObservableProperty]
    private bool isCapturingScreen = false;

    [ObservableProperty]
    private string connectionStatus = "Не подключено";

    [ObservableProperty]
    private string lastTranscription = "";

    [ObservableProperty]
    private string lastAIResponse = "";

    public ObservableCollection<string> RecentTranscriptions { get; } = new();
    public ObservableCollection<string> RecentAIResponses { get; } = new();

    public MainWindowViewModel(
        ILogger<MainWindowViewModel> logger,
        IInterviewSessionService sessionService,
        IAudioProcessingService audioService,
        IScreenProcessingService screenService,
        IAIProcessingService aiService)
    {
        _logger = logger;
        _sessionService = sessionService;
        _audioService = audioService;
        _screenService = screenService;
        _aiService = aiService;

        InitializeAsync();
    }

    private async void InitializeAsync()
    {
        try
        {
            _logger.LogInformation("Инициализация главного окна");
            
            // Подписываемся на события аудио сервиса
            _audioService.GetTranscriptionStream().Subscribe(OnTranscriptionReceived);
            
            ConnectionStatus = "Готов к работе";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при инициализации главного окна");
            ConnectionStatus = "Ошибка инициализации";
        }
    }

    [RelayCommand]
    private async Task StartRecordingAsync()
    {
        try
        {
            _logger.LogInformation("Запуск записи аудио");
            
            var success = await _audioService.StartRecordingAsync(new Application.DTOs.AudioCaptureSettingsDto
            {
                Mode = Domain.Enums.AudioCaptureMode.SystemAudio,
                SampleRate = 44100,
                Channels = 2,
                NoiseReduction = true
            });

            if (success)
            {
                IsRecording = true;
                ConnectionStatus = "Запись аудио...";
                _logger.LogInformation("Запись аудио запущена успешно");
            }
            else
            {
                ConnectionStatus = "Ошибка запуска записи";
                _logger.LogWarning("Не удалось запустить запись аудио");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запуске записи");
            ConnectionStatus = "Ошибка записи";
        }
    }

    [RelayCommand]
    private async Task StopRecordingAsync()
    {
        try
        {
            _logger.LogInformation("Остановка записи аудио");
            
            await _audioService.StopRecordingAsync();
            IsRecording = false;
            ConnectionStatus = "Запись остановлена";
            
            _logger.LogInformation("Запись аудио остановлена");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при остановке записи");
            ConnectionStatus = "Ошибка остановки";
        }
    }

    [RelayCommand]
    private async Task CaptureScreenAsync()
    {
        try
        {
            _logger.LogInformation("Захват экрана");
            
            var screenshot = await _screenService.CaptureCurrentScreenAsync();
            var codeText = await _screenService.AnalyzeCodeFromScreenshotAsync(screenshot);
            
            if (!string.IsNullOrEmpty(codeText))
            {
                var codeSuggestion = await _aiService.GetCodeAssistanceAsync(codeText, screenshot.Data);
                LastAIResponse = codeSuggestion.Explanation;
                RecentAIResponses.Insert(0, codeSuggestion.Explanation);
                
                // Ограничиваем количество элементов
                while (RecentAIResponses.Count > 10)
                {
                    RecentAIResponses.RemoveAt(RecentAIResponses.Count - 1);
                }
            }
            
            ConnectionStatus = "Скриншот обработан";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при захвате экрана");
            ConnectionStatus = "Ошибка захвата экрана";
        }
    }

    [RelayCommand]
    private async Task GetAIHelpAsync()
    {
        try
        {
            if (string.IsNullOrEmpty(LastTranscription))
            {
                ConnectionStatus = "Нет текста для анализа";
                return;
            }

            _logger.LogInformation("Запрос помощи ИИ");
            
            // Создаем контекст сессии
            var sessionContext = new Application.DTOs.InterviewSessionDto
            {
                Title = "Текущая сессия",
                Type = Domain.Enums.InterviewType.Technical,
                Company = "Тестовая компания",
                Position = ".NET Developer",
                Technologies = new List<string> { "C#", ".NET", "ASP.NET Core" }
            };

            var aiSettings = new Application.DTOs.AISettingsDto
            {
                Provider = "OpenAI",
                Model = "gpt-4",
                Temperature = 0.7,
                MaxTokens = 500,
                Language = "ru"
            };

            var response = await _aiService.GetInterviewAssistanceAsync(
                LastTranscription, 
                sessionContext, 
                aiSettings);

            LastAIResponse = response.Text;
            RecentAIResponses.Insert(0, response.Text);
            
            // Ограничиваем количество элементов
            while (RecentAIResponses.Count > 10)
            {
                RecentAIResponses.RemoveAt(RecentAIResponses.Count - 1);
            }

            ConnectionStatus = "ИИ помощь получена";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении помощи ИИ");
            ConnectionStatus = "Ошибка ИИ";
            LastAIResponse = "Ошибка при получении помощи ИИ";
        }
    }

    [RelayCommand]
    private async Task OpenSettingsAsync()
    {
        _logger.LogInformation("Открытие настроек");
        // TODO: Реализовать окно настроек
    }

    [RelayCommand]
    private async Task ExitApplicationAsync()
    {
        _logger.LogInformation("Закрытие приложения");
        
        // Останавливаем все сервисы
        if (IsRecording)
        {
            await StopRecordingAsync();
        }

        Microsoft.UI.Xaml.Application.Current.Exit();
    }

    private void OnTranscriptionReceived(string transcription)
    {
        try
        {
            if (!string.IsNullOrEmpty(transcription))
            {
                LastTranscription = transcription;
                RecentTranscriptions.Insert(0, transcription);
                
                // Ограничиваем количество элементов
                while (RecentTranscriptions.Count > 10)
                {
                    RecentTranscriptions.RemoveAt(RecentTranscriptions.Count - 1);
                }

                ConnectionStatus = "Текст распознан";
                _logger.LogDebug("Получена транскрипция: {Transcription}", transcription);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при обработке транскрипции");
        }
    }
}
