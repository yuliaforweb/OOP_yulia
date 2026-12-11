# Lab06 — Керування станом у Flutter

**Практична робота 6.** Тема застосунку: «Облік витрат» зі спільним станом (`ChangeNotifier` + `InheritedNotifier`, без сторонніх пакетів).

## Що робить застосунок

Список витрат із фільтрацією за категорією, загальною сумою, бюджетом і банером перевищення бюджету; видалення з можливістю «Повернути» (SnackBar), діалог додавання витрати, вкладка «Статистика» (смуги по категоріях) на тих самих спільних даних. Параметр URL `?demo=` задає стан для знімків.

## Середовище

Flutter 3.50 / Dart 3.14 (stable). Перевірено збіркою `flutter build web` і тестами `flutter test`; цільова платформа — web (Chrome).

## Як запустити

```bash
flutter pub get
flutter run -d chrome        # запуск у браузері
flutter build web            # збірка у build/web
flutter test                 # тести
flutter analyze              # статичний аналіз
```

## Структура `lib/`

| Файл | Призначення |
|---|---|
| `lib/main.dart` | `ExpenseStore`, `StoreScope`, екрани `ListPage`, `StatsPage`, `ExpenseTile` |
| `test/widget_test.dart` | юніт-тест стору |

## Де в коді

- Сховище стану `ExpenseStore extends ChangeNotifier` — `lib/main.dart:39`; методи, що викликають `notifyListeners()`: `setFilter`, `setBudget`, `add`, `remove`, `undoRemove` — `lib/main.dart:67-98`.
- Доступ до стору з дерева віджетів: `StoreScope extends InheritedNotifier<ExpenseStore>` — `lib/main.dart:101`; підключення в `main()` — `lib/main.dart:7`.
- Обчислювані властивості (`total`, `visible`, `overBudget`) — `lib/main.dart:56-63`.
- Локальний (ephemeral) стан — розгортання картки: `ExpenseTile`/`_ExpenseTileState` з `setState` — `lib/main.dart:302-321`.
- Діалог із власним станом через `StatefulBuilder` — `lib/main.dart:195-197`.
- Банер перевищення бюджету `MaterialBanner` — `lib/main.dart:241`; відміна видалення `SnackBarAction` — `lib/main.dart:151-153`.
- `Dismissible` для видалення — `lib/main.dart:287`; `NavigationBar` — `lib/main.dart:174`.

## Скриншоти станів (`docs/`)

| Файл | Що на знімку |
|---|---|
| `docs/pr06_fig1_list.png` | список із 7 витрат, сума 1160 грн, фільтр-чіпи, `NavigationBar` |
| `docs/pr06_fig2_filter_food.png` | фільтр «Їжа»: 2 записи, «Сума: 145 грн» |
| `docs/pr06_fig3_stats.png` | вкладка «Статистика»: бюджет 1500, витрачено 1160 (77 %), смуги по категоріях |
| `docs/pr06_fig4_budget.png` | бюджет 900: банер «Перевищено бюджет 900 грн на 260 грн» |
| `docs/pr06_fig5_undo.png` | після видалення «Кіно»: 6 записів, SnackBar «Повернути» |
| `docs/pr06_fig6_added.png` | додано витрату «Квиток на концерт» 350: 8 записів, банер перевищення |
| `docs/pr06_fig7_add_dialog.png` | діалог «Нова витрата»: поля та вибір категорії |
