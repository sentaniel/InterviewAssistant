# CLAUDE.md

Этот файл содержит руководство для Claude Code (claude.ai/code) при работе с кодом в данном репозитории.

## Обзор проекта

Interview Assistant - это десктопное приложение для Windows, построенное по принципам **Clean Architecture** с использованием **.NET 8** и **WinUI 3**. Приложение помогает разработчикам при подготовке к собеседованиям, предоставляя возможности захвата аудио, преобразования речи в текст, помощи ИИ и анализа экрана.

**ВАЖНО**
Используй агента dotnet-techlead по умолчанию. Перед началом правок кода опиши сначала план и после подверждения плана уже выполняй.

## Архитектура

Проект следует принципам Clean Architecture с четырьмя отдельными слоями:

### Зависимости слоев
```
Presentation (WinUI 3) → Application (CQRS/Services) → Domain (Business Logic)
                                ↓
                      Infrastructure (External APIs)
```

### Структура слоев
- **Domain** (`src/InterviewAssistant.Domain/`): Чистая бизнес-логика, без внешних зависимостей
- **Application** (`src/InterviewAssistant.Application/`): Использует MediatR, FluentValidation, зависит от Domain
- **Infrastructure** (`src/InterviewAssistant.Infrastructure/`): Внешние сервисы (Azure Speech, OpenAI, NAudio, EF Core), зависит от Domain и Application
- **Presentation** (`src/InterviewAssistant.Presentation/`): WinUI 3 приложение, зависит от всех слоев

## Основные команды разработки

### Сборка и запуск
```bash
# Собрать все решение
dotnet build

# Собрать конкретный проект
dotnet build src/InterviewAssistant.Presentation

# Запустить приложение
dotnet run --project src/InterviewAssistant.Presentation

# Сборка для релиза
dotnet build -c Release

# Очистить решение
dotnet clean
```

### Тестирование
```bash
# Запустить все тесты
dotnet test

# Запустить тесты с покрытием кода
dotnet test --collect:"XPlat Code Coverage"

# Запустить конкретный проект тестов
dotnet test tests/InterviewAssistant.Domain.Tests

# Запустить тесты с результатами в указанной директории
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults/
```

### Управление пакетами
```bash
# Восстановить пакеты
dotnet restore

# Добавить пакет к конкретному проекту
dotnet add src/InterviewAssistant.Application package [ИмяПакета]

# Обновить пакеты
dotnet list package --outdated
```

## Ключевые технологии и зависимости

### Основной фреймворк
- **.NET 8** с целевым фреймворком Windows 10.0.19041.0
- **WinUI 3** для современного Windows UI
- Паттерн **Clean Architecture**

### Слой Application
- **MediatR 12.4.1** - реализация паттерна CQRS
- **FluentValidation 11.10.0** - валидация входных данных
- **Microsoft.Extensions.DependencyInjection** - внедрение зависимостей

### Слой Infrastructure
- **Azure.AI.OpenAI 2.1.0** - интеграция с ИИ помощником
- **Microsoft.CognitiveServices.Speech 1.40.0** - преобразование речи в текст
- **NAudio 2.2.1** - захват и обработка аудио
- **Microsoft.EntityFrameworkCore.Sqlite 8.0.10** - сохранение данных
- **System.Drawing.Common 8.0.10** - захват экрана

### Слой Presentation
- **Microsoft.WindowsAppSDK 1.6.240923002** - среда выполнения WinUI 3
- **CommunityToolkit.Mvvm 8.3.2** - поддержка паттерна MVVM
- **Serilog** - структурированное логирование

## Конфигурация

### Необходимые API ключи
Приложение требует конфигурации в `src/InterviewAssistant.Presentation/appsettings.json`:
- Ключ подписки Azure Speech Services и регион
- API ключ OpenAI

### Структура настроек
- **Azure.Speech**: Конфигурация преобразования речи в текст
- **OpenAI**: Конфигурация ИИ модели (по умолчанию GPT-4)
- **Application**: Специфичные настройки приложения включая аудио, захват экрана и настройки ИИ
- **Security**: Шифрование данных и управление сессиями
- **UI**: Тема и настройки интерфейса

## Руководящие принципы разработки

### Паттерны структуры проекта
- Каждый слой имеет собственную структуру папок в соответствии с принципами Clean Architecture
- **Entities** и **ValueObjects** принадлежат Domain
- **Commands/Queries** (CQRS) принадлежат Application
- Реализации **Services** располагаются в Infrastructure
- **Views/ViewModels** принадлежат Presentation

### Ключевые архитектурные правила
- Слой Domain не имеет внешних зависимостей
- Слой Application зависит только от Domain
- Infrastructure реализует интерфейсы, определенные в Application/Domain
- Слой Presentation оркестрирует все слои через внедрение зависимостей

### Структура тестирования
- Unit тесты отражают исходную структуру: `tests/[ИмяПроекта].Tests/`
- Три проекта тестов, соответствующих слоям Domain, Application и Infrastructure
- Проект UI тестов в настоящее время не существует

### Конфигурация сборки
- Решение поддерживает несколько платформ: x86, x64, ARM64
- Проект Presentation настроен как WinExe с включенным MSIX packaging
- Все проекты нацелены на .NET 8 с включенными nullable reference types

## Платформо-специфичные заметки

### Требования Windows
- Windows 10 версии 1903 или выше
- .NET 8 SDK необходим для разработки
- Рекомендуется Visual Studio 2022 с workload WinUI 3

### Зависимости внешних сервисов
- Требуется интернет-соединение для Azure Speech Services и OpenAI API
- Локальная база данных SQLite для сохранения данных
- Захват аудио требует соответствующих разрешений Windows