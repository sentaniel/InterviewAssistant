using Microsoft.UI.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using InterviewAssistant.Application.Interfaces;
using InterviewAssistant.Application.Services;
using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Infrastructure.Services;
using InterviewAssistant.Infrastructure.ExternalServices;
using InterviewAssistant.Presentation.ViewModels;
using InterviewAssistant.Presentation.Views;
using Serilog;
using System.Reflection;

namespace InterviewAssistant.Presentation;

/// <summary>
/// Основной класс приложения с конфигурацией DI
/// </summary>
public partial class App : Application
{
    private static IHost? _host;

    public static T GetService<T>()
        where T : class
    {
        if (_host?.Services.GetService(typeof(T)) is not T service)
        {
            throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
        }

        return service;
    }

    public static MainWindow? MainWindow { get; private set; }

    public App()
    {
        this.InitializeComponent();
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        // Конфигурируем и создаем хост
        _host = CreateHostBuilder(args).Build();
        await _host.StartAsync();

        // Создаем главное окно
        MainWindow = GetService<MainWindow>();
        MainWindow.Activate();
    }

    private static IHostBuilder CreateHostBuilder(LaunchActivatedEventArgs args) =>
        Host.CreateDefaultBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .ConfigureAppConfiguration((context, config) =>
            {
                // Загружаем конфигурацию из appsettings.json
                config.SetBasePath(AppContext.BaseDirectory);
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", 
                    optional: true, reloadOnChange: true);
                config.AddEnvironmentVariables();
            })
            .UseSerilog((context, services, loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(context.Configuration)
                    .ReadFrom.Services(services)
                    .Enrich.FromLogContext()
                    .WriteTo.File("Logs/interview-assistant-.log", 
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 7)
                    .WriteTo.Debug();
            })
            .ConfigureServices((context, services) =>
            {
                // Регистрируем конфигурацию
                services.AddSingleton(context.Configuration);

                // Регистрируем Domain Services
                services.AddSingleton<IAudioCaptureService, WindowsAudioCaptureService>();
                services.AddSingleton<IScreenCaptureService, WindowsScreenCaptureService>();
                services.AddSingleton<ISpeechToTextService, AzureSpeechToTextService>();
                services.AddSingleton<IAIAssistantService, OpenAIAssistantService>();

                // Регистрируем Application Services
                services.AddScoped<IInterviewSessionService, InterviewSessionService>();
                services.AddScoped<IAudioProcessingService, AudioProcessingApplicationService>();
                services.AddScoped<IScreenProcessingService, ScreenProcessingApplicationService>();
                services.AddScoped<IAIProcessingService, AIProcessingApplicationService>();
                services.AddScoped<INotificationService, WindowsNotificationService>();
                services.AddScoped<ISettingsService, SettingsService>();

                // Регистрируем Infrastructure Services (заглушки пока)
                services.AddScoped<IInterviewSessionRepository, InMemoryInterviewSessionRepository>();
                services.AddScoped<IUserProfileRepository, InMemoryUserProfileRepository>();

                // Регистрируем ViewModels
                services.AddTransient<MainWindowViewModel>();

                // Регистрируем Views
                services.AddTransient<MainWindow>();

                // Добавляем HTTP клиент для внешних API
                services.AddHttpClient();
            });

    protected override async void OnActivated(IActivatedEventArgs args)
    {
        base.OnActivated(args);
    }

    private async void Application_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        var logger = GetService<ILogger<App>>();
        logger.LogError(e.Exception, "Необработанное исключение в приложении");
        
        // Показываем сообщение пользователю
        var dialog = new ContentDialog()
        {
            Title = "Ошибка приложения",
            Content = $"Произошла неожиданная ошибка:\n{e.Exception.Message}",
            PrimaryButtonText = "Закрыть",
            XamlRoot = MainWindow?.Content.XamlRoot
        };

        await dialog.ShowAsync();
        
        e.Handled = true;
    }
}

// Заглушки для сервисов Application слоя
public class AudioProcessingApplicationService : IAudioProcessingService
{
    private readonly IAudioCaptureService _audioCaptureService;
    private readonly ISpeechToTextService _speechToTextService;

