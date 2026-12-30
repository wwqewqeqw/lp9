//31.12
//using System; // Подключаем базовое пространство имен для работы с консолью (Console) и базовыми классами (EventArgs)

//namespace AuctionSimulation
//{
//    // 1. КЛАСС ДАННЫХ СОБЫТИЯ (EventArgs)
//    // Наследуемся от стандартного класса EventArgs — это общепринятый стандарт в C# для передачи данных в событиях.
//    public class BidEventArgs : EventArgs
//    {
//        // Свойства только для чтения (get), чтобы подписчики могли узнать детали, но не могли их случайно изменить
//        public string LotName { get; }    // Название лота
//        public Bidder Bidder { get; }     // Ссылка на участника, который сделал ставку
//        public decimal NewPrice { get; }  // Сумма новой ставки

//        // Конструктор заполняет все свойства при создании объекта события
//        public BidEventArgs(string lotName, Bidder bidder, decimal newPrice)
//        {
//            LotName = lotName;
//            Bidder = bidder;
//            NewPrice = newPrice;
//        }
//    }

//    // 2. КЛАСС-ИЗДАТЕЛЬ (Publisher)
//    // Отвечает за хранение состояния лота, прием ставок и оповещение подписчиков.
//    public class AuctionLot
//    {
//        public string Name { get; }                       // Название лота (задается один раз при создании)
//        public decimal CurrentPrice { get; private set; } // Текущая цена (читать могут все, менять — только сам класс лота)
//        public Bidder? CurrentLeader { get; private set; } // Текущий лидер торгов (знак '?' означает, что в начале торгов лидера нет, т.е. null)

//        // Объявляем событие изменения цены.
//        // EventHandler<BidEventArgs> — стандартный делегат C#, требующий от подписчика метод вида: void Method(object? sender, BidEventArgs e)
//        public event EventHandler<BidEventArgs>? PriceChanged;

//        // Конструктор лота: задаем название и начальную цену
//        public AuctionLot(string name, decimal startingPrice)
//        {
//            Name = name;
//            CurrentPrice = startingPrice;
//        }

//        // Публичный метод для совершения ставки участником
//        public void PlaceBid(Bidder bidder, decimal newPrice)
//        {
//            // Выводим в консоль попытку сделать ставку (:C форматирует число как валюту, например 1 200,00 ₽)
//            Console.WriteLine($"\n[Аукцион] {bidder.Name} пытается сделать ставку {newPrice:C} на лот \"{Name}\"...");

//            // Проверяем правило аукциона: новая ставка обязана быть строго больше текущей
//            if (newPrice <= CurrentPrice)
//            {
//                Console.WriteLine($"[Отказ] Ставка {newPrice:C} от {bidder.Name} отклонена. Текущая цена: {CurrentPrice:C}.");
//                return; // Прерываем выполнение метода, цена не меняется, уведомления не отправляются
//            }

//            // Если проверка пройдена — обновляем состояние лота
//            CurrentPrice = newPrice;
//            CurrentLeader = bidder;
//            Console.WriteLine($"[Принято] Новая цена лота \"{Name}\": {CurrentPrice:C} (лидер: {bidder.Name}).");

//            // Запускаем механизм уведомления всех подписанных участников
//            OnPriceChanged(new BidEventArgs(Name, bidder, newPrice));
//        }

//        // Защищенный виртуальный метод для безопасного вызова события (стандартный паттерн в C#)
//        protected virtual void OnPriceChanged(BidEventArgs e)
//        {
//            // Оператор '?.' проверяет, есть ли хоть один подписчик (не равно ли событие null).
//            // Метод Invoke вызывает по очереди все подписанные методы участников, передавая им сам лот (this) и данные (e).
//            PriceChanged?.Invoke(this, e);
//        }
//    }

//    // 3. КЛАСС-ПОДПИСЧИК (Subscriber)
//    // Представляет участника аукциона, который следит за изменениями цены.
//    public class Bidder
//    {
//        public string Name { get; } // Имя участника

//        public Bidder(string name)
//        {
//            Name = name;
//        }

