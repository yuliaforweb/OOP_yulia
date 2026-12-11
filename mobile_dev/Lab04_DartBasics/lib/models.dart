/// Моделі предметної області «Облік оцінок».

enum Level { low, middle, high }

/// Домішка: будь-який об'єкт з [describe] вміє виводити себе у журнал.
mixin Loggable {
  String describe();
  void log() => print('[LOG] ${describe()}');
}

/// Абстрактний базовий клас людини.
abstract class Person {
  Person(this.name, {this.email});

  final String name;
  final String? email; // може бути null (Sound Null Safety)

  String get contact => email ?? 'e-mail не вказано';
  String role();
}

class Student extends Person with Loggable {
  Student(super.name, this.group, {super.email, List<int>? marks})
      : marks = marks ?? [];

  final String group;
  final List<int> marks;

  /// Середній бал; для порожнього списку — 0.
  double get average =>
      marks.isEmpty ? 0 : marks.reduce((a, b) => a + b) / marks.length;

  Level get level => switch (average) {
        >= 90 => Level.high,
        >= 70 => Level.middle,
        _ => Level.low,
      };

  void addMark(int mark) {
    if (mark < 0 || mark > 100) {
      throw RangeError.range(mark, 0, 100, 'mark', 'Оцінка поза діапазоном');
    }
    marks.add(mark);
  }

  @override
  String role() => 'студент';

  @override
  String describe() =>
      '$name ($group): ${marks.length} оцінок, середній ${average.toStringAsFixed(1)}';
}

class Teacher extends Person {
  Teacher(super.name, this.subject, {super.email});
  final String subject;

  @override
  String role() => 'викладач ($subject)';
}

extension Pretty on double {
  String get grade => toStringAsFixed(2).replaceAll('.', ',');
}
