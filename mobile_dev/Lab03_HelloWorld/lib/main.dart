import 'package:flutter/material.dart';

/// Практична робота 3. Перший застосунок Flutter «Привіт, світе».
/// Параметр URL ?count=N задає початкове значення лічильника (для знімків).
void main() {
  final start = int.tryParse(Uri.base.queryParameters['count'] ?? '') ?? 0;
  runApp(HelloApp(initialCount: start));
}

class HelloApp extends StatelessWidget {
  const HelloApp({super.key, this.initialCount = 0});
  final int initialCount;

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Привіт, світе',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: Colors.teal),
        useMaterial3: true,
      ),
      home: HomePage(initialCount: initialCount),
    );
  }
}

class HomePage extends StatefulWidget {
  const HomePage({super.key, required this.initialCount});
  final int initialCount;

  @override
  State<HomePage> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  late int _taps = widget.initialCount;

  void _increment() => setState(() => _taps++);
  void _reset() => setState(() => _taps = 0);

  String get _greeting {
    if (_taps == 0) return 'Натисніть кнопку «+», щоб почати';
    if (_taps < 5) return 'Гарний початок!';
    return 'Вітаю, вже $_taps натискань!';
  }

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;
    return Scaffold(
      appBar: AppBar(
        title: const Text('Привіт, світе!'),
        backgroundColor: scheme.primaryContainer,
        actions: [
          IconButton(
            tooltip: 'Скинути',
            icon: const Icon(Icons.refresh),
            onPressed: _reset,
          ),
        ],
      ),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            const Text('Hello, Flutter!',
                textAlign: TextAlign.center,
                style: TextStyle(fontSize: 30, fontWeight: FontWeight.bold)),
            const SizedBox(height: 16),
            Card(
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: const [
                    Text('Студентка: Кобзева Юлія'),
                    Text('Група: аІк-43'),
                    Text('Дисципліна: Програмування для мобільних платформ'),
                  ],
                ),
              ),
            ),
            const Spacer(),
            Text('Кількість натискань', textAlign: TextAlign.center,
                style: Theme.of(context).textTheme.titleMedium),
            Text('$_taps',
                textAlign: TextAlign.center,
                style: Theme.of(context).textTheme.displayLarge),
            const SizedBox(height: 8),
            Text(_greeting, textAlign: TextAlign.center),
            const Spacer(),
          ],
        ),
      ),
      floatingActionButton: FloatingActionButton(
        onPressed: _increment,
        tooltip: 'Додати',
        child: const Icon(Icons.add),
      ),
    );
  }
}
