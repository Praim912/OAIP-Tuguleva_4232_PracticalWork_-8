using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAIP_Practika_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FilmDistribution<CopyMovie> movieCopies = new FilmDistribution<CopyMovie>();

            movieCopies.Add(new CopyMovie(1, "Интерстеллар", "Blu-ray", DateTime.Now.AddDays(7), "Отличное"));
            movieCopies.Add(new CopyMovie(2, "Матрица", "DVD", DateTime.Now.AddDays(5), "Удовлетворительное"));
            movieCopies.Add(new CopyMovie(3, "Аватар", "Blu-ray", DateTime.Now.AddDays(10), "Отличное"));

            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("Меню Кинопроката");
                Console.WriteLine("1. Добавить копию фильма");
                Console.WriteLine("2. Вставить копию на позицию");
                Console.WriteLine("3. Добавить список копий");
                Console.WriteLine("4. Вставить список на позицию");
                Console.WriteLine("5. Удалить копию по индексу");
                Console.WriteLine("6. Удалить последнюю копию");
                Console.WriteLine("7. Удалить диапазон копий");
                Console.WriteLine("8. Очистить список");
                Console.WriteLine("9. Получить копию по индексу");
                Console.WriteLine("10. Вывести все копии");
                Console.WriteLine("11. Найти копию по условию");
                Console.WriteLine("12. Отсортировать копии (0 - по убыванию, 1 - по возрастанию)");
                Console.WriteLine("13. Перевернуть список");
                Console.WriteLine("14. Удалить дубликаты");
                Console.WriteLine("0. Выйти");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CopyMovie.AddMovieCopy(movieCopies);
                        break;
                    case "2":
                        CopyMovie.InsertMovieCopy(movieCopies);
                        break;
                    case "3":
                        CopyMovie.AddRangeMovieCopies(movieCopies);
                        break;
                    case "4":
                        CopyMovie.InsertRangeMovieCopies(movieCopies);
                        break;
                    case "5":
                        CopyMovie.RemoveAtMovieCopy(movieCopies);
                        break;
                    case "6":
                        movieCopies.RemoveLast();
                        Console.WriteLine("Последняя копия удалена.");
                        break;
                    case "7":
                        CopyMovie.RemoveRangeMovieCopies(movieCopies);
                        break;
                    case "8":
                        movieCopies.Clear();
                        Console.WriteLine("Список копий очищен.");
                        break;
                    case "9":
                        CopyMovie.GetMovieCopyByIndex(movieCopies);
                        break;
                    case "10":
                        movieCopies.Print();
                        break;
                    case "11":
                        CopyMovie.FindMovieCopy(movieCopies);
                        break;
                    case "12":
                        CopyMovie.SortMovieCopies(movieCopies);
                        break;
                    case "13":
                        movieCopies.Reverse();
                        Console.WriteLine("Список перевёрнут.");
                        break;
                    case "14":
                        movieCopies.Distinct();
                        Console.WriteLine("Дубликаты удалены.");
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
    }
}
