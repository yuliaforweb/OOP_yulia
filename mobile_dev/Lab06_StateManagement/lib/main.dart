import 'package:flutter/material.dart';

/// Практична робота 6. State Management: «Облік витрат».
/// Стан застосунку — ExpenseStore (ChangeNotifier), доступний через
/// StoreScope (InheritedNotifier). Локальний (ephemeral) стан — розгортання картки.
/// Для знімків: ?demo=food | stats | undo | budget | add
void main() => runApp(StoreScope(store: ExpenseStore.seeded(), child: const ExpenseApp()));

enum Category { food, transport, study, fun }

extension CategoryInfo on Category {
  String get title => switch (this) {
        Category.food => 'Їжа',
        Category.transport => 'Транспорт',
        Category.study => 'Навчання',
        Category.fun => 'Розваги',
      };
  IconData get icon => switch (this) {
        Category.food => Icons.restaurant,
        Category.transport => Icons.directions_bus,
        Category.study => Icons.menu_book,
        Category.fun => Icons.movie,
      };
  Color get color => switch (this) {
        Category.food => Colors.orange,
        Category.transport => Colors.blue,
        Category.study => Colors.green,
        Category.fun => Colors.pink,
      };
}

class Expense {
  Expense(this.title, this.amount, this.category);
  final String title;
  final double amount;
  final Category category;
}

class ExpenseStore extends ChangeNotifier {
  ExpenseStore.seeded() {
    _items.addAll([
      Expense('Обід у їдальні', 85, Category.food),
      Expense('Проїзд (метро)', 40, Category.transport),
      Expense('Підручник з Dart', 320, Category.study),
      Expense('Кіно', 180, Category.fun),
      Expense('Кава', 60, Category.food),
      Expense('Маршрутка', 25, Category.transport),
      Expense('Онлайн-курс', 450, Category.study),
    ]);
  }

  final List<Expense> _items = [];
  Category? _filter;
  double _budget = 1500;
  Expense? _lastRemoved;
  int _lastIndex = 0;

  Category? get filter => _filter;
  double get budget => _budget;
  List<Expense> get visible =>
      List.unmodifiable(_items.where((e) => _filter == null || e.category == _filter));
  double get total => _items.fold(0, (s, e) => s + e.amount);
  double get visibleTotal => visible.fold(0, (s, e) => s + e.amount);
  bool get overBudget => total > _budget;
  Expense? get lastRemoved => _lastRemoved;

  double totalOf(Category c) =>
      _items.where((e) => e.category == c).fold(0, (s, e) => s + e.amount);

  void setFilter(Category? c) {
    _filter = c;
    notifyListeners();
  }

  void setBudget(double v) {
    _budget = v;
    notifyListeners();
  }

  void add(Expense e) {
    _items.insert(0, e);
    notifyListeners();
  }

  void remove(Expense e) {
    _lastIndex = _items.indexOf(e);
    _lastRemoved = e;
    _items.remove(e);
    notifyListeners();
  }

  void undoRemove() {
    final e = _lastRemoved;
    if (e == null) return;
    _items.insert(_lastIndex, e);
    _lastRemoved = null;
    notifyListeners();
  }
}

class StoreScope extends InheritedNotifier<ExpenseStore> {
  const StoreScope({super.key, required ExpenseStore store, required super.child})
      : super(notifier: store);
  static ExpenseStore of(BuildContext context) =>
      context.dependOnInheritedWidgetOfExactType<StoreScope>()!.notifier!;
}

class ExpenseApp extends StatelessWidget {
  const ExpenseApp({super.key});
  @override
  Widget build(BuildContext context) => MaterialApp(
        title: 'Облік витрат',
        debugShowCheckedModeBanner: false,
        theme: ThemeData(colorScheme: ColorScheme.fromSeed(seedColor: Colors.indigo), useMaterial3: true),
        home: const Shell(),
      );
}

class Shell extends StatefulWidget {
  const Shell({super.key});
  @override
  State<Shell> createState() => _ShellState();
}

class _ShellState extends State<Shell> {
  int _tab = 0;
  bool _inited = false;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    if (_inited) return;
    _inited = true;
    final store = StoreScope.of(context);
    switch (Uri.base.queryParameters['demo']) {
      case 'food':
        store.setFilter(Category.food);
      case 'stats':
        _tab = 1;
      case 'budget':
        store.setBudget(900);
      case 'undo':
        store.remove(store.visible[3]);
        WidgetsBinding.instance.addPostFrameCallback((_) => _showUndo(store));
      case 'add':
        store.add(Expense('Квиток на концерт', 350, Category.fun));
    }
  }

  void _showUndo(ExpenseStore store) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(
      content: Text('Видалено: ${store.lastRemoved?.title}'),
      action: SnackBarAction(label: 'Повернути', onPressed: store.undoRemove),
    ));
  }

  @override
  Widget build(BuildContext context) {
    final store = StoreScope.of(context);
    return Scaffold(
      appBar: AppBar(
        title: const Text('Облік витрат'),
        actions: [
          Center(
            child: Padding(
              padding: const EdgeInsets.only(right: 16),
              child: Text('${store.total.toStringAsFixed(0)} грн',
                  style: Theme.of(context).textTheme.titleMedium),
            ),
          ),
        ],
      ),
      body: _tab == 0 ? ListPage(onRemoved: () => _showUndo(store)) : const StatsPage(),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _tab,
        onDestinationSelected: (i) => setState(() => _tab = i),
        destinations: const [
          NavigationDestination(icon: Icon(Icons.list), label: 'Витрати'),
          NavigationDestination(icon: Icon(Icons.bar_chart), label: 'Статистика'),
        ],
      ),
      floatingActionButton: _tab == 0
          ? FloatingActionButton(
              onPressed: () => _addDialog(context, store),
              child: const Icon(Icons.add),
            )
          : null,
    );
  }

  Future<void> _addDialog(BuildContext context, ExpenseStore store) async {
    final title = TextEditingController();
    final amount = TextEditingController();
    var cat = Category.food;
    await showDialog<void>(
      context: context,
      builder: (ctx) => StatefulBuilder(
        builder: (ctx, setLocal) => AlertDialog(
          title: const Text('Нова витрата'),
          content: Column(mainAxisSize: MainAxisSize.min, children: [
            TextField(controller: title, decoration: const InputDecoration(labelText: 'Назва')),
            TextField(
              controller: amount,
              keyboardType: TextInputType.number,
              decoration: const InputDecoration(labelText: 'Сума, грн'),
            ),
            const SizedBox(height: 8),
            Wrap(spacing: 6, children: [
              for (final c in Category.values)
                ChoiceChip(label: Text(c.title), selected: cat == c, onSelected: (_) => setLocal(() => cat = c)),
            ]),
          ]),
          actions: [
            TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Скасувати')),
            FilledButton(
              onPressed: () {
                final a = double.tryParse(amount.text.replaceAll(',', '.'));
                if (title.text.trim().isEmpty || a == null || a <= 0) return;
                store.add(Expense(title.text.trim(), a, cat));
                Navigator.pop(ctx);
              },
              child: const Text('Додати'),
            ),
          ],
        ),
      ),
    );
  }
}

