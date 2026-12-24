using FitnessClub.Models;
using FitnessClub.Services;

var club = new FitnessClubService();
bool isRunning = true;

Console.OutputEncoding = System.Text.Encoding.UTF8;

while (isRunning)
{
    Console.Clear();
    PrintHeader();
    Console.WriteLine("1. Добавить клиента");
    Console.WriteLine("2. Показать всех клиентов");
    Console.WriteLine("3. Оформить абонемент");
    Console.WriteLine("4. Показать абонементы");
    Console.WriteLine("5. Рассчитать стоимость абонемента");
    Console.WriteLine("6. Проверить срок действия абонемента");
    Console.WriteLine("7. Найти клиента по ID");
    Console.WriteLine("0. Выход");
    Console.Write("\nВыберите действие: ");

    switch (Console.ReadLine())
    {
        case "1":
            AddClient(club);
            break;
        case "2":
            ShowClients(club);
            break;
        case "3":
            AddSubscription(club);
            break;
        case "4":
            ShowSubscriptions(club);
            break;
        case "5":
            CalculatePrice(club);
            break;
        case "6":
            CheckSubscription(club);
            break;
        case "7":
            FindClient(club);
            break;
        case "0":
            isRunning = false;
            break;
        default:
            Message("Неизвестная команда.");
            break;
    }
}

Console.WriteLine("\nПрограмма FitnessClub завершена.");

static void PrintHeader()
{
    Console.WriteLine("======================================");
    Console.WriteLine("          FITNESS CLUB");
    Console.WriteLine("   Информационная система клуба");
    Console.WriteLine("======================================\n");
}

static void AddClient(FitnessClubService club)
{
    Console.WriteLine("\n--- Регистрация клиента ---");
    Console.Write("Имя: ");
    string name = Console.ReadLine() ?? "";
    Console.Write("Возраст: ");
    if (!int.TryParse(Console.ReadLine(), out int age))
    {
        Message("Возраст должен быть целым числом.");
        return;
    }

    try
    {
        Client client = club.RegisterClient(name, age);
        Message($"Клиент добавлен. Его ID: {client.Id}");
    }
    catch (ArgumentException ex)
    {
        Message(ex.Message);
    }
}

static void ShowClients(FitnessClubService club)
{
    Console.WriteLine("\n--- Список клиентов ---");
    IReadOnlyList<Client> clients = club.GetClients();

    if (clients.Count == 0)
    {
        Message("Клиентов пока нет.");
        return;
    }

    foreach (Client client in clients)
        Console.WriteLine($"ID: {client.Id} | Имя: {client.Name} | Возраст: {client.Age} | Дата регистрации: {client.RegistrationDate}");
    Pause();
}

static void AddSubscription(FitnessClubService club)
{
    Console.WriteLine("\n--- Оформление абонемента ---");
    Console.Write("ID клиента: ");
    if (!int.TryParse(Console.ReadLine(), out int clientId))
    {
        Message("ID должен быть целым числом.");
        return;
    }

    Console.WriteLine("Тип: 1 — 1 месяц, 2 — 3 месяца, 3 — 12 месяцев");
    Console.Write("Выберите тип: ");
    if (!int.TryParse(Console.ReadLine(), out int choice) || choice is < 1 or > 3)
    {
        Message("Выберите тип от 1 до 3.");
        return;
    }

    SubscriptionPlan plan = choice switch
    {
        1 => SubscriptionPlan.Monthly,
        2 => SubscriptionPlan.Quarterly,
        _ => SubscriptionPlan.Annual
    };

    try
    {
        Subscription subscription = club.CreateSubscription(clientId, plan);
        Message($"Абонемент оформлен. ID: {subscription.Id}; стоимость: {subscription.Price:0.00} руб.; до: {subscription.EndDate:dd.MM.yyyy}");
    }
    catch (ArgumentException ex)
    {
        Message(ex.Message);
    }
}

static void ShowSubscriptions(FitnessClubService club)
{
    Console.WriteLine("\n--- Список абонементов ---");
    IReadOnlyList<Subscription> subscriptions = club.GetSubscriptions();

    if (subscriptions.Count == 0)
    {
        Message("Абонементов пока нет.");
        return;
    }

    foreach (Subscription item in subscriptions)
    {
        Console.WriteLine(
            $"ID: {item.Id} | Клиент: {item.ClientName} | План: {item.PlanName} | " +
            $"Цена: {item.Price:0.00} руб. | Период: {item.StartDate:dd.MM.yyyy}–{item.EndDate:dd.MM.yyyy}");
    }
    Pause();
}

static void CalculatePrice(FitnessClubService club)
{
    Console.WriteLine("\n--- Расчёт стоимости ---");
    Console.WriteLine("1 — 1 месяц (2000 руб.)");
    Console.WriteLine("2 — 3 месяца (5400 руб.)");
    Console.WriteLine("3 — 12 месяцев (18000 руб.)");
    Console.Write("Выберите план: ");

    if (!int.TryParse(Console.ReadLine(), out int choice) || choice is < 1 or > 3)
    {
        Message("Некорректный выбор.");
        return;
    }

    SubscriptionPlan plan = choice switch
    {
        1 => SubscriptionPlan.Monthly,
        2 => SubscriptionPlan.Quarterly,
        _ => SubscriptionPlan.Annual
    };

    decimal price = club.CalculatePrice(plan);
    Message($"Стоимость выбранного абонемента: {price:0.00} руб.");
}

static void CheckSubscription(FitnessClubService club)
{
    Console.WriteLine("\n--- Проверка абонемента ---");
    Console.Write("ID абонемента: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Message("ID должен быть целым числом.");
        return;
    }

    Subscription? subscription = club.FindSubscription(id);
    if (subscription is null)
    {
        Message("Абонемент не найден.");
        return;
    }

    string status = subscription.IsActive(DateOnly.FromDateTime(DateTime.Today))
        ? "Действует"
        : "Истёк";
    Message($"Абонемент клиента {subscription.ClientName}: {status}. Действителен до {subscription.EndDate:dd.MM.yyyy}.");
}

static void Message(string text)
{
    Console.WriteLine($"\n{text}");
    Pause();
}

static void Pause()
{
    Console.WriteLine("\nНажмите Enter, чтобы продолжить...");
    Console.ReadLine();
}

static void FindClient(FitnessClubService club)
{
    Console.Write("Введите ID клиента: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Message("Некорректный ID.");
        return;
    }

    Client? client = club.FindClient(id);

    if (client == null)
    {
        Message("Клиент не найден.");
        return;
    }

    Message($"ID: {client.Id}, Имя: {client.Name}, Возраст: {client.Age}");
}