using System.Globalization;
using System.Text;
using Lab2.Part1;
using Lab2.Part2;

namespace Lab2
{
    // Главный класс: с него программа начинается.
    public static class Program
    {
        // Точка входа. Без аргументов показывает обе части,
        // с аргументом 1 или 2 — только одну из них.
        private static void Main(string[] args)
        {
            // Чтобы русские буквы в консоли отображались правильно.
            Console.OutputEncoding = Encoding.UTF8;

            // Числа и даты всегда в русском формате (1 450,00 и 22.11.2026),
            // какие бы настройки ни стояли на компьютере.
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

            string part = args.Length > 0 ? args[0] : string.Empty;

            if (part != "2")
            {
                QueueDemo.Run();
            }

            if (part.Length == 0)
            {
                Console.WriteLine();
            }

            if (part != "1")
            {
                GoodsDemo.Run();
            }
        }
    }
}