class ListPage extends StatelessWidget {
  const ListPage({super.key, required this.onRemoved});
  final VoidCallback onRemoved;

  @override
  Widget build(BuildContext context) {
    final store = StoreScope.of(context);
    final items = store.visible;
    return Column(children: [
      if (store.overBudget)
        MaterialBanner(
          backgroundColor: Colors.red.shade100,
          leading: const Icon(Icons.warning, color: Colors.red),
          content: Text('Перевищено бюджет ${store.budget.toStringAsFixed(0)} грн '
              'на ${(store.total - store.budget).toStringAsFixed(0)} грн'),
          actions: [
            TextButton(onPressed: () => store.setBudget(store.budget + 500), child: const Text('+500 грн')),
          ],
        ),
      SizedBox(
        height: 52,
        child: ListView(
          scrollDirection: Axis.horizontal,
          padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
          children: [
            Padding(
              padding: const EdgeInsets.only(right: 8),
              child: FilterChip(
                label: const Text('Усі'),
                selected: store.filter == null,
                onSelected: (_) => store.setFilter(null),
              ),
            ),
            for (final c in Category.values)
              Padding(
                padding: const EdgeInsets.only(right: 8),
                child: FilterChip(
                  avatar: Icon(c.icon, size: 16, color: c.color),
                  label: Text(c.title),
                  selected: store.filter == c,
                  onSelected: (_) => store.setFilter(c),
                ),
              ),
          ],
        ),
      ),
      Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16),
        child: Row(mainAxisAlignment: MainAxisAlignment.spaceBetween, children: [
          Text('Показано: ${items.length}'),
          Text('Сума: ${store.visibleTotal.toStringAsFixed(0)} грн'),
        ]),
      ),
      Expanded(
        child: ListView.builder(
          itemCount: items.length,
          itemBuilder: (_, i) => Dismissible(
            key: ObjectKey(items[i]),
            onDismissed: (_) {
              store.remove(items[i]);
              onRemoved();
            },
            child: ExpenseTile(items[i]),
          ),
        ),
      ),
    ]);
  }
}

/// Має власний (ephemeral) стан: розгорнута/згорнута картка.
class ExpenseTile extends StatefulWidget {
  const ExpenseTile(this.e, {super.key});
  final Expense e;
  @override
  State<ExpenseTile> createState() => _ExpenseTileState();
}

class _ExpenseTileState extends State<ExpenseTile> {
  bool _open = false;
  @override
  Widget build(BuildContext context) {
    final e = widget.e;
    return Card(
      margin: const EdgeInsets.symmetric(horizontal: 12, vertical: 3),
      child: ListTile(
        leading: CircleAvatar(backgroundColor: e.category.color.withValues(alpha: .2), child: Icon(e.category.icon, color: e.category.color)),
        title: Text(e.title),
        subtitle: Text(_open ? 'Категорія: ${e.category.title}' : e.category.title),
        trailing: Text('${e.amount.toStringAsFixed(0)} грн'),
        onTap: () => setState(() => _open = !_open),
      ),
    );
  }
}

class StatsPage extends StatelessWidget {
  const StatsPage({super.key});
  @override
  Widget build(BuildContext context) {
    final store = StoreScope.of(context);
    return ListView(padding: const EdgeInsets.all(16), children: [
      Text('Бюджет: ${store.budget.toStringAsFixed(0)} грн', style: Theme.of(context).textTheme.titleMedium),
      const SizedBox(height: 4),
      LinearProgressIndicator(value: (store.total / store.budget).clamp(0, 1).toDouble(), minHeight: 10),
      Text('Витрачено ${store.total.toStringAsFixed(0)} грн (${(store.total / store.budget * 100).toStringAsFixed(0)} %)'),
      const SizedBox(height: 16),
      for (final c in Category.values) ...[
        Row(children: [
          Icon(c.icon, color: c.color),
          const SizedBox(width: 8),
          Expanded(child: Text(c.title)),
          Text('${store.totalOf(c).toStringAsFixed(0)} грн'),
        ]),
        LinearProgressIndicator(value: store.total == 0 ? 0 : store.totalOf(c) / store.total, color: c.color, minHeight: 8),
        const SizedBox(height: 12),
      ],
    ]);
  }
}
