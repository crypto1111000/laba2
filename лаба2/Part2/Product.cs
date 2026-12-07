namespace Lab2.Part2
{
    // Продукт питания: у него есть масса и срок годности.
    // Цена указана за одну упаковку.
    public class Product : Goods, IPerishable
    {
        // Самая большая допустимая масса, г.
        public const int MaxWeightGrams = 100_000;

        // Самый большой срок годности, сутки (это 10 лет).
        public const int MaxShelfLifeDays = 3650;

        // Масса в граммах. Меняется только через свойство WeightGrams.
        private int _weightGrams;

        // Создаёт продукт. Сначала base(...) заполняет общие данные товара,
        // потом здесь задаются масса и срок годности.
        public Product(string name, decimal price, Manufacturer manufacturer,
                       int weightGrams, DateOnly producedOn, int shelfLifeDays)
            : base(name, price, manufacturer)
        {
            WeightGrams = weightGrams;
            ProducedOn = producedOn;
            ShelfLifeDays = Guard.InRange(shelfLifeDays, 1, MaxShelfLifeDays, nameof(shelfLifeDays));
        }

        // Масса в граммах. Ноль или слишком большая масса вызовет ошибку.
        public int WeightGrams
        {
            get => _weightGrams;
            set => _weightGrams = Guard.InRange(value, 1, MaxWeightGrams, nameof(WeightGrams));
        }

        // Когда продукт изготовлен.
        public DateOnly ProducedOn { get; }

        // Сколько дней продукт годен.
        public int ShelfLifeDays { get; }

        // Последний день, когда продукт ещё годен.
        public DateOnly ExpirationDate => ProducedOn.AddDays(ShelfLifeDays);

        // Категория для вывода.
        public override string Category => "Продукт питания";

        // Испорчен ли продукт к указанной дате.
        public bool IsExpired(DateOnly date)
        {
            return date > ExpirationDate;
        }

        // Как хранить обычные продукты.
        public override string GetStorageConditions()
        {
            return "в сухом месте при температуре не выше +25 °C";
        }

        // К описанию товара добавляет массу и срок годности.
        public override string ToString()
        {
            return base.ToString() + string.Format(
                Culture, "; масса {0} г; годен до {1:dd.MM.yyyy}", WeightGrams, ExpirationDate);
        }
    }
}
