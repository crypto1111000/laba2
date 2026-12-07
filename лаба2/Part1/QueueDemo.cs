namespace Lab2.Part1
{
    // Показывает в консоли, как работают операции очереди и методы расширения.
    public static class QueueDemo
    {
        // Выполняет все примеры по очереди и печатает результат каждого.
        public static void Run()
        {
            Console.WriteLine("=== Часть 1. Класс Queue: перегруженные операции и методы расширения ===");

            var q1 = new Queue(4, 9, 1);
            Console.WriteLine($"Конструктор     q1 = new Queue(4, 9, 1)      -> q1 = {q1}");

            q1 = q1 + 7;
            Console.WriteLine($"Операция +      q1 = q1 + 7                  -> q1 = {q1}");

            q1 += 3;
            Console.WriteLine($"Операция +=     q1 += 3                      -> q1 = {q1}");

            Console.WriteLine($"Индексатор      q1[0], q1[4]                 -> {q1[0]}, {q1[4]}");

            int head = q1.Peek();
            --q1;
            Console.WriteLine($"Операция --     --q1 (извлечён {head})            -> q1 = {q1}");

            int power = q1;
            Console.WriteLine($"Неявный int     int power = q1               -> {power}");

            var empty = new Queue();
            Console.WriteLine($"Операция true   q1 ? \"пуста\" : \"не пуста\"    -> {(q1 ? "пуста" : "не пуста")}");
            // Здесь срабатывает operator true: условие истинно,
            // потому что очередь пустая.
            if (empty)
            {
                Console.WriteLine("Операция true   if (new Queue()) ...         -> пуста");
            }

            var q2 = new Queue(100);
            // Результат операции нам не нужен, поэтому отбрасываем его через _.
            _ = q2 < q1;
            Console.WriteLine($"Операция <      q2 = {{100}}; q2 < q1          -> q2 = {q2}, q1 = {q1}");

            var q3 = new Queue();
            _ = q1 > q3;
            Console.WriteLine($"Операция >      q3 = {{}}; q1 > q3             -> q3 = {q3}");

            const string fileName = "lab.final.docx";
            Console.WriteLine($"Расширение      \"{fileName}\".IndexOfFirstDot()  -> {fileName.IndexOfFirstDot()}");
            Console.WriteLine($"Расширение      \"без точки\".IndexOfFirstDot()       -> {"без точки".IndexOfFirstDot()}");
            Console.WriteLine($"Расширение      q1.LastElement()             -> {q1.LastElement()}");

            // Из пустой очереди извлечь нечего: ловим ошибку и печатаем её.
            try
            {
                --empty;
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine($"Ошибка          --(пустая очередь)           -> {exception.GetType().Name}: {exception.Message}");
            }
        }
    }
}