//        // Метод-обработчик события. Его параметры строго совпадают с требованиями EventHandler<BidEventArgs>.
//        public void OnPriceChanged(object? sender, BidEventArgs e)
//        {
//            // Проверяем, не является ли автором этой ставки сам текущий участник (this).
//            // Если ставку сделал он сам — выходим из метода, чтобы не уведомлять самого себя.
//            if (e.Bidder == this)
//                return;

//            // Если ставку сделал другой участник — выводим уведомление
//            Console.WriteLine($"   -> Уведомление для {Name}: участник {e.Bidder.Name} перебил ставку на \"{e.LotName}\"! Новая цена: {e.NewPrice:C}.");
//        }
//    }

//    // 4. ГЛАВНЫЙ КЛАСС ПРОГРАММЫ
//    class Program
//    {
//        static void Main()
//        {
//            // Создаем экземпляр лота (суффикс 'm' указывает, что число имеет точный денежный тип decimal)
//            var lot = new AuctionLot("Винтажные часы", 1000m);

//            // Создаем трех участников торгов
//            var alice = new Bidder("Алиса");
//            var bob = new Bidder("Боб");
//            var charlie = new Bidder("Чарли");

//            // Подписываем участников на событие лота с помощью оператора '+='
//            // Теперь при срабатывании PriceChanged будут вызываться методы OnPriceChanged всех троих
//            lot.PriceChanged += alice.OnPriceChanged;
//            lot.PriceChanged += bob.OnPriceChanged;
//            lot.PriceChanged += charlie.OnPriceChanged;

//            Console.WriteLine($"Торги начались! Лот: \"{lot.Name}\", стартовая цена: {lot.CurrentPrice:C}");

//            // Имитируем процесс торгов:
//            lot.PlaceBid(alice, 1200m);   // Ставка принята -> уведомления получат Боб и Чарли (Алиса проигнорирует свою ставку)
//            lot.PlaceBid(bob, 1100m);     // Отказ -> 1100 меньше 1200, событие не сработает
//            lot.PlaceBid(bob, 1500m);     // Ставка принята -> уведомления получат Алиса и Чарли
//            lot.PlaceBid(charlie, 2000m); // Ставка принята -> уведомления получат Алиса и Боб

//            // Демонстрация отписки от события с помощью оператора '-='
//            lot.PriceChanged -= alice.OnPriceChanged;
//            Console.WriteLine("\n[Система] Алиса покинула аукцион.");

//            // Делаем еще одну ставку: Алиса больше не подписана, поэтому уведомление получит только Чарли
//            lot.PlaceBid(bob, 2500m);
//        }
//    }
//}

//за 24.12 2 
//using System;    // Подключаем базовые классы для работы с консолью (Console) и преобразованием типов (int.TryParse)
//using System.IO; // Подключаем пространство имен для работы с файловой системой (класс File)

//namespace OrderRefactoring
//{
//    // 1. КЛАСС-СПЕЦИАЛИСТ ПО ВАЛИДАЦИИ
//    // Единственная обязанность: проверять корректность входных данных заказа.
//    public class OrderValidator
//    {
//        // Метод возвращает bool: true — если заказ корректен, false — если есть ошибки
//        public bool Validate(string? itemName, int quantity)
//        {
//            // Проверяем, не является ли название товара пустой строкой или null
//            if (string.IsNullOrEmpty(itemName))
//            {
//                Console.WriteLine("Ошибка: Название товара не может быть пустым.");
//                return false; // Валидация не пройдена
//            }

//            // Проверяем, что количество товара строго больше нуля
//            if (quantity <= 0)
//            {
//                Console.WriteLine("Ошибка: Количество должно быть больше нуля.");
//                return false; // Валидация не пройдена
//            }

//            // Если обе проверки успешно пройдены, сообщаем об этом и возвращаем true
//            Console.WriteLine("Заказ прошел валидацию.");
//            return true;
//        }
//    }

