import 'package:flutter/material.dart';

/// Практична робота 7. Роутинг і навігація: «Домашня бібліотека».
/// Іменовані маршрути + onGenerateRoute, типізовані аргументи, результат
/// екрана (pop з значенням), PopScope, Drawer, NavigationBar.
/// Для знімків: ?demo=details | edit | unsaved | saved | drawer | about | notfound | favorites
void main() => runApp(const LibraryApp());

class Book {
  Book(this.id, this.title, this.author, this.year, {this.rating = 3, this.favorite = false});
  final int id;
  final String title, author;
  final int year;
  double rating;
  bool favorite;
}

final List<Book> library = [
  Book(1, 'Кобзар', 'Тарас Шевченко', 1840, rating: 5),
  Book(2, 'Тіні забутих предків', 'Михайло Коцюбинський', 1911, rating: 4, favorite: true),
  Book(3, 'Intro to Dart', 'A. Smith', 2022, rating: 3),
  Book(4, 'Чистий код', 'Роберт Мартін', 2008, rating: 5, favorite: true),
  Book(5, 'Лісова пісня', 'Леся Українка', 1911, rating: 4),
];

class BookArgs {
  const BookArgs(this.bookId);
  final int bookId;
}

final navKey = GlobalKey<NavigatorState>();

class LibraryApp extends StatelessWidget {
  const LibraryApp({super.key});

  Route<dynamic>? _route(RouteSettings s) {
    switch (s.name) {
      case '/':
        return MaterialPageRoute(settings: s, builder: (_) => const HomePage());
      case '/book':
        final a = s.arguments as BookArgs;
        return MaterialPageRoute(settings: s, builder: (_) => DetailsPage(book: library.firstWhere((b) => b.id == a.bookId)));
      case '/edit':
        final a = s.arguments as BookArgs;
        return MaterialPageRoute<double>(settings: s, builder: (_) => EditPage(book: library.firstWhere((b) => b.id == a.bookId)));
      case '/about':
        return MaterialPageRoute(settings: s, builder: (_) => const AboutPage());
    }
    return MaterialPageRoute(settings: s, builder: (_) => NotFoundPage(name: s.name ?? ''));
  }

  @override
  Widget build(BuildContext context) => MaterialApp(
        title: 'Домашня бібліотека',
        navigatorKey: navKey,
        debugShowCheckedModeBanner: false,
        theme: ThemeData(colorScheme: ColorScheme.fromSeed(seedColor: Colors.brown), useMaterial3: true),
        initialRoute: '/',
        onGenerateRoute: _route,
      );
}

class HomePage extends StatefulWidget {
  const HomePage({super.key});
  @override
  State<HomePage> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  int _tab = 0;
  final _scaffold = GlobalKey<ScaffoldState>();

  @override
  void initState() {
    super.initState();
    final demo = Uri.base.queryParameters['demo'];
    if (demo == 'favorites') _tab = 1;
    if (demo != null) WidgetsBinding.instance.addPostFrameCallback((_) => _runDemo(demo));
  }

  Future<void> _runDemo(String demo) async {
    final nav = navKey.currentState!;
    switch (demo) {
      case 'drawer':
        _scaffold.currentState?.openDrawer();
      case 'details':
        nav.pushNamed('/book', arguments: const BookArgs(4));
      case 'edit':
        nav.pushNamed('/book', arguments: const BookArgs(3));
        await Future<void>.delayed(const Duration(milliseconds: 300));
        nav.pushNamed('/edit', arguments: const BookArgs(3));
      case 'unsaved':
        nav.pushNamed('/edit', arguments: const BookArgs(3));
      case 'saved':
        library[2].rating = 4.5;
        nav.pushNamed('/book', arguments: const BookArgs(3));
        await Future<void>.delayed(const Duration(milliseconds: 600));
        ScaffoldMessenger.of(navKey.currentContext!).showSnackBar(const SnackBar(duration: Duration(seconds: 30), content: Text("Оцінку збережено: 4.5")));
      case 'about':
        nav.pushNamed('/about');
      case 'notfound':
        nav.pushNamed('/shelf/42');
    }
  }

