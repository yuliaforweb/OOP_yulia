import 'package:flutter/material.dart';

/// Практична робота 5. Віджети і компоненти: «Планувальник навчання».
/// Для знімків: ?demo=dialog | dialog_error | done | filter
void main() => runApp(const StudyApp());

class StudyApp extends StatelessWidget {
  const StudyApp({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        title: 'Планувальник навчання',
        debugShowCheckedModeBanner: false,
        theme: ThemeData(
          colorScheme: ColorScheme.fromSeed(seedColor: Colors.deepPurple),
          useMaterial3: true,
        ),
        home: const PlannerPage(),
      );
}

enum Subject { math, mobile, english, networks }

extension SubjectInfo on Subject {
  String get title => switch (this) {
        Subject.math => 'Математика',
        Subject.mobile => 'Мобільна розробка',
        Subject.english => 'Англійська',
        Subject.networks => 'Мережі',
      };
  IconData get icon => switch (this) {
        Subject.math => Icons.calculate,
        Subject.mobile => Icons.phone_android,
        Subject.english => Icons.translate,
        Subject.networks => Icons.lan,
      };
}

class StudyTask {
  StudyTask(this.title, this.subject, this.hours, {this.urgent = false, this.done = false});
  String title;
  Subject subject;
  double hours;
  bool urgent;
  bool done;
}

class PlannerPage extends StatefulWidget {
  const PlannerPage({super.key});
  @override
  State<PlannerPage> createState() => _PlannerPageState();
}

class _PlannerPageState extends State<PlannerPage> {
  final List<StudyTask> _tasks = [
    StudyTask('Підготувати звіт з ПР 5', Subject.mobile, 2, urgent: true),
    StudyTask('Інтеграли: розв’язати 10 задач', Subject.math, 3),
    StudyTask('Вивчити 20 нових слів', Subject.english, 1, done: true),
    StudyTask('Налаштувати VLAN у Packet Tracer', Subject.networks, 2.5),
    StudyTask('Прочитати про StatefulWidget', Subject.mobile, 1.5),
  ];
  Subject? _filter;

  @override
  void initState() {
    super.initState();
    final demo = Uri.base.queryParameters['demo'];
    if (demo == 'done') _tasks[0].done = true;
    if (demo == 'filter') _filter = Subject.mobile;
    if (demo == 'dialog' || demo == 'dialog_error') {
      WidgetsBinding.instance.addPostFrameCallback((_) => _openDialog(demo: demo));
    }
  }

  Future<void> _openDialog({String? demo}) async {
    final created = await showDialog<StudyTask>(
      context: context,
      builder: (_) => NewTaskDialog(demo: demo),
    );
    if (created != null) setState(() => _tasks.insert(0, created));
  }

  @override
  Widget build(BuildContext context) {
    final shown = _tasks.where((t) => _filter == null || t.subject == _filter).toList();
    final doneCount = _tasks.where((t) => t.done).length;
    final totalHours = _tasks.where((t) => !t.done).fold<double>(0, (s, t) => s + t.hours);

    return Scaffold(
      appBar: AppBar(title: const Text('Планувальник навчання')),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(12, 8, 12, 0),
            child: Row(
              children: [
                _StatBox('Виконано', '$doneCount / ${_tasks.length}', Icons.check_circle),
                const SizedBox(width: 8),
                _StatBox('Залишилось', '${totalHours.toStringAsFixed(1)} год', Icons.schedule),
              ],
            ),
          ),
          SizedBox(
            height: 52,
            child: ListView(
              scrollDirection: Axis.horizontal,
              padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
              children: [
                Padding(
                  padding: const EdgeInsets.only(right: 8),
                  child: ChoiceChip(
                    label: const Text('Усі'),
                    selected: _filter == null,
                    onSelected: (_) => setState(() => _filter = null),
                  ),
                ),
                for (final s in Subject.values)
                  Padding(
                    padding: const EdgeInsets.only(right: 8),
                    child: ChoiceChip(
                      avatar: Icon(s.icon, size: 18),
                      label: Text(s.title),
                      selected: _filter == s,
                      onSelected: (_) => setState(() => _filter = s),
                    ),
                  ),
              ],
            ),
          ),
          Expanded(
            child: shown.isEmpty
                ? const Center(child: Text('Завдань немає'))
                : ListView.builder(
                    itemCount: shown.length,
                    itemBuilder: (context, i) {
                      final t = shown[i];
                      return Dismissible(
                        key: ObjectKey(t),
                        background: Container(color: Colors.red.shade300),
                        onDismissed: (_) => setState(() => _tasks.remove(t)),
                        child: Card(
                          margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 4),
                          child: CheckboxListTile(
                            value: t.done,
                            onChanged: (v) => setState(() => t.done = v ?? false),
                            secondary: CircleAvatar(child: Icon(t.subject.icon)),
                            title: Text(
                              t.title,
                              style: TextStyle(
                                decoration: t.done ? TextDecoration.lineThrough : null,
                              ),
                            ),
                            subtitle: Text('${t.subject.title} · ${t.hours} год'
                                '${t.urgent ? ' · терміново' : ''}'),
                          ),
                        ),
                      );
                    },
                  ),
          ),
        ],
      ),
      floatingActionButton: FloatingActionButton.extended(
        onPressed: _openDialog,
        icon: const Icon(Icons.add),
        label: const Text('Нове завдання'),
      ),
    );
  }
}