    public AudioProcessingApplicationService(
        IAudioCaptureService audioCaptureService,
        ISpeechToTextService speechToTextService)
    {
        _audioCaptureService = audioCaptureService;
        _speechToTextService = speechToTextService;
    }

    public bool IsRecording => _audioCaptureService.IsCapturing;

    public IObservable<string> GetTranscriptionStream() => _speechToTextService.RealTimeTranscription;

    public async Task<string> ProcessAudioToTextAsync(Domain.ValueObjects.AudioFrame audioFrame)
    {
        return await _speechToTextService.ConvertSpeechToTextAsync(audioFrame);
    }

    public async Task<bool> StartRecordingAsync(Application.DTOs.AudioCaptureSettingsDto settings)
    {
        var success = await _audioCaptureService.StartCaptureAsync(settings.Mode);
        if (success)
        {
            await _speechToTextService.StartContinuousRecognitionAsync();
        }
        return success;
    }

    public async Task StopRecordingAsync()
    {
        await _speechToTextService.StopRecognitionAsync();
        await _audioCaptureService.StopCaptureAsync();
    }
}

public class ScreenProcessingApplicationService : IScreenProcessingService
{
    private readonly IScreenCaptureService _screenCaptureService;

    public ScreenProcessingApplicationService(IScreenCaptureService screenCaptureService)
    {
        _screenCaptureService = screenCaptureService;
    }

    public async Task<Domain.ValueObjects.Screenshot> CaptureActiveWindowAsync()
    {
        return await _screenCaptureService.CaptureWindowAsync("");
    }

    public async Task<Domain.ValueObjects.Screenshot> CaptureCurrentScreenAsync()
    {
        return await _screenCaptureService.CaptureScreenAsync();
    }

    public async Task<string> AnalyzeCodeFromScreenshotAsync(Domain.ValueObjects.Screenshot screenshot)
    {
        // Заглушка - в реальной реализации здесь будет OCR
        return "// Код, извлеченный с экрана\npublic class Example { }";
    }

    public async Task<string> ExtractTextFromScreenshotAsync(Domain.ValueObjects.Screenshot screenshot)
    {
        // Заглушка - в реальной реализации здесь будет OCR
        return "Текст, извлеченный с экрана";
    }

    public async Task StartAutoCaptureAsync(TimeSpan interval)
    {
        await _screenCaptureService.StartContinuousCaptureAsync(interval);
    }

    public async Task StopAutoCaptureAsync()
    {
        await _screenCaptureService.StopCaptureAsync();
    }
}

public class AIProcessingApplicationService : IAIProcessingService
{
    private readonly IAIAssistantService _aiAssistantService;

    public AIProcessingApplicationService(IAIAssistantService aiAssistantService)
    {
        _aiAssistantService = aiAssistantService;
    }

    public async Task<Application.DTOs.AIResponseDto> AnalyzeQuestionAsync(string question, Domain.Enums.QuestionDifficulty targetLevel)
    {
        var response = await _aiAssistantService.GetTechnologyTipsAsync("general", targetLevel);
        return new Application.DTOs.AIResponseDto
        {
            Text = response.Text,
            Confidence = response.Confidence,
            Keywords = response.Keywords,
            Category = response.Category,
            Timestamp = response.Timestamp
        };
    }

    public async Task<List<string>> ExtractKeywordsAsync(string text)
    {
        // Простое извлечение ключевых слов
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(5).ToList();
    }

    public async Task<Application.DTOs.CodeSuggestionDto> GetCodeAssistanceAsync(string code, byte[]? screenshot = null, Application.DTOs.AISettingsDto settings = null)
    {
        Domain.ValueObjects.Screenshot? screenshotObj = null;
        if (screenshot != null)
        {
            screenshotObj = new Domain.ValueObjects.Screenshot(screenshot, 1920, 1080, "Screen");
        }

        var suggestion = await _aiAssistantService.AnalyzeCodeChallengeAsync(code, screenshotObj);
        return new Application.DTOs.CodeSuggestionDto
        {
            Code = suggestion.Code,
            Explanation = suggestion.Explanation,
            Language = suggestion.Language,
            Confidence = suggestion.Confidence,
            Tags = suggestion.Tags
        };
    }

