using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reactive.Subjects;
using System.Reactive.Linq;
using System.Runtime.InteropServices;

namespace InterviewAssistant.Infrastructure.Services;

/// <summary>
/// Сервис захвата экрана для Windows
/// </summary>
public class WindowsScreenCaptureService : IScreenCaptureService, IDisposable
{
    private readonly ILogger<WindowsScreenCaptureService> _logger;
    private readonly Subject<Screenshot> _screenshotSubject;
    private Timer? _captureTimer;
    private bool _isDisposed;

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, System.Text.StringBuilder text, int count);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hwnd, ref Rectangle rectangle);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int nIndex);

    private const int SM_CXSCREEN = 0;
    private const int SM_CYSCREEN = 1;

    public WindowsScreenCaptureService(ILogger<WindowsScreenCaptureService> logger)
    {
        _logger = logger;
        _screenshotSubject = new Subject<Screenshot>();
        ContinuousCapture = _screenshotSubject.AsObservable();
    }

    public IObservable<Screenshot> ContinuousCapture { get; }

    public async Task<Screenshot> CaptureScreenAsync(Rectangle? region = null)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(WindowsScreenCaptureService));

        try
        {
            _logger.LogDebug("Захват экрана");

            var bounds = region ?? new Rectangle(0, 0, GetSystemMetrics(SM_CXSCREEN), GetSystemMetrics(SM_CYSCREEN));

            using var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(bitmap);
            
            graphics.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size, CopyPixelOperation.SourceCopy);

            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);

            return new Screenshot(
                stream.ToArray(),
                bounds.Width,
                bounds.Height,
                "Screen Capture"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при захвате экрана");
            throw;
        }
    }

    public async Task<Screenshot> CaptureWindowAsync(string windowTitle)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(WindowsScreenCaptureService));

        try
        {
            _logger.LogDebug("Захват окна: {WindowTitle}", windowTitle);

            var foregroundWindow = GetForegroundWindow();
            var currentWindowTitle = GetWindowTitle(foregroundWindow);

            Rectangle windowRect = new Rectangle();
            GetWindowRect(foregroundWindow, ref windowRect);

            if (windowRect.Width <= 0 || windowRect.Height <= 0)
            {
                _logger.LogWarning("Не удалось получить размеры окна");
                return await CaptureScreenAsync();
            }

            using var bitmap = new Bitmap(windowRect.Width, windowRect.Height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(bitmap);
            
            graphics.CopyFromScreen(
                windowRect.X, 
                windowRect.Y, 
                0, 
                0, 
                new Size(windowRect.Width, windowRect.Height), 
                CopyPixelOperation.SourceCopy
            );

            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);

            return new Screenshot(
                stream.ToArray(),
                windowRect.Width,
                windowRect.Height,
                currentWindowTitle
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при захвате окна: {WindowTitle}", windowTitle);
            return await CaptureScreenAsync();
        }
    }

    public async Task StartContinuousCaptureAsync(TimeSpan interval)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(WindowsScreenCaptureService));

        _logger.LogInformation("Запуск непрерывного захвата экрана с интервалом: {Interval}", interval);

        await StopCaptureAsync();

        _captureTimer = new Timer(async _ =>
        {
            try
            {
                var screenshot = await CaptureScreenAsync();
                _screenshotSubject.OnNext(screenshot);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при непрерывном захвате экрана");
            }
        }, null, TimeSpan.Zero, interval);
    }

    public async Task StopCaptureAsync()
    {
        if (_captureTimer != null)
        {
            _logger.LogInformation("Остановка непрерывного захвата экрана");
            
            await _captureTimer.DisposeAsync();
            _captureTimer = null;
        }
    }

    private string GetWindowTitle(IntPtr hWnd)
    {
        const int maxLength = 256;
        var text = new System.Text.StringBuilder(maxLength);
        
        if (GetWindowText(hWnd, text, maxLength) > 0)
        {
            return text.ToString();
        }
        
        return "Unknown Window";
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            StopCaptureAsync().Wait();
            _screenshotSubject?.Dispose();
            _isDisposed = true;
        }
    }
}