//    // 2. КЛАСС-СПЕЦИАЛИСТ ПО ХРАНЕНИЮ ДАННЫХ
//    // Единственная обязанность: сохранять информацию о заказе (в данном случае — в текстовый файл).
//    public class OrderRepository
//    {
//        // Поле хранит имя файла, куда будут записываться заказы
//        private readonly string _filePath;

//        // Конструктор позволяет задать имя файла (по умолчанию используется "order.txt")
//        public OrderRepository(string filePath = "order.txt")
//        {
//            _filePath = filePath;
//        }

//        // Метод записывает данные заказа в файл и выводит подтверждение в консоль
//        public void Save(string itemName, int quantity)
//        {
//            // Формируем строку и записываем её в файл (если файл уже есть, он перезапишется)
//            File.WriteAllText(_filePath, $"Товар: {itemName}, Количество: {quantity}");
//            Console.WriteLine("Заказ сохранен в файл.");
//        }
//    }

//    // 3. КЛАСС-СПЕЦИАЛИСТ ПО УВЕДОМЛЕНИЯМ
//    // Единственная обязанность: отправлять уведомления пользователю.
//    public class NotificationService
//    {
//        // Метод имитирует отправку email-сообщения клиенту
//        public void SendOrderConfirmation()
//        {
//            Console.WriteLine("Отправка email-уведомления: 'Ваш заказ принят'.");
//        }
//    }

//    // 4. КЛАСС-ОРКЕСТРАТОР (Дирижер)
//    // Единственная обязанность: управлять общим процессом обработки заказа, делегируя шаги специалистам.
//    public class OrderProcessor
//    {
//        // Приватные поля для хранения ссылок на классы-специалисты
//        private readonly OrderValidator _validator;
//        private readonly OrderRepository _repository;
//        private readonly NotificationService _notificationService;

//        // Внедряем зависимости через конструктор (Dependency Injection).
//        // Это делает класс гибким: при необходимости можно подменить реализацию любого специалиста.
//        public OrderProcessor(
//            OrderValidator validator,
//            OrderRepository repository,
//            NotificationService notificationService)
//        {
//            _validator = validator;
//            _repository = repository;
//            _notificationService = notificationService;
//        }

//        // Главный метод координации: порядок действий остался прежним, но вся логика вынесена в отдельные классы
//        public void ProcessOrder(string? itemName, int quantity)
//        {
//            // Шаг 1. Передаем данные валидатору. Если проверка не пройдена — прерываем выполнение
//            if (!_validator.Validate(itemName, quantity))
//            {
//                return;
//            }

//            // Шаг 2. Передаем проверенные данные репозиторию для сохранения
//            // Знак '!' подсказывает компилятору, что после успешной валидации itemName точно не null
//            _repository.Save(itemName!, quantity);

//            // Шаг 3. Даем команду сервису уведомлений оповестить клиента
//            _notificationService.SendOrderConfirmation();
//        }
//    }

//    // 5. ГЛАВНЫЙ КЛАСС ПРОГРАММЫ
//    class Program
//    {
//        static void Main()
//        {
//            // Создаем экземпляры всех специалистов
//            var validator = new OrderValidator();
//            var repository = new OrderRepository("order.txt");
//            var notificationService = new NotificationService();

//            // Передаем специалистов в главный класс-оркестратор
//            var orderProcessor = new OrderProcessor(validator, repository, notificationService);

//            // --- Сценарий 1: Обработка корректного заказа ---
//            Console.WriteLine("--- Обработка нового заказа ---");
//            Console.Write("Введите название товара: ");
//            string? validItem = Console.ReadLine(); // Считываем название (например, "Ноутбук")

//            Console.Write("Введите количество: ");
//            // Безопасно преобразуем введенный текст в целое число (если введут не число, вернется 0)
//            int.TryParse(Console.ReadLine(), out int validQuantity);

//            // Запускаем обработку первого заказа
//            orderProcessor.ProcessOrder(validItem, validQuantity);

//            Console.WriteLine(); // Пустая строка для визуального разделения в консоли