    public async Task<Application.DTOs.AIResponseDto> GetInterviewAssistanceAsync(string question, Application.DTOs.InterviewSessionDto session, Application.DTOs.AISettingsDto settings)
    {
        var sessionEntity = new Domain.Entities.InterviewSession
        {
            Title = session.Title,
            Type = session.Type,
            Company = session.Company,
            Position = session.Position,
            Technologies = session.Technologies
        };

        var response = await _aiAssistantService.GetInterviewHelpAsync(question, sessionEntity);
        return new Application.DTOs.AIResponseDto
        {
            Text = response.Text,
            Confidence = response.Confidence,
            Keywords = response.Keywords,
            Category = response.Category,
            Timestamp = response.Timestamp
        };
    }

    public async Task<string> SummarizeSessionAsync(Application.DTOs.InterviewSessionDto session)
    {
        return $"Сессия '{session.Title}' в компании {session.Company} на позицию {session.Position}. Длительность: {session.Duration}";
    }
}

// Простые заглушки для репозиториев
public class InMemoryInterviewSessionRepository : IInterviewSessionRepository
{
    private readonly List<Domain.Entities.InterviewSession> _sessions = new();

    public async Task<Guid> CreateAsync(Domain.Entities.InterviewSession session)
    {
        _sessions.Add(session);
        return session.Id;
    }

    public async Task DeleteAsync(Guid id)
    {
        _sessions.RemoveAll(s => s.Id == id);
    }

    public async Task<IEnumerable<Domain.Entities.InterviewSession>> GetAllAsync()
    {
        return _sessions;
    }

    public async Task<Domain.Entities.InterviewSession?> GetByIdAsync(Guid id)
    {
        return _sessions.FirstOrDefault(s => s.Id == id);
    }

    public async Task<IEnumerable<Domain.Entities.InterviewSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return _sessions.Where(s => s.StartTime >= startDate && s.StartTime <= endDate);
    }

    public async Task UpdateAsync(Domain.Entities.InterviewSession session)
    {
        var index = _sessions.FindIndex(s => s.Id == session.Id);
        if (index >= 0)
        {
            _sessions[index] = session;
        }
    }
}

public class InMemoryUserProfileRepository : IUserProfileRepository
{
    private readonly List<Domain.Entities.UserProfile> _profiles = new();

    public async Task<Guid> CreateAsync(Domain.Entities.UserProfile profile)
    {
        _profiles.Add(profile);
        return profile.Id;
    }

    public async Task DeleteAsync(Guid id)
    {
        _profiles.RemoveAll(p => p.Id == id);
    }

    public async Task<Domain.Entities.UserProfile?> GetByEmailAsync(string email)
    {
        return _profiles.FirstOrDefault(p => p.Email == email);
    }

    public async Task<Domain.Entities.UserProfile?> GetByIdAsync(Guid id)
    {
        return _profiles.FirstOrDefault(p => p.Id == id);
    }

    public async Task UpdateAsync(Domain.Entities.UserProfile profile)
    {
        var index = _profiles.FindIndex(p => p.Id == profile.Id);
        if (index >= 0)
        {
            _profiles[index] = profile;
        }
    }
}

public class WindowsNotificationService : INotificationService
{
    public async Task ShowErrorAsync(string error)
    {
        // Заглушка для уведомлений
    }

    public async Task ShowNotificationAsync(string title, string message, Application.Interfaces.NotificationType type)
    {
        // Заглушка для уведомлений
    }

    public async Task ShowAIResponseReadyAsync()
    {
        // Заглушка для уведомлений
    }

    public async Task ShowQuestionDetectedAsync(string question)
    {
        // Заглушка для уведомлений
    }
}

public class SettingsService : ISettingsService
{
    private readonly Dictionary<string, object> _settings = new();

    public async Task<Dictionary<string, object>> GetAllSettingsAsync()
    {
        return _settings;
    }

    public async Task<T> GetSettingAsync<T>(string key, T defaultValue = default)
    {
        return _settings.TryGetValue(key, out var value) ? (T)value : defaultValue;
    }

    public async Task ExportSettingsAsync(string filePath)
    {
        // Заглушка
    }

    public async Task ImportSettingsAsync(string filePath)
    {
        // Заглушка
    }

    public async Task ResetToDefaultsAsync()
    {
        _settings.Clear();
    }

    public async Task SetSettingAsync<T>(string key, T value)
    {
        _settings[key] = value;
    }
}
