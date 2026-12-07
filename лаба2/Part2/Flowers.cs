namespace Lab2.Part2
{
    // Букет цветов. Цена указана за один стебель,
    // поэтому стоимость букета зависит от числа стеблей.
    public class Flowers : Goods, IPerishable
    {
        // Самый большой букет, стеблей.
        public const int MaxStemCount = 1001;

        // Дольше этого числа дней цветы в вазе не стоят.
        public const int MaxVaseLifeDays = 30;

        // Число стеблей. Меняется только через свойство StemCount.
        private int _stemCount;

        // Создаёт букет. Дата срезки играет роль даты изготовления,
        // а срок свежести в вазе — роль срока годности.
        public Flowers(string name, decimal pricePerStem, Manufacturer manufacturer,
                       string color, int stemCount, DateOnly cutOn, int vaseLifeDays)
            : base(name, pricePerStem, manufacturer)
        {
            Color = Guard.NotEmpty(color, nameof(color));
            StemCount = stemCount;
            ProducedOn = cutOn;
            ShelfLifeDays = Guard.InRange(vaseLifeDays, 1, MaxVaseLifeDays, nameof(vaseLifeDays));
        }

        // Цвет цветов.
        public string Color { get; }

        // Сколько стеблей в букете. Ноль или слишком много вызовет ошибку.
        public int StemCount
        {
            get => _stemCount;
            set => _stemCount = Guard.InRange(value, 1, MaxStemCount, nameof(StemCount));
        }

        // Когда цветы срезали.
        public DateOnly ProducedOn { get; }

        // Сколько дней букет остаётся свежим.
        public int ShelfLifeDays { get; }

        // Последний день, когда букет ещё свежий.
        public DateOnly ExpirationDate => ProducedOn.AddDays(ShelfLifeDays);

        // Категория для вывода.
        public override string Category => "Цветы";

        // Завяли ли цветы к указанной дате.
        public bool IsExpired(DateOnly date)
        {
            return date > ExpirationDate;
        }

        // Стоимость букета: цена одного стебля × число стеблей.
        public override decimal GetFinalPrice()
        {
            return Price * StemCount;
        }

        // Как продлить жизнь букету.
        public override string GetStorageConditions()
        {
            return "в вазе с прохладной водой, вдали от солнца";
        }

        // К описанию добавляет цвет, число стеблей и до какого дня букет свежий.
        public override string ToString()
        {
            return base.ToString() + string.Format(
                Culture, "; цвет {0}; {1} шт.; свежие до {2:dd.MM.yyyy}", Color, StemCount, ExpirationDate);
        }
    }
}