//            // --- Сценарий 2: Попытка обработки некорректного заказа ---
//            Console.WriteLine("--- Попытка обработки некорректного заказа ---");
//            Console.Write("Введите название товара: ");
//            string? invalidItem = Console.ReadLine(); // Считываем пустую строку (нажатие Enter)

//            Console.Write("Введите количество: ");
//            int.TryParse(Console.ReadLine(), out int invalidQuantity); // Считываем отрицательное число (например, -5)

//            // Запускаем обработку второго заказа (выполнение остановится на этапе валидации)
//            orderProcessor.ProcessOrder(invalidItem, invalidQuantity);
//        }
//    }
//}

//за 31.12 2
//using System;                    // Базовые классы (Console, Exception и др.)
//using System.Collections.Generic; // Коллекции (List<T>, IEnumerable<T>)
//using System.Linq;                // Методы LINQ для удобной работы с коллекциями (Select, ToList)
//using System.Reflection;          // Рефлексия (PropertyInfo) — позволяет автоматически получать имена и значения свойств любых объектов
//using System.Text.Json;           // Встроенный сериализатор JSON для красивого форматирования данных

//namespace StrategyDataExporter
//{
//    // 1. ИНТЕРФЕЙС СТРАТЕГИИ
//    // Определяет единый контракт для всех алгоритмов экспорта.
//    // Любой новый формат (XML, YAML и т.д.) должен реализовать этот интерфейс.
//    public interface IExportStrategy
//    {
//        void Export(IEnumerable<object> data);
//    }

//    // 2. КОНКРЕТНАЯ СТРАТЕГИЯ: ЭКСПОРТ В CSV
//    // Отвечает только за преобразование и вывод данных в формате CSV (значения через запятую).
//    public class CsvExportStrategy : IExportStrategy
//    {
//        public void Export(IEnumerable<object> data)
//        {
//            Console.WriteLine("Экспорт в формате CSV:");
//            Console.WriteLine("Экспортирую данные...");

//            // Преобразуем коллекцию в список, чтобы избежать повторного перебора и удобно проверить на пустоту
//            var items = data.ToList();
//            if (items.Count == 0)
//            {
//                Console.WriteLine("Нет данных для экспорта.");
//                return;
//            }

//            // Получаем список всех публичных свойств первого объекта (например, Name и Price) с помощью рефлексии.
//            // Это делает стратегию универсальной: она подойдет для любых классов, не только для Product.
//            PropertyInfo[] properties = items[0].GetType().GetProperties();

//            // Формируем и выводим заголовок таблицы CSV (имена свойств через запятую: "Name,Price")
//            string header = string.Join(",", properties.Select(p => p.Name));
//            Console.WriteLine(header);

//            // Проходим по каждому объекту в списке и выводим значения его свойств через запятую
//            foreach (var item in items)
//            {
//                string row = string.Join(",", properties.Select(p => p.GetValue(item)));
//                Console.WriteLine(row);
//            }
//        }
//    }

//    // 3. КОНКРЕТНАЯ СТРАТЕГИЯ: ЭКСПОРТ В JSON
//    // Отвечает только за преобразование и вывод данных в формате JSON-массива.
//    public class JsonExportStrategy : IExportStrategy
//    {
//        public void Export(IEnumerable<object> data)
//        {
//            Console.WriteLine("Экспорт в формате JSON:");
//            Console.WriteLine("Экспортирую данные...");

//            // Настраиваем параметры сериализации:
//            // WriteIndented = true добавляет переносы строк и отступы для читаемого вида
//            // Encoder = UnsafeRelaxedJsonEscaping позволяет корректно выводить кириллицу без кодирования в \uXXXX
//            var options = new JsonSerializerOptions
//            {
//                WriteIndented = true,
//                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
//            };

//            // Сериализуем коллекцию объектов в JSON-строку и выводим в консоль
//            string json = JsonSerializer.Serialize(data, options);
//            Console.WriteLine(json);
//        }
//    }

//    // 4. КЛАСС-КОНТЕКСТ (DataExporter)
//    // Управляет процессом экспорта. Он "закрыт" для изменений (код класса не нужно менять при добавлении новых форматов),
//    // но "открыт" для расширения через передачу новых объектов IExportStrategy.
//    public class DataExporter
//    {
//        // Приватное поле для хранения ссылки на текущую выбранную стратегию
//        private IExportStrategy _exportStrategy;

