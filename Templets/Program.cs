using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace templets 
{
    class Program
    {
        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("Выбор задания для просмотра:");
                Console.WriteLine("1ое задание (arrayList)");
                Console.WriteLine("2ое задание (встроенный тип данных в коллекциях общего типа)");
                Console.WriteLine("3ье задание (пользовательский тип данных в коллекциях общего типа)");
                Console.WriteLine("4ое задание (наблюдаемая коллекция)");
                Console.WriteLine("5 Выход");

                Console.Write("Ваш выбор (цифра 1-5): ");
                string? str = Console.ReadLine();
                switch (str)
                {
                    case "1":
                        ArrayListTest();
                        break;
                    case "2":
                        TempletsTest();
                        break;
                    case "3":
                        TempletsUserTypeTest();
                        break;
                    case "4":
                        ObservableCollectionTest();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("\nнет, неа, не-ет\n");
                        continue;
                }

                Console.WriteLine("Нажмите любую клавишу на клавиатуре для выхода в меню...");
                Console.ReadKey();
                Console.Clear();
            }
            
        }

        // 1ое задание (тест ArrayList)
        public static void ArrayListTest()
        {
            Console.WriteLine("\nТестируем ArrayList\n");


            Random rand = new Random();
            ArrayList list = new ArrayList();

            // добавляем пять случайных чисел
            for (int i = 0; i < 5; i++)
                list.Add(rand.NextInt64(1, 100));


            list.Add("Пицца"); // добавляем строку
            list.RemoveAt(2); //удаляем 3-й элемент

            // выводим информацию о коллекции
            Console.WriteLine($"Количество элементов: {list.Count}");

            Console.WriteLine("\nЭлементы необощенной коллекции:");
            foreach (var item in list)
                Console.WriteLine(item);

            // производим поиск заданного значения
            Console.WriteLine($"\nПервое вхождение слова \"пицца\": {list.IndexOf("Пицца")}"); ;
        }

        // 2ое задание (тест Queue и List)
        public static void TempletsTest()
        {
            Console.WriteLine("\nТестируем коллекции с обобщенными типами");

            Random rand = new Random();
            Queue<int> queue = new Queue<int> { };

            // Добавляем 5 элементов в очередь
            for (int i = 0; i < 5; i++)
                queue.Enqueue(rand.Next(1, 100));

            // Вывод содержимого очереди
            Console.WriteLine("\nЭлементы очереди: ");
            foreach (var item in queue)
                Console.WriteLine(item);

            // удаление n элементов
            int coutDel = rand.Next(1, queue.Count + 1);
            Console.WriteLine($"\nИз очереди удалится {coutDel} элемент(а)(ов)");
            for (int i = 0; i < coutDel; i++)
                queue.Dequeue();

            Console.WriteLine("\nОчередь после удаления: ");
            foreach (var item in queue)
                Console.WriteLine(item);

            // Различные варианты добавления чисел в очередь

            // обычный метод для добавления эл-ов в очередь
            queue.Enqueue(2);

            // добавление из массива
            int[] values = { 5, 6, 7 };
            foreach (int v in values) queue.Enqueue(v);

            Console.WriteLine("\nОчередь после добавления различных элементов: ");
            foreach (var item in queue) Console.WriteLine(item);


            // работа со второй коллекцией
            List<int> numbers = new List<int>(queue);

            Console.WriteLine("\nСписок: ");
            foreach (var item in numbers) Console.WriteLine(item);

            // поиск значения
            Console.WriteLine($"\nПервое вхождение  \"2\": {numbers.IndexOf(2) + 1} позиция");
        }

        // 3е задание (тест Queue<Appliance> и List<Appliance>)
        public static void TempletsUserTypeTest()
        {
            Console.WriteLine("\nТестируем коллекции с обобщенными типами с пользовательским классом");


            Random rand = new Random();
            Queue<Appliance> appsQueue = new Queue<Appliance> { };

            // Добавляем 5 элементов в очередь
            appsQueue.Enqueue(new Appliance(new Appliance.Info("B Brand", "C Model", 15000, Color.White)));
            appsQueue.Enqueue(new Appliance(new Appliance.Info("N Brand", "K Model", 65000, Color.Blue)));
            appsQueue.Enqueue(new Appliance(new Appliance.Info("A Brand", "C Model", 34000, Color.Red)));
            appsQueue.Enqueue(new Appliance(new Appliance.Info("B Brand", "C Model", 73000, Color.Green)));
            appsQueue.Enqueue(new Appliance(new Appliance.Info("A Brand", "B Model", 42000, Color.Black)));

            // Вывод содержимого очереди
            Console.WriteLine("\nЭлементы очереди: ");
            foreach (Appliance item in appsQueue) item.PrintInfo();

            // удаление n элементов
            int coutDel = rand.Next(1, appsQueue.Count + 1);
            Console.WriteLine($"\nИз очереди удалится {coutDel} элемент(а)(ов)");
            for (int i = 0; i < coutDel; i++)
                appsQueue.Dequeue();

            Console.WriteLine("\nОчередь после удаления: ");
            foreach (var item in appsQueue) item.PrintInfo();

            // Различные варианты добавления техники в очередь

            // обычный метод для добавления эл-ов в очередь
            appsQueue.Enqueue(new Appliance(new Appliance.Info("K Brand", "L Model", 24000, Color.White)));

            // добавление из массива
            Appliance[] values = {
                new Appliance(new Appliance.Info("A Brand", "N Model", 15000, Color.White)),
                new Appliance(new Appliance.Info("B Brand", "B Model", 26000, Color.Black)),
                new Appliance(new Appliance.Info("B Brand", "A Model", 9000, Color.Pink))
            };
            foreach (Appliance v in values) appsQueue.Enqueue(v);

            Console.WriteLine("\nОчередь после добавления различных элементов: ");
            foreach (var item in appsQueue) item.PrintInfo();

            // работа со второй коллекцией (используем интерфейс IClonable)
            List<Appliance> appsList = appsQueue.Select(app => (Appliance)app.Clone()).ToList();

            Console.WriteLine("\nСписок (новая коллекция) техники: ");
            foreach (var item in appsList) item.PrintInfo();

            Appliance appToSearch = appsList[rand.Next(0, appsList.Count + 1)];

            // поиск значения
            Console.WriteLine($"\nПервое вхождение прибора");
            appToSearch.PrintInfo();
            Console.WriteLine($"{appsList.IndexOf(appToSearch) + 1} позиция");

            // сортировка по цене
            appsList.Sort();

            // Вывод содержимого списка
            Console.WriteLine("\nЭлементы списка техники после сортировки по цене: ");
            foreach (var item in appsList) item.PrintInfo();

            // сортировка по бренду и модели
            appsList.Sort(new Appliance.ApplianceBrandModelComparer());

            // Вывод содержимого списка
            Console.WriteLine("\nЭлементы списка техники после сортировки по названию: ");
            foreach (var item in appsList) item.PrintInfo();
        }

        // 4ое задание (наблюдаемая коллекция)
        public static void ObservableCollectionTest()
        {
            Console.WriteLine("\nТестируем наблюдаемую коллекцию");
            Random rand = new Random();

            // создаем наблюдаемую коллекцию
            ObservableCollection<Appliance> apps = new ObservableCollection<Appliance>();

            // подписываем коллекцию на событие изменения и определяем реакцию
            apps.CollectionChanged += (sender, e) => NotifyAboutChange(e);

            // локальная функция для уведомления об изменениях
            void NotifyAboutChange(NotifyCollectionChangedEventArgs e) {
                Console.WriteLine($"Коллекция изменилась! Действие: {e.Action}");
            }

            // Добавляем 5 элементов
            apps.Add(new Appliance(new Appliance.Info("B Brand", "C Model", 15000, Color.White)));
            apps.Add(new Appliance(new Appliance.Info("N Brand", "K Model", 65000, Color.Blue)));
            apps.Add(new Appliance(new Appliance.Info("A Brand", "C Model", 34000, Color.Red)));
            apps.Add(new Appliance(new Appliance.Info("B Brand", "C Model", 73000, Color.Green)));
            apps.Add(new Appliance(new Appliance.Info("A Brand", "B Model", 42000, Color.Black)));

            Console.WriteLine("\nСодержимое коллекции:");
            foreach (var item in apps) item.PrintInfo();

            // удаление n элементов
            int coutDel = rand.Next(1, apps.Count + 1);
            Console.WriteLine($"\nИз очереди удалится {coutDel} элемент(а)(ов)");
            for (int i = 0; i < coutDel; i++)
                apps.RemoveAt(rand.Next(0, apps.Count));

            Console.WriteLine("\nОчередь после удаления: ");
            foreach (var item in apps) item.PrintInfo();
        }
    }
}
