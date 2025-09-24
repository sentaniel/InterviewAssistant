using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Domain.Enums;
using InterviewAssistant.Domain.ValueObjects;
using NAudio.Wave;
using NAudio.Wasapi;
using Microsoft.Extensions.Logging;
using System.Reactive.Subjects;
using System.Reactive.Linq;

namespace InterviewAssistant.Infrastructure.Services;

/// <summary>
/// Сервис захвата аудио на Windows с использованием NAudio
/// </summary>
public class WindowsAudioCaptureService : IAudioCaptureService, IDisposable
{
    private readonly ILogger<WindowsAudioCaptureService> _logger;
    private readonly Subject<AudioFrame> _audioSubject;
    
    private WasapiLoopbackCapture? _loopbackCapture;
    private WaveInEvent? _waveIn;
    private AudioCaptureMode _currentMode;
    private bool _isDisposed;

    public WindowsAudioCaptureService(ILogger<WindowsAudioCaptureService> logger)
    {
        _logger = logger;
        _audioSubject = new Subject<AudioFrame>();
        AudioStream = _audioSubject.AsObservable();
    }

    public IObservable<AudioFrame> AudioStream { get; }
    public bool IsCapturing { get; private set; }

    public async Task<bool> StartCaptureAsync(AudioCaptureMode mode)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(WindowsAudioCaptureService));

        try
        {
            _logger.LogInformation("Запуск захвата аудио в режиме: {Mode}", mode);

            await StopCaptureAsync();
            _currentMode = mode;

            switch (mode)
            {
                case AudioCaptureMode.SystemAudio:
                    return await StartSystemAudioCaptureAsync();
                
                case AudioCaptureMode.Microphone:
                    return await StartMicrophoneCaptureAsync();
                
                case AudioCaptureMode.ApplicationAudio:
                    // Пока используем системный аудио, в будущем можно добавить захват конкретного приложения
                    return await StartSystemAudioCaptureAsync();
                
                default:
                    _logger.LogError("Неподдерживаемый режим захвата: {Mode}", mode);
                    return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запуске захвата аудио");
            return false;
        }
    }

    public async Task StopCaptureAsync()
    {
        if (!IsCapturing)
            return;

        try
        {
            _logger.LogInformation("Остановка захвата аудио");

            _loopbackCapture?.StopRecording();
            _loopbackCapture?.Dispose();
            _loopbackCapture = null;

            _waveIn?.StopRecording();
            _waveIn?.Dispose();
            _waveIn = null;

            IsCapturing = false;

            await Task.Delay(100); // Даем время на очистку ресурсов
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при остановке захвата аудио");
        }
    }

    private async Task<bool> StartSystemAudioCaptureAsync()
    {
        try
        {
            _loopbackCapture = new WasapiLoopbackCapture();
            _loopbackCapture.DataAvailable += OnSystemAudioDataAvailable;
            _loopbackCapture.RecordingStopped += OnRecordingStopped;
            
            _loopbackCapture.StartRecording();
            IsCapturing = true;
            
            _logger.LogInformation("Захват системного аудио запущен");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запуске захвата системного аудио");
            return false;
        }
    }

    private async Task<bool> StartMicrophoneCaptureAsync()
    {
        try
        {
            _waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(44100, 16, 2), // 44.1kHz, 16-bit, stereo
                BufferMilliseconds = 100
            };

            _waveIn.DataAvailable += OnMicrophoneDataAvailable;
            _waveIn.RecordingStopped += OnRecordingStopped;
            
            _waveIn.StartRecording();
            IsCapturing = true;
            
            _logger.LogInformation("Захват с микрофона запущен");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при запуске захвата с микрофона");
            return false;
        }
    }

    private void OnSystemAudioDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (e.BytesRecorded > 0)
        {
            var format = _loopbackCapture?.WaveFormat;
            if (format != null)
            {
                var audioFrame = new AudioFrame(
                    e.Buffer.Take(e.BytesRecorded).ToArray(),
                    format.SampleRate,
                    format.Channels
                );

                _audioSubject.OnNext(audioFrame);
            }
        }
    }

    private void OnMicrophoneDataAvailable(object? sender, WaveInEventArgs e)
    {
        if (e.BytesRecorded > 0)
        {
            var format = _waveIn?.WaveFormat;
            if (format != null)
            {
                var audioFrame = new AudioFrame(
                    e.Buffer.Take(e.BytesRecorded).ToArray(),
                    format.SampleRate,
                    format.Channels
                );

                _audioSubject.OnNext(audioFrame);
            }
        }
    }

    private void OnRecordingStopped(object? sender, StoppedEventArgs e)
    {
        IsCapturing = false;
        
        if (e.Exception != null)
        {
            _logger.LogError(e.Exception, "Захват аудио остановлен с ошибкой");
        }
        else
        {
            _logger.LogInformation("Захват аудио остановлен нормально");
        }
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            StopCaptureAsync().Wait();
            
            _audioSubject?.Dispose();
            _loopbackCapture?.Dispose();
            _waveIn?.Dispose();

            _isDisposed = true;
        }
    }
}
