namespace Lab2.Part1
{
    // Методы расширения: добавляют «свои» методы к string и Queue,
    // не меняя сами эти типы.
    public static class Extensions
    {
        // Ищет первую точку в строке и возвращает её номер (считая с нуля).
        // Если точки нет, возвращает -1.
        public static int IndexOfFirstDot(this string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            return text.IndexOf('.');
        }

        // Возвращает последний элемент очереди, саму очередь не меняет.
        // Если очередь пустая, будет ошибка InvalidOperationException.
        public static int LastElement(this Queue queue)
        {
            ArgumentNullException.ThrowIfNull(queue);

            if (queue.IsEmpty)
            {
                throw new InvalidOperationException("Очередь пуста: последнего элемента нет.");
            }

            return queue[queue.Count - 1];
        }
    }
}
