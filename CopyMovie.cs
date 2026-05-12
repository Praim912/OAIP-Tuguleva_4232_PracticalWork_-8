using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OAIP_Practika_8
{
    public class CopyMovie
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public DateTime RentalPeriodEnd { get; set; }
        public string Condition { get; set; }

        public CopyMovie(int id, string title, string format, DateTime rentalPeriodEnd, string condition)
        {
            ID = id;
            Title = title;
            Format = format;
            RentalPeriodEnd = rentalPeriodEnd;
            Condition = condition;
        }

        public override string ToString()
        {
            return $"ID: {ID}, Название: {Title}, Формат: {Format}, Срок аренды: {RentalPeriodEnd}, Состояние: {Condition}";
        }

        public static void AddMovieCopy(FilmDistribution<CopyMovie> list)
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Название: ");
            string title = Console.ReadLine();
            Console.Write("Формат (Blu-ray/DVD): ");
            string format = Console.ReadLine();
            Console.Write("Срок аренды (дд.мм.гггг): ");
            DateTime rentalPeriodEnd = DateTime.Parse(Console.ReadLine());
            Console.Write("Состояние: ");
            string condition = Console.ReadLine();

            list.Add(new CopyMovie(id, title, format, rentalPeriodEnd, condition));
            Console.WriteLine("Копия добавлена.");
        }

        public static void InsertMovieCopy(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Позиция для вставки: ");
            int index = int.Parse(Console.ReadLine());

            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Название: ");
            string title = Console.ReadLine();
            Console.Write("Формат (Blu-ray/DVD): ");
            string format = Console.ReadLine();
            Console.Write("Срок аренды (дд.мм.гггг): ");
            DateTime rentalPeriodEnd = DateTime.Parse(Console.ReadLine());
            Console.Write("Состояние: ");
            string condition = Console.ReadLine();

            list.Insert(index, new CopyMovie(id, title, format, rentalPeriodEnd, condition));
            Console.WriteLine("Копия вставлена.");
        }

        public static void AddRangeMovieCopies(FilmDistribution<CopyMovie> list)
        {
            Console.WriteLine("Введите количество копий для добавления:");
            int count = int.Parse(Console.ReadLine());
            FilmDistribution<CopyMovie> tempList = new FilmDistribution<CopyMovie>();

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Копия {i + 1}:\nID: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Название: ");
                string title = Console.ReadLine();
                Console.Write("Формат (Blu-ray/DVD): ");
                string format = Console.ReadLine();
                Console.Write("Срок аренды (дд.мм.гггг): ");
                DateTime rentalPeriodEnd = DateTime.Parse(Console.ReadLine());
                Console.Write("Состояние: ");
                string condition = Console.ReadLine();

                tempList.Add(new CopyMovie(id, title, format, rentalPeriodEnd, condition));
            }

            list.AddRange(tempList);
            Console.WriteLine($"{count} копий добавлено.");
        }

        public static void InsertRangeMovieCopies(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Позиция для вставки: ");
            int index = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите количество копий для вставки:");
            int count = int.Parse(Console.ReadLine());
            FilmDistribution<CopyMovie> tempList = new FilmDistribution<CopyMovie>();

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Копия {i + 1}:\nID: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Название: ");
                string title = Console.ReadLine();
                Console.Write("Формат (Blu-ray/DVD): ");
                string format = Console.ReadLine();
                Console.Write("Срок аренды (дд.мм.гггг): ");
                DateTime rentalPeriodEnd = DateTime.Parse(Console.ReadLine());
                Console.Write("Состояние: ");
                string condition = Console.ReadLine();

                tempList.Add(new CopyMovie(id, title, format, rentalPeriodEnd, condition));
            }

            list.InsertRange(index, tempList);
            Console.WriteLine($"{count} копий вставлено.");
        }

        public static void RemoveAtMovieCopy(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Индекс удаляемой копии: ");
            int index = int.Parse(Console.ReadLine());

            try
            {
                list.RemoveAt(index);
                Console.WriteLine("Копия удалена.");
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }

        public static void RemoveRangeMovieCopies(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Начальный индекс диапазона: ");
            int firstIndex = int.Parse(Console.ReadLine());
            Console.Write("Конечный индекс диапазона: ");
            int secondIndex = int.Parse(Console.ReadLine());

            try
            {
                list.RemoveRange(firstIndex, secondIndex);
                Console.WriteLine("Диапазон копий удалён.");
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }

        public static void GetMovieCopyByIndex(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Индекс копии для получения: ");
            int index = int.Parse(Console.ReadLine());

            try
            {
                CopyMovie copy = list.Get(index);
                Console.WriteLine($"ID: {copy.ID}, Название: {copy.Title}, Формат: {copy.Format}, " +
                    $"Срок аренды: {copy.RentalPeriodEnd}, Состояние: {copy.Condition}");
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
        }

        public static void FindMovieCopy(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Введите название фильма для поиска: ");
            string searchTitle = Console.ReadLine();

            Predicate<CopyMovie> match = copy => copy.Title.Contains(searchTitle);
            CopyMovie foundCopy = list.Find(match);

            if (foundCopy != null)
            {
                Console.WriteLine($"Найденная копия: ID: {foundCopy.ID}, Название: {foundCopy.Title}, " +
                    $"Формат: {foundCopy.Format}, Срок аренды: {foundCopy.RentalPeriodEnd}, " +
                    $"Состояние: {foundCopy.Condition}");
            }
            else
            {
                Console.WriteLine("Копия не найдена.");
            }
        }

        public static void SortMovieCopies(FilmDistribution<CopyMovie> list)
        {
            Console.Write("Введите 0 для сортировки по убыванию, 1 — по возрастанию: ");
            int sortOrder = int.Parse(Console.ReadLine());

            list.Sort(sortOrder);
            Console.WriteLine("Копии отсортированы.");
        }
    }
} 
