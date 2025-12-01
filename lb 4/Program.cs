using System;
using System.Diagnostics;
using System.Linq;

namespace lb_4
{
    class Program
    {
        static void Main(string[] args)
        {
            // Генерация случайных данных
            int arraySize = 1000000;
            int[] numbers = GenerateRandomArray(arraySize);

            // Сортировка массива (бинарный поиск требует сортировки)
            Array.Sort(numbers);

            // Выбор случайного элемента для поиска
            Random rand = new Random();
            int target = numbers[rand.Next(0, arraySize)];

            Console.WriteLine($"Размер массива: {arraySize}");
            Console.WriteLine($"Искомый элемент: {target}\n");

            // Тестирование бинарного поиска
            Stopwatch sw = Stopwatch.StartNew();
            int binaryResult = BinarySearch(numbers, target);
            sw.Stop();
            Console.WriteLine($"Бинарный поиск:");
            Console.WriteLine($"  Индекс: {binaryResult}");
            Console.WriteLine($"  Время: {sw.ElapsedTicks} тиков");

            // Тестирование стандартного поиска (Array.IndexOf)
            sw.Restart();
            int standardResult = Array.IndexOf(numbers, target);
            sw.Stop();
            Console.WriteLine($"\nСтандартный поиск (Array.IndexOf):");
            Console.WriteLine($"  Индекс: {standardResult}");
            Console.WriteLine($"  Время: {sw.ElapsedTicks} тиков");

            // Сравнение
            Console.WriteLine($"\nБинарный поиск быстрее в {sw.ElapsedTicks / (double)sw.ElapsedTicks:F1} раза");
        }

        /// <summary>
        /// Генерирует массив случайных чисел
        /// </summary>
        static int[] GenerateRandomArray(int size)
        {
            Random rand = new Random();
            int[] array = new int[size];

            for (int i = 0; i < size; i++)
            {
                array[i] = rand.Next(0, size * 10); // Числа от 0 до size*10
            }

            return array;
        }

        /// <summary>
        /// Реализация бинарного поиска
        /// Алгоритм:
        /// 1. Находим средний элемент массива
        /// 2. Если он равен искомому - возвращаем индекс
        /// 3. Если искомый меньше - ищем в левой половине
        /// 4. Если искомый больше - ищем в правой половине
        /// 5. Повторяем пока не найдем или границы не сойдутся
        /// Сложность: O(log n)
        /// </summary>
        static int BinarySearch(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2; // Предотвращает переполнение

                if (array[middle] == target)
                {
                    return middle; // Элемент найден
                }
                else if (array[middle] < target)
                {
                    left = middle + 1; // Ищем в правой половине
                }
                else
                {
                    right = middle - 1; // Ищем в левой половине
                }
            }

            return -1; // Элемент не найден
        }
    }
}