namespace Lab2.Part2
{
    // Наручные часы. Они не портятся, цена указана за штуку.
    public class Watch : Goods
    {
        // Самая долгая гарантия, месяцев.
        public const int MaxWarrantyMonths = 120;

        // Создаёт часы: base(...) заполняет общие данные,
        // а здесь задаются механизм, гарантия и водозащита.
        public Watch(string name, decimal price, Manufacturer manufacturer,
                     string mechanism, int warrantyMonths, bool isWaterproof)
            : base(name, price, manufacturer)
        {
            Mechanism = Guard.NotEmpty(mechanism, nameof(mechanism));
            WarrantyMonths = Guard.InRange(warrantyMonths, 0, MaxWarrantyMonths, nameof(warrantyMonths));
            IsWaterproof = isWaterproof;
        }

        // Тип механизма: кварцевый, механический и т. п.
        public string Mechanism { get; }

        // Гарантия, месяцев.
        public int WarrantyMonths { get; }

        // Есть ли защита от воды.
        public bool IsWaterproof { get; }

        // Категория для вывода.
        public override string Category => "Часы";

        // Как хранить часы: без водозащиты их надо беречь ещё и от влаги.
        public override string GetStorageConditions()
        {
            return IsWaterproof
                ? "беречь от ударов и сильных магнитных полей"
                : "беречь от влаги, ударов и сильных магнитных полей";
        }

        // К описанию добавляет механизм, гарантию и водозащиту.
        public override string ToString()
        {
            return base.ToString()
                + $"; механизм: {Mechanism}; гарантия {WarrantyMonths} мес.; водозащита: {(IsWaterproof ? "есть" : "нет")}";
        }
    }
}
