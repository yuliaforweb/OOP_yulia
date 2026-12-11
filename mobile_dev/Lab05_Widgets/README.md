# Lab05 — Віджети і компоненти у Flutter

**Практична робота 5.** Тема застосунку: «Планувальник навчання» — список завдань із фільтрами, формою додавання та відмітками виконання.

## Що робить застосунок

Дві статистичні плитки (виконано / залишилось годин), ряд фільтрів `ChoiceChip` за предметом, список завдань (`CheckboxListTile`, видалення свайпом), кнопка «Нове завдання» відкриває діалог із формою: текстове поле з валідацією, випадний список предметів, `Slider` годин, перемикач «Терміново». Параметр URL `?demo=` задає стан для знімків.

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
| `lib/main.dart` | увесь застосунок: `StudyApp`, `PlannerPage`, `NewTaskDialog`, моделі `Subject`/`StudyTask` |
| `test/widget_test.dart` | віджет-тест |

## Де в коді

- Кореневий `StatelessWidget` `StudyApp` — `lib/main.dart:7`.
- `enum Subject` та `extension SubjectInfo` з `switch`-виразами — `lib/main.dart:21-36`.
- `StatefulWidget` `PlannerPage` і стан — `lib/main.dart:47`, `lib/main.dart:53`.
- Діалог `showDialog<StudyTask>` і додавання результату — `lib/main.dart:74-79`.
- Фільтри `ChoiceChip` — `lib/main.dart:110-123`.
- `ListView.builder` і `Dismissible` (видалення свайпом) — `lib/main.dart:132-139`; `CheckboxListTile` — `lib/main.dart:144`.
- `FloatingActionButton.extended` — `lib/main.dart:162`.
- Форма: `NewTaskDialog`, `validator` — `lib/main.dart:195`, `lib/main.dart:245`; `Slider` — `lib/main.dart:265`; `SwitchListTile` — `lib/main.dart:274`.

## Скриншоти станів (`docs/`)

| Файл | Що на знімку |
|---|---|
| `docs/pr05_fig1_main.png` | головний екран: плитки 1/5 та 9.0 год, фільтри, 5 завдань, кнопка «Нове завдання» |
| `docs/pr05_fig2_dialog.png` | діалог «Нове завдання»: поле, випадний список, `Slider` 3.0 год, перемикач «Терміново» |
| `docs/pr05_fig3_validation.png` | введено «ab» — повідомлення валідатора «Не менше 3 символів» |
| `docs/pr05_fig4_filter.png` | фільтр «Мобільна розробка»: 2 картки |
| `docs/pr05_fig5_done.png` | позначено виконаним перше завдання: 2/5, залишилось 7.0 год, закреслений текст |
