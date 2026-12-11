# Lab08 — Асинхронність та HTTP у Flutter

**Практична робота 8.** Тема застосунку: «Афіша подій» — завантаження даних із HTTP API, паралельні запити, тайм-аут, обробка помилок, потік (`Stream`).

## Що робить застосунок

Дві HTTP-запити виконуються паралельно (`/api/events` та `/api/stats`), після чого показується смуга «Подій: N · вільних місць: M» і картки подій із живим зворотним відліком (`Stream.periodic` + `StreamBuilder`). Кнопка «Зареєструватися» виконує `POST`. Екран має стани: завантаження, дані, порожньо, помилка (з кнопкою «Повторити»), тайм-аут (3 с).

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

### Локальний сервер (`tools/server.py`)

Застосунок звертається до API того ж походження, з якого відкрито сторінку. Для запуску потрібен Python 3 (лише стандартна бібліотека):

```bash
flutter build web
python3 tools/server.py 8080 build/web
```

Відкрийте `http://127.0.0.1:8080/`. Сервер роздає `build/web` і відповідає на `/api/events`, `/api/stats`, `POST /api/events/<id>/register`.

Параметри URL для перевірки станів:

| Параметр | Дія |
|---|---|
| `?mode=ok` | звичайна відповідь (за замовчуванням) |
| `?mode=hang` | сервер відповідає через 20 с (довге завантаження) |
| `?mode=timeout` | відповідь через 6 с — спрацьовує тайм-аут 3 с |
| `?mode=error` | HTTP 500 |
| `?mode=empty` | порожній список подій |
| `?mode=regfail` | реєстрація повертає 409 «місць немає» |
| `?demo=register` / `?demo=regfail` | автоматична реєстрація на першу подію |

Приклад: `http://127.0.0.1:8080/?mode=timeout`. Зупинити сервер — `Ctrl+C`. Запит до API працює лише зі сторінки, яку роздає `tools/server.py`, тому `flutter run -d chrome` для цієї роботи не підходить: використовуйте збірку вище.

## Структура `lib/`

| Файл | Призначення |
|---|---|
| `lib/main.dart` | точка входу, читання параметрів `?mode=` і `?demo=` |
| `lib/services/api.dart` | клієнт `EventsApi` (`package:http`), `ApiException`, тайм-аут, `Future.wait` |
| `lib/screens/events_screen.dart` | екран `EventsScreen`, `enum LoadState`, обробка станів, `StreamBuilder` |
| `lib/models/event.dart` | моделі `CampusEvent` та `Stats` з `fromJson` |
| `tools/server.py` | навчальний локальний сервер статики та JSON API |
| `test/widget_test.dart` | 3 тести з `MockClient`: розбір JSON, 500 -> `ApiException`, тайм-аут |

## Де в коді

- **Паралельні запити `Future.wait`** — `lib/services/api.dart:51-54` (`loadAll()`: `events()` і `stats()` одночасно, результат — record `(List<CampusEvent>, Stats)`).
- **Тайм-аут** — константа `timeout = Duration(seconds: 3)` у `lib/services/api.dart:26`; застосування `.timeout(timeout)` — `lib/services/api.dart:40`, `:46`, `:57`; обробка `on TimeoutException` — `lib/screens/events_screen.dart:46` (стан `LoadState.timeout`) і `:64` (реєстрація).
- **Власний виняток** `ApiException` (HTTP-статус >= 400) — оголошення `lib/services/api.dart:8`, генерація в `_json` `lib/services/api.dart:31-35`, обробка `lib/screens/events_screen.dart:48` і `:62`.
- **Обробка станів** — `enum LoadState { loading, data, empty, error, timeout }` — `lib/screens/events_screen.dart:8`; метод `_load()` з `try/on/catch` — `lib/screens/events_screen.dart:35-53`; відображення стану через `switch` — `lib/screens/events_screen.dart:85-100`; `finally` для розблокування кнопки реєстрації — `lib/screens/events_screen.dart:66-67`.
- **Перевірка `mounted`** перед `setState`/`ScaffoldMessenger` після `await` — `lib/screens/events_screen.dart:41`, `:47`, `:49`, `:51`, `:67`, `:69`.
- **Потік** — `Stream<DateTime>.periodic` (`_clock`) — `lib/screens/events_screen.dart:25-26`; підписка через `StreamBuilder` — `lib/screens/events_screen.dart:113`.
- **Звільнення ресурсів (`dispose()`)** — явного `dispose()` у цьому застосунку немає: ані контролерів, ані власних підписок не створюється. Потік `_clock` споживає `StreamBuilder`, який сам скасовує підписку у власному `dispose()` при видаленні з дерева; а `mounted` (див. вище) захищає від `setState` після закриття екрана.
- **Розбір JSON** — `lib/models/event.dart` (`CampusEvent.fromJson`, `Stats.fromJson`).

## Скриншоти станів (`docs/`)

| Файл | Що на знімку |
|---|---|
| `docs/pr08_fig1_loading.png` | стан завантаження: індикатор і «Завантаження подій…» (`?mode=hang`) |
| `docs/pr08_fig2_data.png` | дані після `Future.wait`: «Подій: 3 · вільних місць: 210», 3 картки з відліком |
| `docs/pr08_fig3_registered.png` | після `POST`: чіп «Зареєстровано» і SnackBar |
| `docs/pr08_fig4_regfail.png` | HTTP 409: SnackBar «Не вдалося зареєструватись: місць немає» |
| `docs/pr08_fig5_error.png` | HTTP 500: повідомлення про помилку і кнопка «Повторити» |
| `docs/pr08_fig6_timeout.png` | тайм-аут: «Сервер не відповів за 3 с» |
| `docs/pr08_fig7_empty.png` | порожній список: «Подій поки немає» |
| `docs/pr08_fig8_click_register.png` | реальний клік по «Зареєструватися»: «Зареєстровано» і SnackBar |
