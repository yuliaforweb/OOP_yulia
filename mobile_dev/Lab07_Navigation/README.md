# Lab07 — Навігація у Flutter

**Практична робота 7.** Тема застосунку: «Домашня бібліотека» — кілька екранів, іменовані маршрути, передача й повернення даних.

## Що робить застосунок

Головний екран зі списком книг, `Drawer` і `NavigationBar` (Книги / Обране); екран деталей книги, екран оцінки зі `Slider`, що повертає значення, діалог підтвердження при виході з незбереженими змінами, екран «Про застосунок» та сторінка «Помилка 404» для невідомого маршруту. Параметр URL `?demo=` задає стан для знімків.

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
| `lib/main.dart` | `LibraryApp` з маршрутами, екрани `HomePage`, `DetailsPage`, `EditPage`, `AboutPage`, `NotFoundPage`, моделі `Book`, `BookArgs` |
| `test/widget_test.dart` | віджет-тест |

## Де в коді

- Маршрутизація `onGenerateRoute` (`_route`, у т. ч. 404 для невідомих шляхів) — `lib/main.dart:37-52`, підключення — `lib/main.dart:59`.
- Типізовані аргументи `BookArgs` — `lib/main.dart:26`; передача `pushNamed('/book', arguments: BookArgs(...))` — `lib/main.dart:155`.
- Результат екрана: `await Navigator.pushNamed<Object?>('/edit')` і `pop` зі значенням — `lib/main.dart:208-211`.
- Захист від втрати змін: `PopScope` і діалог `_confirm` — `lib/main.dart:243-259`.
- `Drawer` — `lib/main.dart:112`; `NavigationBar` — `lib/main.dart:160`.
- `popUntil` — `lib/main.dart:304`; `pushNamedAndRemoveUntil` — `lib/main.dart:325`.

## Скриншоти станів (`docs/`)

| Файл | Що на знімку |
|---|---|
| `docs/pr07_fig1_home.png` | «Домашня бібліотека»: Drawer-гамбургер, 5 книг, `NavigationBar` |
| `docs/pr07_fig2_details.png` | екран деталей «Чистий код» (аргументи маршруту) |
| `docs/pr07_fig3_edit.png` | екран оцінки: `Slider` 4.5, «Є незбережені зміни» |
| `docs/pr07_fig4_unsaved.png` | діалог `PopScope` «Вийти без збереження оцінки?» |
| `docs/pr07_fig5_saved.png` | повернення зі значенням: оцінка 4.5 та SnackBar «Оцінку збережено» |
| `docs/pr07_fig6_drawer.png` | відкритий Drawer |
| `docs/pr07_fig7_about.png` | екран «Про застосунок»: назва маршруту, кнопка `popUntil` |
| `docs/pr07_fig8_notfound.png` | невідомий маршрут `/shelf/42`: «Помилка 404», кнопка «На головну» |
| `docs/pr07_fig9_favorites.png` | вкладка «Обране» (2 книги) |
| `docs/pr07_fig10_click_book.png` | після кліку по рядку «Кобзар» відкрився екран деталей |