//        // Конструктор принимает начальную стратегию экспорта
//        public DataExporter(IExportStrategy initialStrategy)
//        {
//            _exportStrategy = initialStrategy;
//        }

//        // Метод позволяет динамически подменить алгоритм экспорта во время работы программы
//        public void SetStrategy(IExportStrategy newStrategy)
//        {
//            _exportStrategy = newStrategy;
//        }

//        // Метод делегирует выполнение экспорта текущей установленной стратегии
//        public void ExportData(IEnumerable<object> data)
//        {
//            _exportStrategy.Export(data);
//        }
//    }

//    // Вспомогательная модель данных для демонстрации работы программы
//    public class Product
//    {
//        public string Name { get; set; }
//        public decimal Price { get; set; }

//        public Product(string name, decimal price)
//        {
//            Name = name;
//            Price = price;
//        }
//    }

//    // 5. ГЛАВНЫЙ КЛАСС ПРОГРАММЫ
//    class Program
//    {
//        static void Main()
//        {
//            Console.WriteLine("--- Универсальный экспортер данных ---");

//            // Создаем тестовый список объектов для экспорта
//            var products = new List<Product>
//            {
//                new Product("Ноутбук", 1200),
//                new Product("Мышь", 25)
//            };

//            // Выводим исходные данные в консоль согласно примеру
//            Console.WriteLine("Данные для экспорта:");
//            foreach (var product in products)
//            {
//                Console.WriteLine($"- Продукт: {product.Name}, Цена: {product.Price}");
//            }

//            // Создаем экспортер и передаем ему первую стратегию (CSV)
//            var exporter = new DataExporter(new CsvExportStrategy());
//            exporter.ExportData(products);

//            Console.WriteLine("--- Меняем стратегию на JSON ---");

//            // Меняем стратегию на лету без пересоздания самого экспортера
//            exporter.SetStrategy(new JsonExportStrategy());
//            exporter.ExportData(products);
//        }
//    }
//}

//за 2.1
//using System;

//namespace NotificationSystem
//{
//    // Интерфейс Продукта
//    public interface IMessageSender
//    {
//        void Send(string message);
//    }

//    // Конкретный продукт: Email
//    public class EmailSender : IMessageSender
//    {
//        public void Send(string message)
//        {
//            Console.WriteLine($"Отправка по Email: {message}");
//        }
//    }

//    // Конкретный продукт: SMS
//    public class SmsSender : IMessageSender
//    {
//        public void Send(string message)
//        {
//            Console.WriteLine($"Отправка по SMS: {message}");
//        }
//    }

//    // Абстрактный Создатель
//    public abstract class NotificationServiceFactory
//    {
//        public abstract IMessageSender CreateSender();
//    }

//    // Конкретная фабрика: Email
//    public class EmailNotificationFactory : NotificationServiceFactory
//    {
//        public override IMessageSender CreateSender()
//        {
//            return new EmailSender();
//        }
//    }

//    // Конкретная фабрика: SMS
//    public class SmsNotificationFactory : NotificationServiceFactory
//    {
//        public override IMessageSender CreateSender()
//        {
//            return new SmsSender();
//        }
//    }

//    // Точка входа и демонстрация работы
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            // Конфигурация способа отправки (можно изменить на "Email")
//            string notificationType = "SMS";
//            string text = "Ваш заказ успешно оформлен!";

//            // Инициализация нужной фабрики на основе конфигурации
//            NotificationServiceFactory factory = notificationType switch
//            {
//                "Email" => new EmailNotificationFactory(),
//                "SMS" => new SmsNotificationFactory(),
//                _ => throw new NotSupportedException($"Тип уведомлений '{notificationType}' не поддерживается.")
//            };

//            // Высокоуровневый код работает только с абстракциями
//            IMessageSender sender = factory.CreateSender();
//            sender.Send(text);
//        }
//    }
//}
