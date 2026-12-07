using System.Collections;

namespace Lab2.Part1
{
    /* Очередь целых чисел: кто первым встал, тот первым и выходит.
       Новые элементы встают в конец, забираем всегда из начала.
       Что делают операции (вариант 5):
       – q + x — ставит x в конец очереди;
       – --q — убирает первый элемент;
       – if (q) — истина, если очередь пустая;
       – a < b — переписывает b в a, отсортировав по убыванию;
       – int n = q — даёт число элементов в очереди. */
    public class Queue : IEnumerable<int>
    {
        // Элементы храним в связном списке: так добавить в конец
        // и убрать из начала можно сразу, не сдвигая остальные.
        private readonly LinkedList<int> _items;

        // Создаёт очередь из перечисленных чисел, например new Queue(4, 9, 1).
        // Если чисел нет, как в new Queue(), получится пустая очередь.
        public Queue(params int[] items)
        {
            ArgumentNullException.ThrowIfNull(items);
            _items = new LinkedList<int>(items);
        }

        // Делает отдельную копию другой очереди:
        // если менять копию, оригинал не изменится.
        public Queue(Queue other)
        {
            ArgumentNullException.ThrowIfNull(other);
            _items = new LinkedList<int>(other._items);
        }

        // Сколько элементов в очереди.
        public int Count => _items.Count;

        // Пустая ли очередь.
        public bool IsEmpty => _items.Count == 0;

        /* Позволяет читать элемент по номеру, как в массиве: q[0] — первый.
           Записывать так нельзя, чтобы не ломать порядок очереди.
           Неверный номер вызовет ошибку ArgumentOutOfRangeException. */
        public int this[int index] => _items.ElementAt(index);

        // Ставит элемент в конец очереди.
        public void Enqueue(int item)
        {
            _items.AddLast(item);
        }

        // Забирает первый элемент и возвращает его.
        // Если очередь пустая, будет ошибка InvalidOperationException.
        public int Dequeue()
        {
            int head = Peek();
            _items.RemoveFirst();
            return head;
        }

        // Показывает первый элемент, но не убирает его.
        // Если очередь пустая, будет ошибка InvalidOperationException.
        public int Peek()
        {
            return _items.First?.Value ?? throw new InvalidOperationException("Очередь пуста.");
        }

        // q + x: возвращает новую очередь, в конце которой стоит x.
        // Сама очередь q при этом не меняется.
        public static Queue operator +(Queue queue, int item)
        {
            ArgumentNullException.ThrowIfNull(queue);

            var result = new Queue(queue);
            result.Enqueue(item);
            return result;
        }

        /* --q: возвращает новую очередь без первого элемента, а C# сам
           записывает её обратно в q. Если очередь пустая, будет ошибка
           InvalidOperationException. */
        public static Queue operator --(Queue queue)
        {
            ArgumentNullException.ThrowIfNull(queue);

            var result = new Queue(queue);
            result.Dequeue();
            return result;
        }

        // Позволяет писать if (q), while (q) и q ? a : b.
        // По заданию условие истинно, когда очередь пустая.
        public static bool operator true(Queue? queue)
        {
            return queue is null || queue.IsEmpty;
        }

        // Пара к true: без неё C# не скомпилирует код.
        // Истина, когда в очереди что-то есть.
        public static bool operator false(Queue? queue)
        {
            return queue is not null && !queue.IsEmpty;
        }

        /* a < b: переписывает в очередь a все элементы b, отсортировав
           их по убыванию. Старое содержимое a пропадает, b не меняется.
           Знак как бы «указывает», в какую очередь копируем. */
        public static Queue operator <(Queue target, Queue source)
        {
            CopySortedDescending(source, target);
            return target;
        }

        // Пара к «<»: без неё C# не скомпилирует код.
        // a > b копирует a в b, то есть делает то же, что b < a.
        public static Queue operator >(Queue source, Queue target)
        {
            CopySortedDescending(source, target);
            return target;
        }

        /* Позволяет писать int n = q и получать число элементов.
           Осторожно: из-за этого компилируется и q1 + q2 — в конец q1
           добавится число элементов q2, а не сами элементы. */
        public static implicit operator int(Queue? queue)
        {
            return queue?.Count ?? 0;
        }

        // Позволяет перебирать очередь в foreach от первого элемента к последнему.
        public IEnumerator<int> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        // Старый вариант того же перебора, его требует интерфейс IEnumerable.
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // Выводит очередь в виде [4, 9, 1], а пустую — как [].
        public override string ToString()
        {
            return "[" + string.Join(", ", _items) + "]";
        }

        // Общая часть операций < и >: переписывает source в target по убыванию.
        private static void CopySortedDescending(Queue source, Queue target)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(target);

            // Сначала запоминаем отсортированную копию: source и target
            // могут быть одной и той же очередью (q < q).
            int[] sorted = source._items.OrderByDescending(item => item).ToArray();

            target._items.Clear();
            foreach (int item in sorted)
            {
                target._items.AddLast(item);
            }
        }
    }
}
