import 'package:flutter/material.dart';

import 'screens/events_screen.dart';
import 'services/api.dart';

/// Практична робота 8. Параметри URL (для знімків):
///   ?mode=ok|hang|timeout|error|empty|regfail  — що має робити сервер;
///   ?demo=register|regfail — автоматична реєстрація на першу подію.
void main() {
  final q = Uri.base.queryParameters;
  runApp(MaterialApp(
    title: 'Афіша подій',
    debugShowCheckedModeBanner: false,
    theme: ThemeData(colorScheme: ColorScheme.fromSeed(seedColor: Colors.cyan), useMaterial3: true),
    home: EventsScreen(api: EventsApi(mode: q['mode'] ?? 'ok'), demo: q['demo']),
  ));
}
