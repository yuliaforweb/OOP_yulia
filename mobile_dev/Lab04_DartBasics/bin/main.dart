import 'package:lab04_dart_basics/models.dart';

/// Параметри: іменовані з типовим значенням і обов'язковий позиційний.
String line(String text, {String fill = '-', int width = 44}) {
  final pad = fill * ((width - text.length - 2) ~/ 2).clamp(1, width);
  return '$pad $text $pad';
}

/// Функція вищого порядку + замикання.
Function(int) makeCounter() {
  var total = 0;
  return (int x) {
    total += x;
    print('  накопичена сума: $total');
  };
}

int sumTo(int n) => n <= 0 ? 0 : n + sumTo(n - 1); // стрілкова нотація

void main() {
  print(line('1. Змінні та типи'));
  var city = 'Київ'; // тип виведено: String
  final year = DateTime(2026).year; // значення задається один раз у runtime
  const faculty = 'ІПЗ'; // константа часу компіляції
  int? maybe; // nullable
  print('місто=$city, рік=$year, факультет=$faculty');
  print('maybe=$maybe, maybe ?? 7 = ${maybe ?? 7}, довжина через ?. = ${city.length}');
  print('${city.runtimeType} ${year.runtimeType} ${3.5.runtimeType} ${true.runtimeType}');

  print(line('2. Колекції'));
  final list = <int>[88, 95, 72, 100, 64];
  final set = {...list, 95, 100}; // унікальні значення
  final map = {'Dart': 3, 'Flutter': 3, 'HTTP': 1};
  print('list=$list');
  print('set=$set (${set.length} унікальних)');
  print('map=$map');
  print('відфільтровано >=80: ${list.where((m) => m >= 80).toList()}');
  print('подвоєно: ${list.map((m) => m * 2).toList()}');
  print('сума: ${list.fold<int>(0, (a, b) => a + b)}');
  map.forEach((k, v) => print('  $k -> $v'));

  print(line('3. Функції'));
  print(line('привіт', fill: '*', width: 20));
  final add = makeCounter();
  add(5);
  add(10);
  print('sumTo(10) = ${sumTo(10)}');

  print(line('4. Класи та наслідування'));
  final yulia = Student('Кобзева Юлія', 'аІк-43',
      email: 'student@example.com', marks: [95, 88, 100]);
  final petro = Student('Петренко Петро', 'аІк-43');
  final teacher = Teacher('Клименко О.А.', 'Мобільна розробка');
  for (final p in <Person>[yulia, petro, teacher]) {
    print('${p.name} — ${p.role()}, контакт: ${p.contact}');
  }
  yulia.log();
  petro.log();
  print('рівень: ${yulia.level.name}, середній (кома): ${yulia.average.grade}');

  print(line('5. Винятки'));
  try {
    petro.addMark(250);
  } on RangeError catch (e) {
    print('Помилка: ${e.message}');
  } finally {
    print('перевірку завершено');
  }
  petro.addMark(77);
  petro.log();
}