  @override
  Widget build(BuildContext context) {
    final books = _tab == 0 ? library : library.where((b) => b.favorite).toList();
    return Scaffold(
      key: _scaffold,
      appBar: AppBar(title: Text(_tab == 0 ? 'Усі книги' : 'Обране')),
      drawer: Drawer(
        child: ListView(children: [
          const DrawerHeader(
            decoration: BoxDecoration(color: Colors.brown),
            child: Align(
              alignment: Alignment.bottomLeft,
              child: Text('Домашня бібліотека\nКобзева Юлія', style: TextStyle(color: Colors.white, fontSize: 20)),
            ),
          ),
          ListTile(leading: const Icon(Icons.home), title: const Text('Головна'), onTap: () => Navigator.pop(context)),
          ListTile(
            leading: const Icon(Icons.info),
            title: const Text('Про застосунок'),
            onTap: () {
              Navigator.pop(context);
              Navigator.pushNamed(context, '/about');
            },
          ),
          ListTile(
            leading: const Icon(Icons.error_outline),
            title: const Text('Неіснуючий маршрут'),
            onTap: () {
              Navigator.pop(context);
              Navigator.pushNamed(context, '/shelf/42');
            },
          ),
        ]),
      ),
      body: books.isEmpty
          ? const Center(child: Text('Обраних книг немає'))
          : ListView(children: [
              for (final b in books)
                ListTile(
                  leading: CircleAvatar(child: Text('${b.id}')),
                  title: Text(b.title),
                  subtitle: Text('${b.author}, ${b.year}'),
                  trailing: Row(mainAxisSize: MainAxisSize.min, children: [
                    if (b.favorite) const Icon(Icons.favorite, color: Colors.red, size: 18),
                    const SizedBox(width: 6),
                    const Icon(Icons.star, color: Colors.amber, size: 18),
                    Text(b.rating.toString()),
                  ]),
                  onTap: () async {
                    await Navigator.pushNamed(context, '/book', arguments: BookArgs(b.id));
                    setState(() {}); // оновити список після повернення
                  },
                ),
            ]),
      bottomNavigationBar: NavigationBar(
        selectedIndex: _tab,
        onDestinationSelected: (i) => setState(() => _tab = i),
        destinations: const [
          NavigationDestination(icon: Icon(Icons.library_books), label: 'Книги'),
          NavigationDestination(icon: Icon(Icons.favorite), label: 'Обране'),
        ],
      ),
    );
  }
}

class DetailsPage extends StatefulWidget {
  const DetailsPage({super.key, required this.book});
  final Book book;
  @override
  State<DetailsPage> createState() => _DetailsPageState();
}

class _DetailsPageState extends State<DetailsPage> {
  @override
  Widget build(BuildContext context) {
    final b = widget.book;
    return Scaffold(
      appBar: AppBar(title: Text(b.title), actions: [
        IconButton(
          icon: Icon(b.favorite ? Icons.favorite : Icons.favorite_border),
          onPressed: () => setState(() => b.favorite = !b.favorite),
        ),
      ]),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          Text(b.title, style: Theme.of(context).textTheme.headlineSmall),
          const SizedBox(height: 8),
          Text('Автор: ${b.author}'),
          Text('Рік видання: ${b.year}'),
          const SizedBox(height: 12),
          Row(children: [
            const Icon(Icons.star, color: Colors.amber),
            Text(' Оцінка: ${b.rating}', style: Theme.of(context).textTheme.titleMedium),
          ]),
          const SizedBox(height: 20),
          FilledButton.icon(
            icon: const Icon(Icons.edit),
            label: const Text('Змінити оцінку'),
            onPressed: () async {
              // Екран редагування повертає нове значення через Navigator.pop
              final result = await Navigator.pushNamed<Object?>(context, '/edit', arguments: BookArgs(b.id));
              if (result is double && mounted) {
                setState(() => b.rating = result);
                ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text('Оцінку збережено: $result')));
              }
            },
          ),
        ]),
      ),
    );
  }
}

