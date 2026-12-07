namespace Lab2.Part2
{
    // Скоропортящийся товар — всё, у чего есть срок годности.
    // Этот интерфейс реализуют продукты и цветы.
    public interface IPerishable
    {
        // Когда товар изготовлен (у цветов — когда их срезали).
        DateOnly ProducedOn { get; }

        // Сколько дней товар годен.
        int ShelfLifeDays { get; }

        // Последний день, когда товар ещё годен.
        DateOnly ExpirationDate { get; }

        // Истёк ли срок годности к указанной дате.
        bool IsExpired(DateOnly date);
    }
}