class _StatBox extends StatelessWidget {
  const _StatBox(this.label, this.value, this.icon);
  final String label, value;
  final IconData icon;
  @override
  Widget build(BuildContext context) => Expanded(
        child: Container(
          padding: const EdgeInsets.all(12),
          decoration: BoxDecoration(
            color: Theme.of(context).colorScheme.secondaryContainer,
            borderRadius: BorderRadius.circular(12),
          ),
          child: Row(children: [
            Icon(icon),
            const SizedBox(width: 8),
            Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Text(label, style: Theme.of(context).textTheme.labelSmall),
              Text(value, style: Theme.of(context).textTheme.titleMedium),
            ]),
          ]),
        ),
      );
}

class NewTaskDialog extends StatefulWidget {
  const NewTaskDialog({super.key, this.demo});
  final String? demo;
  @override
  State<NewTaskDialog> createState() => _NewTaskDialogState();
}

class _NewTaskDialogState extends State<NewTaskDialog> {
  final _form = GlobalKey<FormState>();
  final _title = TextEditingController();
  Subject _subject = Subject.mobile;
  double _hours = 2;
  bool _urgent = false;

  @override
  void initState() {
    super.initState();
    if (widget.demo == 'dialog') {
      _title.text = 'Зібрати Flutter web';
      _urgent = true;
      _hours = 3;
    } else if (widget.demo == 'dialog_error') {
      _title.text = 'ab';
      WidgetsBinding.instance.addPostFrameCallback((_) => _form.currentState?.validate());
    }
  }

  @override
  void dispose() {
    _title.dispose();
    super.dispose();
  }

  void _submit() {
    if (!(_form.currentState?.validate() ?? false)) return;
    Navigator.pop(context, StudyTask(_title.text.trim(), _subject, _hours, urgent: _urgent));
  }

  @override
  Widget build(BuildContext context) => AlertDialog(
        title: const Text('Нове завдання'),
        content: SizedBox(
          width: 340,
          child: Form(
            key: _form,
            child: SingleChildScrollView(
              child: Column(mainAxisSize: MainAxisSize.min, children: [
                TextFormField(
                  controller: _title,
                  decoration: const InputDecoration(labelText: 'Назва', border: OutlineInputBorder()),
                  validator: (v) {
                    final s = v?.trim() ?? '';
                    if (s.isEmpty) return 'Введіть назву';
                    if (s.length < 3) return 'Не менше 3 символів';
                    return null;
                  },
                ),
                const SizedBox(height: 12),
                DropdownButtonFormField<Subject>(
                  initialValue: _subject,
                  decoration: const InputDecoration(labelText: 'Предмет', border: OutlineInputBorder()),
                  items: [
                    for (final s in Subject.values) DropdownMenuItem(value: s, child: Text(s.title)),
                  ],
                  onChanged: (v) => setState(() => _subject = v ?? _subject),
                ),
                const SizedBox(height: 8),
                Row(children: [
                  Text('Годин: ${_hours.toStringAsFixed(1)}'),
                  Expanded(
                    child: Slider(
                      value: _hours,
                      min: 0.5,
                      max: 6,
                      divisions: 11,
                      onChanged: (v) => setState(() => _hours = v),
                    ),
                  ),
                ]),
                SwitchListTile(
                  contentPadding: EdgeInsets.zero,
                  title: const Text('Терміново'),
                  value: _urgent,
                  onChanged: (v) => setState(() => _urgent = v),
                ),
              ]),
            ),
          ),
        ),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context), child: const Text('Скасувати')),
          FilledButton(onPressed: _submit, child: const Text('Додати')),
        ],
      );
}