class EditPage extends StatefulWidget {
  const EditPage({super.key, required this.book});
  final Book book;
  @override
  State<EditPage> createState() => _EditPageState();
}

class _EditPageState extends State<EditPage> {
  late double _value = widget.book.rating;
  bool get _dirty => _value != widget.book.rating;

  @override
  void initState() {
    super.initState();
    if (Uri.base.queryParameters['demo'] == 'unsaved') {
      _value = 5;
      WidgetsBinding.instance.addPostFrameCallback((_) => Navigator.maybePop(context));
    } else if (Uri.base.queryParameters['demo'] == 'edit') {
      _value = 4.5;
    }
  }

  Future<bool> _confirm() async {
    final leave = await showDialog<bool>(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Незбережені зміни'),
        content: const Text('Вийти без збереження оцінки?'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx, false), child: const Text('Залишитись')),
          FilledButton(onPressed: () => Navigator.pop(ctx, true), child: const Text('Вийти')),
        ],
      ),
    );
    return leave ?? false;
  }

  @override
  Widget build(BuildContext context) => PopScope(
        canPop: !_dirty,
        onPopInvokedWithResult: (didPop, _) async {
          if (didPop) return;
          final nav = Navigator.of(context);
          if (await _confirm()) nav.pop();
        },
        child: Scaffold(
          appBar: AppBar(title: Text('Оцінка: ${widget.book.title}')),
          body: Padding(
            padding: const EdgeInsets.all(20),
            child: Column(children: [
              Text('Нова оцінка: $_value', style: Theme.of(context).textTheme.headlineSmall),
              Slider(value: _value, min: 1, max: 5, divisions: 8, label: '$_value', onChanged: (v) => setState(() => _value = v)),
              if (_dirty) const Text('Є незбережені зміни', style: TextStyle(color: Colors.orange)),
              const SizedBox(height: 16),
              FilledButton(
                onPressed: _dirty ? () => Navigator.pop(context, _value) : null,
                child: const Text('Зберегти'),
              ),
            ]),
          ),
        ),
      );
}

class AboutPage extends StatelessWidget {
  const AboutPage({super.key});
  @override
  Widget build(BuildContext context) {
    final stack = <String>[];
    return Scaffold(
      appBar: AppBar(title: const Text('Про застосунок')),
      body: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
          const Text('Домашня бібліотека', style: TextStyle(fontSize: 22, fontWeight: FontWeight.bold)),
          const Text('Практична робота 7. Навігація у Flutter'),
          const Text('Виконала: Кобзева Юлія, аІк-43'),
          const SizedBox(height: 16),
          Text('Маршрут: ${ModalRoute.of(context)?.settings.name}'),
          Text('Можна повернутись: ${Navigator.canPop(context)}'),
          Text('Книг у бібліотеці: ${library.length} ${stack.isEmpty ? '' : ''}'),
          const SizedBox(height: 16),
          OutlinedButton(
            onPressed: () => Navigator.popUntil(context, ModalRoute.withName('/')),
            child: const Text('На головну (popUntil)'),
          ),
        ]),
      ),
    );
  }
}

class NotFoundPage extends StatelessWidget {
  const NotFoundPage({super.key, required this.name});
  final String name;
  @override
  Widget build(BuildContext context) => Scaffold(
        appBar: AppBar(title: const Text('Помилка 404')),
        body: Center(
          child: Column(mainAxisSize: MainAxisSize.min, children: [
            const Icon(Icons.search_off, size: 64),
            Text('Маршрут «$name» не знайдено'),
            const SizedBox(height: 12),
            FilledButton(
              onPressed: () => Navigator.pushNamedAndRemoveUntil(context, '/', (r) => false),
              child: const Text('На головну'),
            ),
          ]),
        ),
      );
}
