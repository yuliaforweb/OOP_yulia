# Lab03 — Hello World у Flutter

**Практична робота 3.** Тема застосунку: перший застосунок Flutter «Привіт, світе» з лічильником натискань.

## Що робить застосунок

Екран із заголовком «Hello Flutter», карткою з даними студентки, лічильником натискань і кнопкою `+` (FloatingActionButton). Текст підказки змінюється залежно від значення лічильника; є кнопка скидання. Параметр URL `?count=N` задає початкове значення лічильника (для знімків станів).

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
| `lib/main.dart` | точка входу, `HelloApp` (кореневий віджет), `HomePage` (екран із станом) |
| `test/widget_test.dart` | віджет-тест лічильника |

## Де в коді

- Точка входу `main()` та читання `?count=` — `lib/main.dart:5-8`.
- Кореневий `StatelessWidget` `HelloApp` (MaterialApp, Material 3) — `lib/main.dart:10`.
- `StatefulWidget` `HomePage` і його `State` — `lib/main.dart:28`, `lib/main.dart:36`.
- Зміна стану через `setState`: `_increment` і `_reset` — `lib/main.dart:39-40`.
- Текст підказки залежно від лічильника (`_greeting`) — `lib/main.dart:42-46`.
- `FloatingActionButton` — `lib/main.dart:97`.

## Скриншоти станів (`docs/`)

| Файл | Що на знімку |
|---|---|
| `docs/pr03_fig3_start.png` | початковий стан: Hello Flutter, картка студентки, лічильник 0, підказка, кнопка `+` |
| `docs/pr03_fig4_after_taps.png` | після 7 натискань на `+`: лічильник 7, текст «Вітаю, вже 7 натискань!» |
