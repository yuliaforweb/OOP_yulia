import 'dart:async';
import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/event.dart';

class ApiException implements Exception {
  ApiException(this.status, this.message);
  final int status;
  final String message;
  @override
  String toString() => 'HTTP $status: $message';
}

/// Клієнт афіші. [mode] передається серверу (?mode=...) для імітації
/// повільної відповіді, помилки, порожньої відповіді тощо.
class EventsApi {
  EventsApi({http.Client? client, this.mode = 'ok', Uri? base})
      : _client = client ?? http.Client(),
        _base = base ?? Uri.base;

  final http.Client _client;
  final String mode;
  final Uri _base;
  static const timeout = Duration(seconds: 3);

  Uri _uri(String path) =>
      _base.replace(path: path, queryParameters: {'mode': mode}, fragment: '');

  Future<dynamic> _json(http.Response r) async {
    if (r.statusCode != 200) {
      final msg = r.body.isEmpty ? 'без повідомлення' : (jsonDecode(r.body) as Map)['error'];
      throw ApiException(r.statusCode, '$msg');
    }
    return jsonDecode(utf8.decode(r.bodyBytes));
  }

  Future<List<CampusEvent>> events() async {
    final r = await _client.get(_uri('/api/events')).timeout(timeout);
    final list = await _json(r) as List;
    return [for (final e in list) CampusEvent.fromJson(e as Map<String, dynamic>)];
  }

  Future<Stats> stats() async {
    final r = await _client.get(_uri('/api/stats')).timeout(timeout);
    return Stats.fromJson(await _json(r) as Map<String, dynamic>);
  }

  /// Два запити виконуються паралельно, чекаємо обидва.
  Future<(List<CampusEvent>, Stats)> loadAll() async {
    final res = await Future.wait([events(), stats()]);
    return (res[0] as List<CampusEvent>, res[1] as Stats);
  }

  Future<void> register(int id) async {
    final r = await _client.post(_uri('/api/events/$id/register')).timeout(timeout);
    await _json(r);
  }
}
