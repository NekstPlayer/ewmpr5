using System;
using System.Collections.Generic;

namespace Pr5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Система управления заказами и устройствами");
            Console.WriteLine();
            
            bool exit = false;
            
            while (!exit)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Создать новый заказ");
                Console.WriteLine("2. Управление устройствами");
                Console.WriteLine("3. Сгенерировать отчеты");
                Console.WriteLine("4. Расчет площади фигур");
                Console.WriteLine("5. Выйти");
                Console.Write("Ваш выбор: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        CreateNewOrder();
                        break;
                    case "2":
                        ManageDevices();
                        break;
                    case "3":
                        GenerateReports();
                        break;
                    case "4":
                        CalculateShapes();
                        break;
                    case "5":
                        exit = true;
                        Console.WriteLine("Выход из программы...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            
            Console.WriteLine("Программа завершена. Нажмите любую клавишу...");
            Console.ReadKey();
        }
        
        static void CreateNewOrder()
        {
            Console.WriteLine("\n=== СОЗДАНИЕ НОВОГО ЗАКАЗА ===");
            
            // Ввод email клиента
            Console.Write("Введите email клиента: ");
            string email = Console.ReadLine();
            
            // Выбор типа клиента
            Console.WriteLine("\nВыберите тип клиента:");
            Console.WriteLine("1. Обычный (скидка 5%)");
            Console.WriteLine("2. VIP (скидка 15%)");
            Console.WriteLine("3. Премиум (скидка 20%)");
            Console.Write("Ваш выбор: ");
            
            CustomerType customerType = CustomerType.Regular;
            string typeChoice = Console.ReadLine();
            
            switch (typeChoice)
            {
                case "1":
                    customerType = CustomerType.Regular;
                    break;
                case "2":
                    customerType = CustomerType.VIP;
                    break;
                case "3":
                    customerType = CustomerType.Premium;
                    break;
                default:
                    Console.WriteLine("Выбран тип по умолчанию: Обычный");
                    break;
            }
            
            // Ввод товаров
            List<OrderItem> items = new List<OrderItem>();
            bool addMoreItems = true;
            
            Console.WriteLine("\nДобавление товаров в заказ:");
            
            while (addMoreItems)
            {
                Console.WriteLine("\nТовар #" + (items.Count + 1));
                
                Console.Write("Название товара: ");
                string productName = Console.ReadLine();
                
                Console.Write("ID товара (1-3): ");
                if (!int.TryParse(Console.ReadLine(), out int productId))
                {
                    Console.WriteLine("Неверный ID. Используется ID=1");
                    productId = 1;
                }
                
                Console.Write("Количество: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity))
                {
                    Console.WriteLine("Неверное количество. Используется 1");
                    quantity = 1;
                }
                
                Console.Write("Цена за единицу: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    Console.WriteLine("Неверная цена. Используется 1000");
                    price = 1000;
                }
                
                items.Add(new OrderItem 
                { 
                    ProductId = productId, 
                    ProductName = productName, 
                    Quantity = quantity, 
                    Price = price 
                });
                
                Console.Write("\nДобавить еще товар? (да/нет): ");
                string response = Console.ReadLine().ToLower();
                addMoreItems = (response == "да" || response == "д" || response == "y" || response == "yes");
            }
            
            // Обработка заказа
            if (items.Count > 0)
            {
                var processor = new OrderProcessor();
                var order = processor.ProcessOrder(email, customerType, items);
                
                if (order != null)
                {
                    Console.WriteLine("\nЗаказ успешно создан!");
                    Console.WriteLine("Номер заказа: " + order.GetOrderId());
                    Console.WriteLine("Итоговая сумма заказа рассчитана с учетом скидки.");
                }
                else
                {
                    Console.WriteLine("\nОшибка при создании заказа!");
                }
            }
            else
            {
                Console.WriteLine("\nЗаказ отменен: нет товаров в заказе.");
            }
            
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        
        static void ManageDevices()
        {
            Console.WriteLine("\n=== УПРАВЛЕНИЕ УСТРОЙСТВАМИ ===");
            
            var manager = new DeviceManager();
            
            // Добавляем устройства
            manager.AddDevice(new SmartLight("LAMP_001"));
            manager.AddDevice(new Thermostat("THERMO_001"));
            
            bool managing = true;
            
            while (managing)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Показать все устройства");
                Console.WriteLine("2. Включить все устройства");
                Console.WriteLine("3. Выключить все устройства");
                Console.WriteLine("4. Настроить устройство");
                Console.WriteLine("5. Вернуться в главное меню");
                Console.Write("Ваш выбор: ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        manager.DisplayDevices();
                        break;
                    case "2":
                        manager.TurnOnAllDevices();
                        break;
                    case "3":
                        Console.WriteLine("Выключение всех устройств:");
                        foreach (var device in new List<Device> { new SmartLight(), new Thermostat() })
                        {
                            device.TurnOff();
                        }
                        break;
                    case "4":
                        Console.Write("Введите индекс устройства (0 или 1): ");
                        if (int.TryParse(Console.ReadLine(), out int index) && (index == 0 || index == 1))
                        {
                            Console.Write("Введите значение для настройки: ");
                            if (int.TryParse(Console.ReadLine(), out int value))
                            {
                                manager.AdjustDevice(index, value);
                            }
                            else
                            {
                                Console.WriteLine("Неверное значение");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Неверный индекс устройства");
                        }
                        break;
                    case "5":
                        managing = false;
                        break;
                    default:
                        Console.WriteLine("Неверный выбор");
                        break;
                }
            }
        }
        
        static void GenerateReports()
        {
            Console.WriteLine("\n=== ГЕНЕРАЦИЯ ОТЧЕТОВ ===");
            
            Console.Write("Введите текст для отчета: ");
            string reportData = Console.ReadLine();
            
            if (string.IsNullOrWhiteSpace(reportData))
            {
                reportData = "Отчет по продажам за текущий период";
            }
            
            Console.WriteLine("\nВыберите формат отчета:");
            Console.WriteLine("1. HTML");
            Console.WriteLine("2. JSON");
            Console.WriteLine("3. CSV");
            Console.WriteLine("4. Все форматы");
            Console.Write("Ваш выбор: ");
            
            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    var htmlReport = new ReportGenerator(new HtmlReportGenerator());
                    Console.WriteLine("\nHTML отчет:\n" + htmlReport.Generate(reportData));
                    break;
                case "2":
                    var jsonReport = new ReportGenerator(new JsonReportGenerator());
                    Console.WriteLine("\nJSON отчет:\n" + jsonReport.Generate(reportData));
                    break;
                case "3":
                    var csvReport = new ReportGenerator(new CsvReportGenerator());
                    Console.WriteLine("\nCSV отчет:\n" + csvReport.Generate(reportData));
                    break;
                case "4":
                    var html = new ReportGenerator(new HtmlReportGenerator());
                    var json = new ReportGenerator(new JsonReportGenerator());
                    var csv = new ReportGenerator(new CsvReportGenerator());
                    
                    Console.WriteLine("\n=== HTML отчет ===");
                    Console.WriteLine(html.Generate(reportData));
                    
                    Console.WriteLine("\n=== JSON отчет ===");
                    Console.WriteLine(json.Generate(reportData));
                    
                    Console.WriteLine("\n=== CSV отчет ===");
                    Console.WriteLine(csv.Generate(reportData));
                    break;
                default:
                    Console.WriteLine("Неверный выбор, генерирую HTML отчет");
                    var defaultReport = new ReportGenerator(new HtmlReportGenerator());
                    Console.WriteLine("\nHTML отчет:\n" + defaultReport.Generate(reportData));
                    break;
            }
            
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        
        static void CalculateShapes()
        {
            Console.WriteLine("\n=== РАСЧЕТ ПЛОЩАДИ ФИГУР ===");
            
            Console.WriteLine("Выберите фигуру:");
            Console.WriteLine("1. Прямоугольник");
            Console.WriteLine("2. Круг");
            Console.WriteLine("3. Треугольник");
            Console.WriteLine("4. Квадрат");
            Console.Write("Ваш выбор: ");
            
            string choice = Console.ReadLine();
            var calculator = new AreaCalculator();
            
            switch (choice)
            {
                case "1": // Прямоугольник
                    Console.Write("Введите ширину: ");
                    double width = GetDoubleInput();
                    Console.Write("Введите высоту: ");
                    double height = GetDoubleInput();
                    
                    var rectangle = new Rectangle { Width = width, Height = height };
                    Console.WriteLine("Площадь прямоугольника: " + calculator.CalculateArea(rectangle));
                    break;
                    
                case "2": // Круг
                    Console.Write("Введите радиус: ");
                    double radius = GetDoubleInput();
                    
                    var circle = new Circle { Radius = radius };
                    Console.WriteLine("Площадь круга: " + calculator.CalculateArea(circle).ToString("F2"));
                    break;
                    
                case "3": // Треугольник
                    Console.Write("Введите основание: ");
                    double triangleBase = GetDoubleInput();
                    Console.Write("Введите высоту: ");
                    double triangleHeight = GetDoubleInput();
                    
                    var triangle = new Triangle { Base = triangleBase, Height = triangleHeight };
                    Console.WriteLine("Площадь треугольника: " + calculator.CalculateArea(triangle));
                    break;
                    
                case "4": // Квадрат
                    Console.Write("Введите длину стороны: ");
                    double side = GetDoubleInput();
                    
                    var square = new Square { Side = side };
                    Console.WriteLine("Площадь квадрата: " + calculator.CalculateArea(square));
                    break;
                    
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
            
            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
        
        static double GetDoubleInput()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double result) && result > 0)
                {
                    return result;
                }
                Console.Write("Неверное значение. Введите положительное число: ");
            }
        }
    }
}
