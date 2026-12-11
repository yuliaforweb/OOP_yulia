import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:lab05_widgets/main.dart';

void main() {
  testWidgets('діалог відхиляє надто коротку назву', (tester) async {
    await tester.pumpWidget(const StudyApp());
    await tester.tap(find.text('Нове завдання'));
    await tester.pumpAndSettle();
    await tester.enterText(find.byType(TextFormField), 'ab');
    await tester.tap(find.text('Додати'));
    await tester.pump();
    expect(find.text('Не менше 3 символів'), findsOneWidget);
  });
}
