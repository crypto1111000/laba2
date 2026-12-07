using System.Runtime.CompilerServices;

namespace Lab2.Part2
{
    // Показывает в консоли наследование и полиморфизм на товарах.
    public static class GoodsDemo
    {
        // Дата, на которую проверяем сроки годности. Она задана жёстко,
        // чтобы вывод не менялся в зависимости от дня запуска.
        private static readonly DateOnly Today = new(2026, 11, 22);

        // Выполняет все примеры части 2 и печатает результат.
        public static void Run()
        {
            Console.WriteLine("=== Часть 2. Иерархия «Товар»: наследование и полиморфизм ===");

            // В одном массиве лежат товары разных классов,
            // но тип ссылок у всех один — Goods.
            Goods[] goods = CreateGoods();

            Console.WriteLine("--- 1. Массив Goods[] с разнотипными объектами: вызов ToString() ---");
            for (int i = 0; i < goods.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {goods[i]}");
            }

            Console.WriteLine();
            Console.WriteLine("--- 2. Виртуальные и абстрактные члены через ссылку базового типа ---");
            // Для каждого товара вызывается своя версия методов —
            // это и есть полиморфизм.
            foreach (Goods item in goods)
            {
                Console.WriteLine($"{item.GetType().Name,-13} | {item.Category,-20} | " +
                                  $"к оплате {item.GetFinalPrice(),9:N2} руб. | хранение: {item.GetStorageConditions()}");
            }

            Console.WriteLine();
            Console.WriteLine($"--- 3. Интерфейс IPerishable: проверка сроков на {Today:dd.MM.yyyy} ---");
            foreach (Goods item in goods)
            {
                // Отбираем только скоропортящиеся товары: часов тут не будет.
                if (item is IPerishable perishable)
                {
                    string state = perishable.IsExpired(Today) ? "срок истёк" : "годен";
                    Console.WriteLine($"{item.Name,-20} годен до {perishable.ExpirationDate:dd.MM.yyyy} -> {state}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("--- 4. Переопределённые методы Object в классе Cake ---");
            Cake cake = CreateNapoleon();
            Cake copy = CreateNapoleon();
            var honeyCake = new Cake("Медовик", 1290m, new Manufacturer("Кондитерская «Север»", "Россия"),
                                     1000, new DateOnly(2026, 11, 21), 5, 360, 1, "сметанный крем");

            Console.WriteLine($"cake.Equals(copy)           = {cake.Equals(copy)} (одинаковые характеристики)");
            Console.WriteLine($"ReferenceEquals(cake, copy) = {ReferenceEquals(cake, copy)} (разные объекты)");
            Console.WriteLine($"cake.Equals(honeyCake)      = {cake.Equals(honeyCake)}");
            Console.WriteLine($"GetHashCode: cake = {cake.GetHashCode()}, copy = {copy.GetHashCode()}");
            Console.WriteLine($"cake.ToString():{Environment.NewLine}{cake}");

            // Создаём торты, которые сразу никому не нужны, и просим сборщик
            // мусора их удалить: так срабатывает деструктор ~Cake.
            CreateTemporaryCakes(3);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Console.WriteLine($"Finalize (деструктор ~Cake): финализировано тортов = {Cake.FinalizedCount}");

            Console.WriteLine();
            Console.WriteLine("--- 5. Бесплодный (sealed) класс ---");
            Console.WriteLine($"typeof(Candy).IsSealed = {typeof(Candy).IsSealed}; typeof(Cake).IsSealed = {typeof(Cake).IsSealed}");
        }

        // Создаёт по одному товару каждого класса.
        private static Goods[] CreateGoods()
        {
            return new Goods[]
            {
                new Product("Хлеб Бородинский", 65.90m, new Manufacturer("Хлебозавод № 1", "Россия"),
                            400, new DateOnly(2026, 11, 20), 3),
                new Confectionery("Зефир ванильный", 189m, new Manufacturer("Шармэль", "Россия"),
                                  250, new DateOnly(2026, 11, 1), 30, 326),
                CreateNapoleon(),
                new Candy("Белочка", 520m, new Manufacturer("Красный Октябрь", "Россия"),
                          300, new DateOnly(2026, 6, 1), 180, 530, 24, true),
                new Flowers("Роза Фридом", 150m, new Manufacturer("Флора Кубани", "Россия"),
                            "красный", 15, new DateOnly(2026, 11, 14), 7),
                new Watch("Амфибия 420059", 12990m, new Manufacturer("Восток", "Россия"),
                          "механический", 24, true)
            };
        }

        // Создаёт торт «Наполеон» с заранее известными данными.
        private static Cake CreateNapoleon()
        {
            return new Cake("Наполеон", 1450m, new Manufacturer("Кондитерская «Север»", "Россия"),
                            1200, new DateOnly(2026, 11, 21), 3, 330, 2, "заварной крем");
        }

        /* Создаёт торты и сразу о них «забывает», чтобы сборщику мусора
           было что удалить. NoInlining запрещает встраивать метод в Run,
           иначе ссылки на торты могли бы прожить дольше. */
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void CreateTemporaryCakes(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _ = CreateNapoleon();
            }
        }
    }
}
