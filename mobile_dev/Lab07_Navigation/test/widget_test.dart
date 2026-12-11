import "package:flutter_test/flutter_test.dart";
import 'package:lab07_navigation/main.dart';

void main() {
  testWidgets('натискання на книгу відкриває екран деталей', (tester) async {
    await tester.pumpWidget(const LibraryApp());
    await tester.tap(find.text('Кобзар'));
    await tester.pumpAndSettle();
    expect(find.text('Автор: Тарас Шевченко'), findsOneWidget);
    await tester.pageBack();
    await tester.pumpAndSettle();
    expect(find.text('Усі книги'), findsOneWidget);
  });
}
