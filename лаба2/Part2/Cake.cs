namespace Lab2.Part2
{
    /* Торт. Цена у него указана за 1 кг, поэтому итоговая стоимость
       зависит от массы. В этом классе переопределены все виртуальные
       методы Object: Equals, GetHashCode, ToString и Finalize. */
    public class Cake : Confectionery
    {
        // Самое большое число ярусов.
        public const int MaxTiers = 5;

        // Сколько тортов уже удалил сборщик мусора (нужно для демонстрации).
        private static int s_finalizedCount;

        // Создаёт торт: base(...) заполняет общие данные,
        // а здесь задаются ярусы и начинка.
        public Cake(string name, decimal pricePerKg, Manufacturer manufacturer,
                    int weightGrams, DateOnly producedOn, int shelfLifeDays,
                    int caloriesPer100g, int tiers, string filling)
            : base(name, pricePerKg, manufacturer, weightGrams, producedOn, shelfLifeDays, caloriesPer100g)
        {
            Tiers = Guard.InRange(tiers, 1, MaxTiers, nameof(tiers));
            Filling = Guard.NotEmpty(filling, nameof(filling));
        }

        /* Деструктор. Так в C# переопределяется метод Finalize: его вызывает
           сборщик мусора перед тем, как удалить объект. Здесь он просто
           считает удалённые торты. */
        ~Cake()
        {
            Interlocked.Increment(ref s_finalizedCount);
        }

        // Сколько тортов уже удалил сборщик мусора.
        public static int FinalizedCount => Volatile.Read(ref s_finalizedCount);

        // Число ярусов.
        public int Tiers { get; }

        // Начинка.
        public string Filling { get; }

        // Категория для вывода.
        public override string Category => "Торт";

        // Сколько заплатить: цена за кг × масса в кг, до копеек.
        public override decimal GetFinalPrice()
        {
            return Math.Round(Price * WeightGrams / 1000m, 2);
        }

        // Торты хранят в холодильнике.
        public override string GetStorageConditions()
        {
            return "в холодильнике при температуре от +2 до +6 °C";
        }

        // К описанию добавляет ярусы и начинку.
        public override string ToString()
        {
            return base.ToString() + $"; ярусов {Tiers}; начинка: {Filling}";
        }

        // Два торта равны, если у них совпадают все характеристики,
        // даже если это два разных объекта в памяти.
        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(this, obj))
            {
                return true;
            }

            if (obj is null || obj.GetType() != GetType())
            {
                return false;
            }

            var other = (Cake)obj;

            return Name == other.Name
                && Price == other.Price
                && Manufacturer.Name == other.Manufacturer.Name
                && Manufacturer.Country == other.Manufacturer.Country
                && WeightGrams == other.WeightGrams
                && ProducedOn == other.ProducedOn
                && ShelfLifeDays == other.ShelfLifeDays
                && CaloriesPer100g == other.CaloriesPer100g
                && Tiers == other.Tiers
                && Filling == other.Filling;
        }

        /* Хеш-код нужен HashSet и Dictionary. Берём только те поля, которые
           нельзя изменить: иначе после смены массы или цены торт «потерялся»
           бы в HashSet. У равных тортов хеш-код всегда одинаковый. */
        public override int GetHashCode()
        {
            return HashCode.Combine(Manufacturer.Name, ProducedOn, Tiers, Filling);
        }
    }
}
