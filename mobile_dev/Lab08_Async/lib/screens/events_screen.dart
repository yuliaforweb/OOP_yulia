import 'dart:async';

import 'package:flutter/material.dart';

import '../models/event.dart';
import '../services/api.dart';

enum LoadState { loading, data, empty, error, timeout }

class EventsScreen extends StatefulWidget {
  const EventsScreen({super.key, required this.api, this.demo});
  final EventsApi api;
  final String? demo;
  @override
  State<EventsScreen> createState() => _EventsScreenState();
}

class _EventsScreenState extends State<EventsScreen> {
  LoadState _state = LoadState.loading;
  List<CampusEvent> _events = [];
  Stats? _stats;
  String _error = '';
  final Set<int> _busy = {};

  /// Потік: щосекунди видає поточний час (для зворотних відліків).
  late final Stream<DateTime> _clock =
      Stream<DateTime>.periodic(const Duration(seconds: 1), (_) => DateTime.now());

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _state = LoadState.loading);
    try {
      final (events, stats) = await widget.api.loadAll();
      _events = events;
      _stats = stats;
      if (!mounted) return;
      setState(() => _state = events.isEmpty ? LoadState.empty : LoadState.data);
      if (widget.demo == 'register' || widget.demo == 'regfail') {
        await _register(_events.first);
      }
    } on TimeoutException {
      if (mounted) setState(() => _state = LoadState.timeout);
    } on ApiException catch (e) {
      if (mounted) setState(() { _state = LoadState.error; _error = e.toString(); });
    } catch (e) {
      if (mounted) setState(() { _state = LoadState.error; _error = '$e'; });
    }
  }

  Future<void> _register(CampusEvent e) async {
    setState(() => _busy.add(e.id));
    String text;
    try {
      await widget.api.register(e.id);
      e.registered = true;
      text = 'Ви зареєстровані на «${e.title}»';
    } on ApiException catch (ex) {
      text = 'Не вдалося зареєструватись: ${ex.message}';
    } on TimeoutException {
      text = 'Сервер не відповів вчасно';
    } finally {
      if (mounted) setState(() => _busy.remove(e.id));
    }
    if (mounted) ScaffoldMessenger.of(context).showSnackBar(SnackBar(duration: const Duration(seconds: 20), content: Text(text)));
  }

  String _left(Duration d) {
    if (d.isNegative) return 'вже почалась';
    String two(int v) => v.toString().padLeft(2, '0');
    return 'через ${two(d.inHours)}:${two(d.inMinutes % 60)}:${two(d.inSeconds % 60)}';
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Афіша подій'),
        actions: [IconButton(icon: const Icon(Icons.refresh), onPressed: _load)],
      ),
      body: switch (_state) {
        LoadState.loading => const Center(
            child: Column(mainAxisSize: MainAxisSize.min, children: [
              CircularProgressIndicator(),
              SizedBox(height: 16),
              Text('Завантаження подій…'),
            ]),
          ),
        LoadState.empty => const Center(child: Text('Подій поки немає')),
        LoadState.timeout => _Problem(
            icon: Icons.timer_off,
            text: 'Сервер не відповів за ${EventsApi.timeout.inSeconds} с',
            onRetry: _load,
          ),
        LoadState.error => _Problem(icon: Icons.error_outline, text: _error, onRetry: _load),
        LoadState.data => _list(),
      },
    );
  }

  Widget _list() => Column(children: [
        Container(
          width: double.infinity,
          color: Theme.of(context).colorScheme.secondaryContainer,
          padding: const EdgeInsets.all(12),
          child: Text('Подій: ${_stats!.total} · вільних місць: ${_stats!.seatsLeft}'),
        ),
        Expanded(
          child: StreamBuilder<DateTime>(
            stream: _clock,
            initialData: DateTime.now(),
            builder: (context, snap) {
              final now = snap.data!;
              return ListView(children: [
                for (final e in _events)
                  Card(
                    margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                    child: Padding(
                      padding: const EdgeInsets.all(14),
                      child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                        Text(e.title, style: Theme.of(context).textTheme.titleMedium),
                        const SizedBox(height: 4),
                        Text('${e.place} · місць: ${e.seats}'),
                        Text('Початок ${_left(e.startsAt.difference(now))}',
                            style: const TextStyle(fontWeight: FontWeight.w600)),
                        const SizedBox(height: 8),
                        Align(
                          alignment: Alignment.centerRight,
                          child: e.registered
                              ? const Chip(avatar: Icon(Icons.check), label: Text('Зареєстровано'))
                              : FilledButton(
                                  onPressed: _busy.contains(e.id) ? null : () => _register(e),
                                  child: _busy.contains(e.id)
                                      ? const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2))
                                      : const Text('Зареєструватися'),
                                ),
                        ),
                      ]),
                    ),
                  ),
              ]);
            },
          ),
        ),
      ]);
}

class _Problem extends StatelessWidget {
  const _Problem({required this.icon, required this.text, required this.onRetry});
  final IconData icon;
  final String text;
  final VoidCallback onRetry;
  @override
  Widget build(BuildContext context) => Center(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(mainAxisSize: MainAxisSize.min, children: [
            Icon(icon, size: 56, color: Theme.of(context).colorScheme.error),
            const SizedBox(height: 12),
            Text(text, textAlign: TextAlign.center),
            const SizedBox(height: 12),
            FilledButton(onPressed: onRetry, child: const Text('Повторити')),
          ]),
        ),
      );
}
