namespace Lab2.Part2
{
    // Кондитерское изделие — продукт, у которого ещё указана калорийность.
    // От него наследуются торт и конфеты.
    public class Confectionery : Product
    {
        // Самая большая допустимая калорийность на 100 г.
        public const int MaxCaloriesPer100g = 900;

        // Создаёт изделие: общие данные заполняет конструктор Product,
        // здесь задаётся только калорийность.
        public Confectionery(string name, decimal price, Manufacturer manufacturer,
                             int weightGrams, DateOnly producedOn, int shelfLifeDays,
                             int caloriesPer100g)
            : base(name, price, manufacturer, weightGrams, producedOn, shelfLifeDays)
        {
            CaloriesPer100g = Guard.InRange(caloriesPer100g, 0, MaxCaloriesPer100g, nameof(caloriesPer100g));
        }

        // Сколько килокалорий в 100 г.
        public int CaloriesPer100g { get; }

        // Категория для вывода.
        public override string Category => "Кондитерское изделие";

        // Как хранить сладости.
        public override string GetStorageConditions()
        {
            return "при температуре +18 °C и влажности не более 75 %";
        }

        // К описанию продукта добавляет калорийность.
        public override string ToString()
        {
            return base.ToString() + $"; {CaloriesPer100g} ккал/100 г";
        }
    }
}
