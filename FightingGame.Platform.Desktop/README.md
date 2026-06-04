# FightingGame.Platform.Desktop

Реальный desktop host для проекта игры.

Сейчас он уже не использует console-заглушку, а поднимает настоящее окно через `kruGL`:

- создаёт окно
- поднимает OpenGL context
- запускает render loop
- вызывает базовый simulation tick
- очищает экран каждый кадр
