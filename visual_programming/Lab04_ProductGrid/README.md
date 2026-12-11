# Lab04_ProductGrid: Облік книг у DataGridView

Таблиця книг на DataGridView з прив'язкою до об'єктів: текстові, випадні, логічні та кнопкові стовпці, перевірка введення, фільтр, експорт у CSV і JSON.

Проєкт тематично відповідає практичній роботі 4 («Табличні дані та DataGridView у Windows Forms»).

## Середовище

.NET 8, Windows Forms.

## Збірка

```
dotnet build -c Release
```

Запуск — `dotnet run` на Windows (застосунок графічний).

## Ключові місця в коді

- модель з INotifyPropertyChanged — `BookItem.cs`, рядок 7
- стовпці таблиці — `MainForm.cs`, рядок 73
- перевірка клітинок — `MainForm.cs`, рядок 129
- кнопка в клітинці — `MainForm.cs`, рядок 155
- фільтр — `MainForm.cs`, рядок 186
- експорт CSV — `MainForm.cs`, рядок 197
- експорт JSON — `MainForm.cs`, рядок 207
