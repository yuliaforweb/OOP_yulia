import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:lab03_helloworld/main.dart';

void main() {
  testWidgets('лічильник збільшується після натискання +', (tester) async {
    await tester.pumpWidget(const HelloApp());
    expect(find.text('0'), findsOneWidget);
    await tester.tap(find.byIcon(Icons.add));
    await tester.pump();
    expect(find.text('1'), findsOneWidget);
  });
}
