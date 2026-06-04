# FightingGame

Стартовый каркас проекта под браузерный/десктопный файтинг.

## kruGL dependency

По умолчанию `FightingGame.Platform.Desktop` ожидает `kruGL` как NuGet packages.

Для этого нужен `nuget.config` с GitHub Packages feed. Пример лежит здесь:

```text
nuget.config.example
```

Пакеты:
- `kruGL.OpenGL`
- `kruGL.Platform`
- `kruGL.Platform.Glfw`

Текущая ожидаемая версия:

```text
0.1.0-alpha.1
```

Если нужно собираться напрямую от локального checkout `kruGL`, можно включить флаг:

```bash
dotnet build FightingGame.sln -p:UseLocalKruGL=true
```

## Этап 1

Сейчас в репозитории есть:

- `FightingGame.Core` — базовая simulation abstraction и fixed tick
- `FightingGame.Graphics` — минимальные render abstractions
- `FightingGame.Content` — заготовка под игровые данные
- `FightingGame.Game` — bootstrap simulation
- `FightingGame.Platform.Desktop` — very simple desktop host

## Запуск

```bash
dotnet run --project FightingGame.Platform.Desktop
```
