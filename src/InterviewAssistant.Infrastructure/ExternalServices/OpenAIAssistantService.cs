using InterviewAssistant.Domain.Interfaces;
using InterviewAssistant.Domain.Entities;
using InterviewAssistant.Domain.ValueObjects;
using InterviewAssistant.Domain.Enums;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace InterviewAssistant.Infrastructure.ExternalServices;

/// <summary>
/// Сервис ИИ помощника с использованием OpenAI
/// </summary>
public class OpenAIAssistantService : IAIAssistantService
{
    private readonly ILogger<OpenAIAssistantService> _logger;
    private readonly IConfiguration _configuration;
    private readonly OpenAIClient _openAIClient;

    public OpenAIAssistantService(
        ILogger<OpenAIAssistantService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;

        var apiKey = _configuration["OpenAI:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("OpenAI API ключ не настроен. Проверьте конфигурацию.");
        }

        _openAIClient = new OpenAIClient(apiKey);
    }

    public async Task<AIResponse> GetInterviewHelpAsync(string question, InterviewSession context)
    {
        try
        {
            _logger.LogInformation("Запрос помощи ИИ для вопроса: {Question}", question.Substring(0, Math.Min(50, question.Length)));

            var prompt = BuildInterviewPrompt(question, context);
            var chatOptions = new ChatCompletionsOptions
            {
                DeploymentName = _configuration["OpenAI:Model"] ?? "gpt-4",
                Messages =
                {
                    new ChatRequestSystemMessage(@"
                        Ты опытный технический специалист и ментор, который помогает разработчикам во время собеседований.
                        Твоя задача - предоставить краткий, точный и полезный ответ на технический вопрос.
                        
                        Правила:
                        1. Ответ должен быть кратким (максимум 2-3 предложения)
                        2. Используй простую терминологию
                        3. Сфокусируйся на ключевых концепциях
                        4. Если нужен код, дай минимальный пример
                        5. Отвечай на русском языке
                        6. Будь уверен и точен
                    "),
                    new ChatRequestUserMessage(prompt)
                },
                MaxTokens = 500,
                Temperature = 0.7f
            };

            var response = await _openAIClient.GetChatCompletionsAsync(chatOptions);
            var aiResponseText = response.Value.Choices.First().Message.Content;

            var confidence = CalculateConfidence(question, aiResponseText);
            var keywords = ExtractKeywords(aiResponseText);

            return new AIResponse(
                aiResponseText,
                confidence,
                keywords,
                GetQuestionCategory(question)
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении помощи ИИ");
            return new AIResponse(
                "Извините, произошла ошибка при обработке вашего вопроса.",
                0.0,
                Array.Empty<string>(),
                "error"
            );
        }
    }

    public async Task<CodeSuggestion> AnalyzeCodeChallengeAsync(string code, Screenshot? screenshot = null)
    {
        try
        {
            _logger.LogInformation("Анализ кода для live coding");

            var prompt = BuildCodeAnalysisPrompt(code, screenshot);
            var chatOptions = new ChatCompletionsOptions
            {
                DeploymentName = _configuration["OpenAI:Model"] ?? "gpt-4",
                Messages =
                {
                    new ChatRequestSystemMessage(@"
                        Ты эксперт по программированию, который помогает с live coding задачами.
                        
                        Твоя задача:
                        1. Проанализировать код и найти ошибки или улучшения
                        2. Предложить оптимизацию или исправления
                        3. Дать краткое объяснение
                        4. Отвечай на русском языке
                        
                        Формат ответа должен быть кратким и практичным.
                    "),
                    new ChatRequestUserMessage(prompt)
                },
                MaxTokens = 800,
                Temperature = 0.3f
            };

            var response = await _openAIClient.GetChatCompletionsAsync(chatOptions);
            var content = response.Value.Choices.First().Message.Content;

            // Парсим ответ, чтобы выделить код и объяснение
            var (suggestedCode, explanation) = ParseCodeSuggestion(content);
            var language = DetectProgrammingLanguage(code);
            var confidence = CalculateCodeConfidence(code, suggestedCode);

            return new CodeSuggestion(
                suggestedCode,
                explanation,
                language,
                confidence,
                new[] { "optimization", "code-review", "live-coding" }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при анализе кода");
            return new CodeSuggestion(
                code,
                "Произошла ошибка при анализе кода.",
                "text",
                0.0
            );
        }
    }

    public async Task<AIResponse> GetTechnologyTipsAsync(string technology, QuestionDifficulty level)
    {
        try
        {
            _logger.LogInformation("Получение советов по технологии: {Technology}, уровень: {Level}", technology, level);

            var prompt = $@"
                Дай краткие ключевые советы по технологии ""{technology}"" для уровня {GetLevelDescription(level)}.
                
                Включи:
                1. Основные концепции, которые должен знать разработчик этого уровня
                2. Распространенные вопросы на собеседованиях
                3. Практические советы для ответов
                
                Ответ должен быть кратким, структурированным и на русском языке.
            ";

            var chatOptions = new ChatCompletionsOptions
            {
                DeploymentName = _configuration["OpenAI:Model"] ?? "gpt-4",
                Messages =
                {
                    new ChatRequestSystemMessage("Ты эксперт по техническим собеседованиям и знаешь, какие вопросы задают по разным технологиям."),
                    new ChatRequestUserMessage(prompt)
                },
                MaxTokens = 600,
                Temperature = 0.5f
            };

            var response = await _openAIClient.GetChatCompletionsAsync(chatOptions);
            var aiResponseText = response.Value.Choices.First().Message.Content;

            return new AIResponse(
                aiResponseText,
                0.9, // Высокая уверенность для общих советов
                new[] { technology.ToLower(), level.ToString().ToLower(), "tips" },
                "technology-tips"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении советов по технологии");
            return new AIResponse(
                $"Не удалось получить советы по {technology}. Попробуйте еще раз.",
                0.0,
                Array.Empty<string>(),
                "error"
            );
        }
    }

    private string BuildInterviewPrompt(string question, InterviewSession context)
    {
        var technologies = string.Join(", ", context.Technologies);
        
        return $@"
            Контекст собеседования:
            - Компания: {context.Company}
            - Позиция: {context.Position}
            - Технологии: {technologies}
            - Тип собеседования: {context.Type}
            
            Вопрос: {question}
            
            Дай краткий и точный ответ, который поможет успешно ответить на этот вопрос.
        ";
    }

    private string BuildCodeAnalysisPrompt(string code, Screenshot? screenshot)
    {
        var prompt = $@"
            Проанализируй следующий код:
            
            ```
            {code}
            ```
            
            Найди возможные улучшения, ошибки или оптимизации.
            Предложи улучшенную версию кода с кратким объяснением изменений.
        ";

        if (screenshot != null)
        {
            prompt += "\n\nТакже доступен скриншот экрана с дополнительным контекстом.";
        }

        return prompt;
    }

    private (string code, string explanation) ParseCodeSuggestion(string response)
    {
        // Простой парсинг - ищем код в блоках ```
        var codeBlockStart = response.IndexOf("```");
        if (codeBlockStart == -1)
        {
            return ("", response);
        }

        var codeStart = response.IndexOf('\n', codeBlockStart) + 1;
        var codeEnd = response.IndexOf("```", codeStart);
        
        if (codeEnd == -1)
        {
            return (response.Substring(codeStart), "");
        }

        var code = response.Substring(codeStart, codeEnd - codeStart).Trim();
        var explanation = response.Substring(codeEnd + 3).Trim();

        return (code, explanation);
    }

    private string DetectProgrammingLanguage(string code)
    {
        if (code.Contains("class ") || code.Contains("public ") || code.Contains("private "))
            return "csharp";
        if (code.Contains("function ") || code.Contains("const ") || code.Contains("let "))
            return "javascript";
        if (code.Contains("def ") || code.Contains("import "))
            return "python";
        if (code.Contains("#include") || code.Contains("int main"))
            return "cpp";
        
        return "text";
    }

    private double CalculateConfidence(string question, string response)
    {
        // Простая эвристика для расчета уверенности
        if (string.IsNullOrEmpty(response)) return 0.0;
        if (response.Contains("не знаю") || response.Contains("не уверен")) return 0.3;
        if (response.Length > 50 && !response.Contains("ошибка")) return 0.8;
        return 0.6;
    }

    private double CalculateCodeConfidence(string originalCode, string suggestedCode)
    {
        if (string.IsNullOrEmpty(suggestedCode)) return 0.0;
        if (suggestedCode == originalCode) return 0.5;
        return 0.8;
    }

    private string[] ExtractKeywords(string text)
    {
        // Простое извлечение ключевых слов
        var commonTechWords = new[] { 
            "C#", ".NET", "ASP.NET", "Entity Framework", "LINQ", "async", "await",
            "JavaScript", "TypeScript", "React", "Angular", "Vue",
            "SQL", "NoSQL", "MongoDB", "Redis",
            "Docker", "Kubernetes", "Azure", "AWS",
            "SOLID", "DRY", "KISS", "YAGNI",
            "Git", "CI/CD", "DevOps"
        };

        return commonTechWords
            .Where(word => text.Contains(word, StringComparison.OrdinalIgnoreCase))
            .Take(5)
            .ToArray();
    }

    private string GetQuestionCategory(string question)
    {
        var lowerQuestion = question.ToLower();
        
        if (lowerQuestion.Contains("алгоритм") || lowerQuestion.Contains("структура данных"))
            return "algorithms";
        if (lowerQuestion.Contains("базa данных") || lowerQuestion.Contains("sql"))
            return "database";
        if (lowerQuestion.Contains("паттерн") || lowerQuestion.Contains("архитектур"))
            return "architecture";
        if (lowerQuestion.Contains("тест") || lowerQuestion.Contains("качество"))
            return "testing";
        
        return "general";
    }

    private string GetLevelDescription(QuestionDifficulty level)
    {
        return level switch
        {
            QuestionDifficulty.Junior => "начинающий разработчик (Junior)",
            QuestionDifficulty.Middle => "средний разработчик (Middle)",
            QuestionDifficulty.Senior => "старший разработчик (Senior)",
            QuestionDifficulty.Lead => "ведущий разработчик (Lead)",
            _ => "разработчик"
        };
    }
}
