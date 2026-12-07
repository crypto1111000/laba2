namespace Lab2.Part2
{
    // Общие проверки значений. Если значение неправильное, бросается
    // исключение, и объект не получит плохие данные.
    internal static class Guard
    {
        // Проверяет, что строка не пустая и не из одних пробелов, и возвращает
        // её без пробелов по краям. Иначе — ошибка ArgumentException.
        internal static string NotEmpty(string? value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Значение не может быть пустым.", paramName);
            }

            return value.Trim();
        }

        /* Проверяет, что значение лежит между min и max (включительно),
           и возвращает его. Иначе — ошибка ArgumentOutOfRangeException.
           Работает с любым сравнимым типом: и с int, и с decimal. */
        internal static T InRange<T>(T value, T min, T max, string paramName)
            where T : IComparable<T>
        {
            if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
            {
                throw new ArgumentOutOfRangeException(
                    paramName, value, $"Допустимый диапазон: [{min}; {max}].");
            }

            return value;
        }
    }
}
