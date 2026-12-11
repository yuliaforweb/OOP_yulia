namespace Lab12_ShopChart;

// Генератор тестових записів: 5 категорій x 7 серій = 35 різних назв
public static class Generator
{
    private static readonly (string Cat, string Prefix, double BasePrice, double Weight)[] Cats =
    {
        ("Ноутбуки", "Ноутбук", 28000, 1.9), ("Смартфони", "Смартфон", 15000, 0.2), ("Навушники", "Навушники", 1800, 0.25),
        ("Монітори", "Монітор", 8500, 4.5), ("Клавіатури", "Клавіатура", 1500, 0.85)
    };
    private static readonly string[] Series = { "Alpha", "Beta", "Gamma", "Delta", "Sigma", "Omega", "Nova" };
    private static readonly string[] Suppliers = { "ТОВ Техносвіт", "ПП Мобайл-Центр", "ТОВ Аудіосфера", "ФОП Левченко" };

    public static IEnumerable<(string N, string C, int Q, int Y, double P, double W, string S)> Make()
    {
        int k = 0;
        foreach (var c in Cats)
            for (int s = 0; s < Series.Length; s++, k++)
            {
                int qty = 5 + (k * 17) % 90;
                int year = 2021 + k % 5;
                double price = Math.Round(c.BasePrice * (0.7 + 0.15 * s) + (k % 3) * 49.9, 2);
                double weight = Math.Round(c.Weight * (0.9 + 0.05 * (k % 5)), 2);
                yield return ($"{c.Prefix} {Series[s]} {100 + k}", c.Cat, qty, year, price, weight, Suppliers[k % Suppliers.Length]);
            }
    }
}
