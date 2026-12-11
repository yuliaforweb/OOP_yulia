# Lab04 — Основи мови Dart

**Практична робота 4.** Тема застосунку: консольна програма на Dart — облік оцінок студентів (змінні й типи, колекції, функції, класи, винятки).

## Що робить програма

`bin/main.dart` послідовно виводить п'ять розділів: змінні та типи (у т. ч. nullable), колекції (`List`, `Set`, `Map`), функції (іменовані параметри, замикання, стрілкова нотація), класи й наслідування (`abstract`, `mixin`, `extension`), обробка винятків. Приклад виводу — у `docs/run_output.txt`.

## Середовище

Dart 3.14 (stable). Перевірено командами `dart run` і `dart analyze`. Тестів у цій роботі немає.

## Як запустити

```bash
dart pub get
dart run bin/main.dart
dart analyze
```

## Структура

| Файл | Призначення |
|---|---|
| `bin/main.dart` | точка входу, п'ять демонстраційних розділів |
| `lib/models.dart` | моделі предметної області: `Person`, `Student`, `Teacher`, `Loggable`, `Level` |
| `pubspec.yaml` | пакет `lab04_dart_basics`, `sdk: ^3.0.0` |

## Де в коді

- Змінні, `final`/`const`, nullable `int?`, оператор `??` — `bin/main.dart:22-27`.
- Колекції `List`/`Set`/`Map`, `where`/`map`/`fold` — `bin/main.dart:31-40`.
- Іменовані параметри з типовими значеннями — `bin/main.dart:4`; замикання — `bin/main.dart:10-16`; стрілкова нотація — `bin/main.dart:18`.
- `enum Level` — `lib/models.dart:3`; `mixin Loggable` — `lib/models.dart:6`.
- Абстрактний клас `Person` з nullable-полем `email` — `lib/models.dart:12-20`.
- Наслідування `Student extends Person with Loggable` — `lib/models.dart:22`; `switch`-вираз для `level` — `lib/models.dart:33`.
- Виняток `RangeError` у `addMark` — `lib/models.dart:41-43`; обробка `try/on/finally` — `bin/main.dart:62-68`.
- `extension Pretty on double` — `lib/models.dart:62`.

## Приклад виводу (`docs/`)

`docs/run_output.txt` — текстовий вивід `dart run bin/main.dart` (п'ять розділів, див. вище).
