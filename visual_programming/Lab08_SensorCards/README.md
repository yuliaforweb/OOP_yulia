# Lab08_SensorCards: Картки датчиків

Власні компоненти: картка показника (UserControl), міні-графік (Control з OnPaint), поле числового введення; зберігання вимірювань у SQLite.

Проєкт тематично відповідає практичній роботі 8 («Розробка власних компонентів та бази даних у Windows Forms»).

## Середовище

.NET 8, Windows Forms.

## Збірка

```
dotnet build -c Release
```

Запуск — `dotnet run` на Windows (застосунок графічний).

## Дані та формати

Вимірювання зберігаються в SQLite (пакет `Microsoft.Data.Sqlite`).

## Ключові місця в коді

- складений компонент UserControl — `MetricCard.cs`, рядок 8
- подія тривоги — `MetricCard.cs`, рядок 64
- власний елемент з OnPaint — `TrendStrip.cs`, рядок 26
- поле лише для чисел — `NumberBox.cs`, рядок 6
- робота з SQLite — `ReadingsDb.cs`, рядок 8
- вставка вимірювання — `ReadingsDb.cs`, рядок 22
