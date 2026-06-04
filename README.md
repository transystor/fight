# FightingGame

Стартовый каркас проекта под браузерный/десктопный файтинг.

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
