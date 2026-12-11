import 'package:flutter_test/flutter_test.dart';
import 'package:lab06_statemanagement/main.dart';

void main() {
  test('ExpenseStore: сума, фільтр та скасування видалення', () {
    final s = ExpenseStore.seeded();
    expect(s.total, 1160);
    s.setFilter(Category.food);
    expect(s.visible.length, 2);
    expect(s.visibleTotal, 145);
    final e = s.visible.first;
    s.remove(e);
    expect(s.total, 1075);
    s.undoRemove();
    expect(s.total, 1160);
  });
}
