namespace Lab2.Part2
{
    // Конфеты в коробке. Цена указана за коробку.
    // Класс запечатан (sealed): наследоваться от него нельзя.
    public sealed class Candy : Confectionery
    {
        // Самое большое число конфет в коробке.
        public const int MaxPiecesInBox = 500;

        // Создаёт коробку конфет: base(...) заполняет общие данные,
        // а здесь задаются число конфет и шоколадные ли они.
        public Candy(string name, decimal pricePerBox, Manufacturer manufacturer,
                     int weightGrams, DateOnly producedOn, int shelfLifeDays,
                     int caloriesPer100g, int piecesInBox, bool isChocolate)
            : base(name, pricePerBox, manufacturer, weightGrams, producedOn, shelfLifeDays, caloriesPer100g)
        {
            PiecesInBox = Guard.InRange(piecesInBox, 1, MaxPiecesInBox, nameof(piecesInBox));
            IsChocolate = isChocolate;
        }

        // Сколько конфет в коробке.
        public int PiecesInBox { get; }

        // Шоколадные ли конфеты.
        public bool IsChocolate { get; }

        // Категория для вывода.
        public override string Category => "Конфеты";

        // Как хранить конфеты.
        public override string GetStorageConditions()
        {
            return "при температуре от +15 до +21 °C, вдали от пахнущих продуктов";
        }

        // К описанию добавляет число конфет и шоколадные ли они.
        public override string ToString()
        {
            return base.ToString()
                + $"; {PiecesInBox} шт. в коробке; {(IsChocolate ? "шоколадные" : "без шоколада")}";
        }
    }
}
