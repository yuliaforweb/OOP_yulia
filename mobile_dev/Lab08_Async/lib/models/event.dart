/// Подія університетської афіші (розбирається з JSON).
class CampusEvent {
  CampusEvent({
    required this.id,
    required this.title,
    required this.place,
    required this.startsAt,
    required this.seats,
    this.registered = false,
  });

  final int id;
  final String title;
  final String place;
  final DateTime startsAt;
  final int seats;
  bool registered;

  factory CampusEvent.fromJson(Map<String, dynamic> j) => CampusEvent(
        id: j['id'] as int,
        title: j['title'] as String,
        place: j['place'] as String,
        startsAt: DateTime.parse(j['startsAt'] as String).toLocal(),
        seats: j['seats'] as int,
      );
}

class Stats {
  const Stats(this.total, this.seatsLeft);
  final int total, seatsLeft;
  factory Stats.fromJson(Map<String, dynamic> j) => Stats(j['total'] as int, j['seatsLeft'] as int);
}
