# Мобільна розробка — практичні роботи 3–8

Код практичних робіт з курсу «Мобільна розробка» (Dart / Flutter). Кожна робота лежить у власній папці зі своїм `README.md` (запуск, структура, де в коді ключові механізми) і каталогом `docs/` зі скриншотами станів.

| Папка | Практична робота | Короткий опис |
|---|---|---|
| [`Lab03_HelloWorld/`](Lab03_HelloWorld) | ПР 3 | Перший застосунок Flutter «Привіт, світе» з лічильником (`StatefulWidget`, `setState`) |
| [`Lab04_DartBasics/`](Lab04_DartBasics) | ПР 4 | Основи Dart: типи, колекції, функції, класи, `mixin`, винятки (консольна програма) |
| [`Lab05_Widgets/`](Lab05_Widgets) | ПР 5 | Віджети: «Планувальник навчання» — списки, форми з валідацією, діалоги |
| [`Lab06_StateManagement/`](Lab06_StateManagement) | ПР 6 | Керування станом: «Облік витрат» на `ChangeNotifier` + `InheritedNotifier` |
| [`Lab07_Navigation/`](Lab07_Navigation) | ПР 7 | Навігація: «Домашня бібліотека», іменовані маршрути, `PopScope`, `Drawer` |
| [`Lab08_Async/`](Lab08_Async) | ПР 8 | Асинхронність і HTTP: «Афіша подій», `Future.wait`, тайм-аут, `StreamBuilder` |

## Середовище

Flutter 3.50 / Dart 3.14 (stable), цільова платформа — web. Кожна робота перевірена `flutter analyze`, `flutter test` і збіркою `flutter build web` (Lab04 — `dart analyze`, `dart run`).

## Загальний запуск

```bash
cd Lab0N_*          # потрібна папка
flutter pub get
flutter run -d chrome
```
