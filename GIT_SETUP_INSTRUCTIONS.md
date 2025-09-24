# 🚀 Инструкция по загрузке в Git

## Шаг 1: Инициализация локального репозитория

Запустите скрипт для настройки Git:
```bash
git-setup.bat
```

Или выполните команды вручную:
```bash
# Инициализация репозитория
git init

# Настройка пользователя (если не настроено)
git config user.name "Your Name"
git config user.email "your.email@example.com"

# Добавление всех файлов
git add .

# Первый коммит
git commit -m "Initial commit: Interview Assistant project"
```

## Шаг 2: Создание репозитория на GitHub

### Вариант A: Через веб-интерфейс GitHub
1. Откройте [GitHub](https://github.com)
2. Нажмите кнопку **"New"** для создания нового репозитория
3. Укажите название: `InterviewAssistant`
4. Добавьте описание: `Windows application for interview assistance with AI-powered features`
5. Выберите **Public** или **Private**
6. **НЕ** добавляйте README, .gitignore или LICENSE (они уже есть в проекте)
7. Нажмите **"Create repository"**

### Вариант B: Через GitHub CLI (если установлено)
```bash
gh repo create InterviewAssistant --description "Windows application for interview assistance with AI-powered features" --public
```

## Шаг 3: Подключение к удаленному репозиторию

```bash
# Добавление удаленного репозитория
git remote add origin https://github.com/ВАШЕ_ИМЯ_ПОЛЬЗОВАТЕЛЯ/InterviewAssistant.git

# Переименование ветки в main (современный стандарт)
git branch -M main

# Загрузка в удаленный репозиторий
git push -u origin main
```

## Шаг 4: Проверка загрузки

После выполнения команд проверьте:
- Откройте ваш репозиторий на GitHub
- Убедитесь, что все файлы загружены
- Проверьте отображение README.md

## 🔑 Настройка SSH (рекомендуется)

Для более безопасной работы с Git настройте SSH ключи:

```bash
# Генерация SSH ключа
ssh-keygen -t ed25519 -C "your.email@example.com"

# Добавление ключа в ssh-agent
ssh-add ~/.ssh/id_ed25519

# Показать публичный ключ для копирования
cat ~/.ssh/id_ed25519.pub
```

Скопируйте вывод команды и добавьте в GitHub:
1. GitHub → Settings → SSH and GPG keys → New SSH key
2. Вставьте скопированный ключ

Затем используйте SSH URL:
```bash
git remote set-url origin git@github.com:ВАШЕ_ИМЯ_ПОЛЬЗОВАТЕЛЯ/InterviewAssistant.git
```

## 📝 Дальнейшая работа с Git

### Основные команды для разработки:
```bash
# Проверка статуса
git status

# Добавление изменений
git add .
# или конкретные файлы
git add src/InterviewAssistant.Domain/Entities/NewEntity.cs

# Создание коммита
git commit -m "Add new feature: voice recognition improvements"

# Загрузка изменений
git push

# Получение изменений (если работаете в команде)
git pull
```

### Работа с ветками:
```bash
# Создание новой ветки для фичи
git checkout -b feature/audio-enhancements

# Переключение между ветками
git checkout main
git checkout feature/audio-enhancements

# Слияние ветки
git checkout main
git merge feature/audio-enhancements

# Удаление ветки после слияния
git branch -d feature/audio-enhancements
```

## 🏷️ Теги и релизы

Для версионирования используйте теги:
```bash
# Создание тега для релиза
git tag -a v1.0.0 -m "Release version 1.0.0"

# Загрузка тегов
git push --tags
```

## 🔒 Безопасность

**⚠️ ВАЖНО**: Никогда не коммитьте:
- API ключи в `appsettings.json`
- Пароли и секреты
- Личные данные

Файлы, которые должны быть исключены (уже в .gitignore):
- `appsettings.json` (с реальными ключами)
- `Logs/` папка
- `TempData/` папка
- Скриншоты и аудиозаписи

## 📊 GitHub Actions (опционально)

Для автоматизации CI/CD создайте `.github/workflows/build.yml`:
```yaml
name: Build and Test

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: windows-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
        
    - name: Restore dependencies
      run: dotnet restore
      
    - name: Build
      run: dotnet build --no-restore
      
    - name: Test
      run: dotnet test --no-build --verbosity normal
```

## 🤝 Совместная работа

Если планируете работать в команде:
1. Настройте branch protection rules
2. Используйте Pull Requests для review кода
3. Настройте GitHub Issues для трекинга задач
4. Создайте CONTRIBUTING.md с правилами

---

**Готово!** Ваш проект теперь в Git и готов к совместной разработке! 🎉
