# Lab07_AsyncLab: Асинхронність і потоки

Порівняння способів фонової роботи: async/await з Task.Run і Progress<T>, Thread з Invoke, BackgroundWorker; прогрес, скасування, демонстрація міжпотокового доступу.

Проєкт тематично відповідає практичній роботі 7 («Асинхронність та багатопотоковість у Windows Forms»).

## Середовище

.NET 8, Windows Forms.

## Збірка

```
dotnet build -c Release
```

Запуск — `dotnet run` на Windows (застосунок графічний).

## Ключові місця в коді

- запуск async/await + Task.Run — `MainForm.cs`, рядок 150
- запуск роботи — `MainForm.cs`, рядок 137
- потокове виконання (Invoke) — `MainForm.cs`, рядок 95
- BackgroundWorker — `MainForm.cs`, рядок 200
- скасування — `MainForm.cs`, рядок 212
- доступ з іншого потоку — `MainForm.cs`, рядок 221
