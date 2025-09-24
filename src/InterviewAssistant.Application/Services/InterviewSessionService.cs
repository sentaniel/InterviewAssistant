using InterviewAssistant.Application.DTOs;
using InterviewAssistant.Application.Interfaces;
using InterviewAssistant.Domain.Entities;
using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace InterviewAssistant.Application.Services;

/// <summary>
/// Основной сервис для управления сессиями собеседований
/// </summary>
public class InterviewSessionService : IInterviewSessionService
{
    private readonly IInterviewSessionRepository _repository;
    private readonly ILogger<InterviewSessionService> _logger;

    public InterviewSessionService(
        IInterviewSessionRepository repository,
        ILogger<InterviewSessionService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<InterviewSessionDto> CreateSessionAsync(CreateInterviewSessionDto dto)
    {
        _logger.LogInformation("Создание новой сессии собеседования: {Title}", dto.Title);

        var session = new InterviewSession
        {
            Title = dto.Title,
            Type = dto.Type,
            Company = dto.Company,
            Position = dto.Position,
            Technologies = dto.Technologies,
            Notes = dto.Notes
        };

        var sessionId = await _repository.CreateAsync(session);
        session = await _repository.GetByIdAsync(sessionId);

        return MapToDto(session!);
    }

    public async Task<InterviewSessionDto?> GetSessionAsync(Guid id)
    {
        var session = await _repository.GetByIdAsync(id);
        return session != null ? MapToDto(session) : null;
    }

    public async Task<IEnumerable<InterviewSessionDto>> GetAllSessionsAsync()
    {
        var sessions = await _repository.GetAllAsync();
        return sessions.Select(MapToDto);
    }

    public async Task<IEnumerable<InterviewSessionDto>> GetRecentSessionsAsync(int count = 10)
    {
        var sessions = await _repository.GetAllAsync();
        return sessions
            .OrderByDescending(s => s.StartTime)
            .Take(count)
            .Select(MapToDto);
    }

    public async Task UpdateSessionAsync(Guid id, InterviewSessionDto dto)
    {
        _logger.LogInformation("Обновление сессии: {Id}", id);

        var session = await _repository.GetByIdAsync(id);
        if (session == null)
            throw new InvalidOperationException($"Сессия с ID {id} не найдена");

        session.Title = dto.Title;
        session.Company = dto.Company;
        session.Position = dto.Position;
        session.Technologies = dto.Technologies;
        session.Notes = dto.Notes;

        await _repository.UpdateAsync(session);
    }

    public async Task DeleteSessionAsync(Guid id)
    {
        _logger.LogInformation("Удаление сессии: {Id}", id);
        await _repository.DeleteAsync(id);
    }

    public async Task<bool> StartSessionAsync(Guid id)
    {
        _logger.LogInformation("Запуск сессии: {Id}", id);

        var session = await _repository.GetByIdAsync(id);
        if (session == null)
            return false;

        session.Start();
        await _repository.UpdateAsync(session);
        
        return true;
    }

    public async Task<bool> PauseSessionAsync(Guid id)
    {
        _logger.LogInformation("Пауза сессии: {Id}", id);

        var session = await _repository.GetByIdAsync(id);
        if (session == null)
            return false;

        session.Pause();
        await _repository.UpdateAsync(session);
        
        return true;
    }

    public async Task<bool> CompleteSessionAsync(Guid id)
    {
        _logger.LogInformation("Завершение сессии: {Id}", id);

        var session = await _repository.GetByIdAsync(id);
        if (session == null)
            return false;

        session.Complete();
        await _repository.UpdateAsync(session);
        
        return true;
    }

    private static InterviewSessionDto MapToDto(InterviewSession session)
    {
        return new InterviewSessionDto
        {
            Id = session.Id,
            Title = session.Title,
            Type = session.Type,
            Company = session.Company,
            Position = session.Position,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            Status = session.Status,
            Duration = session.Duration,
            Technologies = session.Technologies,
            QuestionCount = session.Questions.Count,
            Notes = session.Notes
        };
    }
}
