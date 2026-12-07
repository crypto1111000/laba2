namespace Lab2.Part2
{
    // Производитель. Он хранится внутри каждого товара — это композиция:
    // товар не «является» производителем, а «имеет» его.
    public class Manufacturer
    {
        // Создаёт производителя. Пустое название или страна вызовут ошибку.
        public Manufacturer(string name, string country)
        {
            Name = Guard.NotEmpty(name, nameof(name));
            Country = Guard.NotEmpty(country, nameof(country));
        }

        // Название производителя.
        public string Name { get; }

        // Страна производителя.
        public string Country { get; }

        // Выводит производителя как «Название (Страна)».
        public override string ToString()
        {
            return $"{Name} ({Country})";
        }
    }
}
