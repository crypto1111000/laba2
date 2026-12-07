using System.Globalization;

namespace Lab2.Part2
{
    /* Товар — общий предок всех классов части 2. Здесь собрано то, что есть
       у любого товара: название, цена и производитель. Класс абстрактный:
       просто «товар» создать нельзя, только конкретный — торт, часы и т. д. */
    public abstract class Goods
    {
        // Самая большая цена, которую можно задать, руб.
        public const decimal MaxPrice = 10_000_000m;

        // Русский формат чисел и дат для вывода: 1 450,00 и 22.11.2026.
        protected static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        // Название товара. Меняется только через свойство Name.
        private string _name = string.Empty;

        // Цена товара в рублях. Меняется только через свойство Price.
        private decimal _price;

        // Общая часть конструкторов: наследники вызывают её через base(...).
        // Без производителя товар создать нельзя.
        protected Goods(string name, decimal price, Manufacturer manufacturer)
        {
            Name = name;
            Price = price;
            Manufacturer = manufacturer ?? throw new ArgumentNullException(nameof(manufacturer));
        }

        // Название товара. Пробелы по краям убираются,
        // а пустое название вызовет ошибку ArgumentException.
        public string Name
        {
            get => _name;
            set => _name = Guard.NotEmpty(value, nameof(Name));
        }

        /* Цена в рублях. За что именно — решает наследник: у торта за кг,
           у цветов за стебель, у остальных за штуку. Отрицательная цена
           вызовет ошибку ArgumentOutOfRangeException. */
        public decimal Price
        {
            get => _price;
            set => _price = Guard.InRange(value, 0m, MaxPrice, nameof(Price));
        }

        // Производитель. Товар «содержит» производителя — это композиция.
        public Manufacturer Manufacturer { get; }

        // Название категории: «Торт», «Часы» и т. д.
        // Каждый наследник обязан задать своё (abstract).
        public abstract string Category { get; }

        // Как хранить товар. У каждого вида свои условия,
        // поэтому метод абстрактный.
        public abstract string GetStorageConditions();

        // Сколько заплатить за покупку. Обычно это просто цена, но торт
        // и цветы считают по-своему и переопределяют метод (virtual).
        public virtual decimal GetFinalPrice()
        {
            return Price;
        }

        /* Описание товара одной строкой: категория, класс, название,
           производитель и цены. Category и GetFinalPrice берутся из
           настоящего класса объекта, поэтому для торта будет «Торт». */
        public override string ToString()
        {
            return string.Format(
                Culture,
                "{0} ({1}): «{2}», {3}, цена {4:N2} руб., к оплате {5:N2} руб.",
                Category, GetType().Name, Name, Manufacturer, Price, GetFinalPrice());
        }
    }
}
