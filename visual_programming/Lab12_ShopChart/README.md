# Lab12_ShopChart: БД, TabControl і діаграма Chart

База даних SQLite з вкладками (TabControl): запити за категорією, ціною, шаблоном LIKE, генерація даних, діаграми Chart (стовпчикова, кругова, середня ціна).

Проєкт тематично відповідає практичній роботі 12 («Робота з базою даних, TabControl та діаграми Chart у Windows Forms»).

## Середовище

.NET 8, Windows Forms.

## Збірка

```
dotnet build -c Release
```

Запуск — `dotnet run` на Windows (застосунок графічний).

## Дані та формати

Для зберігання даних використано SQLite (пакет `Microsoft.Data.Sqlite`); діаграми — `System.Windows.Forms.DataVisualization.Charting`.

## Ключові місця в коді

- вкладки TabControl — `MainForm.cs`, рядок 82
- побудова діаграми Chart — `MainForm.cs`, рядок 167
- запит за категорією — `MainForm.cs`, рядок 140
- запит LIKE — `MainForm.cs`, рядок 152
- генератор даних — `Generator.cs`, рядок 14
- доступ до БД — `ShopDb.cs`, рядок 9
