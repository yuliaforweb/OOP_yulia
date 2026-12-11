import 'dart:convert';
import 'package:flutter_test/flutter_test.dart';
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:lab08_async/services/api.dart';

void main() {
  final base = Uri.parse('http://localhost/');
  test('loadAll розбирає події та статистику', () async {
    final client = MockClient((r) async => r.url.path == '/api/events'
        ? http.Response(jsonEncode([{'id': 1, 'title': 'T', 'place': 'P', 'seats': 5, 'startsAt': '2026-12-12T10:00:00Z'}]), 200)
        : http.Response(jsonEncode({'total': 1, 'seatsLeft': 5}), 200));
    final (events, stats) = await EventsApi(client: client, base: base).loadAll();
    expect(events.single.title, 'T');
    expect(stats.seatsLeft, 5);
  });
  test('статус 500 перетворюється на ApiException', () async {
    final client = MockClient((r) async => http.Response(jsonEncode({"error": "збій"}), 500, headers: {"content-type": "application/json; charset=utf-8"}));
    expect(EventsApi(client: client, base: base).events(), throwsA(isA<ApiException>()));
  });
  test('тайм-аут', () async {
    final client = MockClient((r) => Future.delayed(const Duration(seconds: 5), () => http.Response('[]', 200)));
    expect(EventsApi(client: client, base: base).events(), throwsA(isA<Exception>()));
  }, timeout: const Timeout(Duration(seconds: 10)));
}
