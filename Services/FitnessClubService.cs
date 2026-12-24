using FitnessClub.Models;

namespace FitnessClub.Services;

public sealed class FitnessClubService
{
    private readonly List<Client> _clients = [];
    private readonly List<Subscription> _subscriptions = [];
    private int _nextClientId = 1;
    private int _nextSubscriptionId = 1;

    public Client RegisterClient(string name, int age)
    {
        Client client = new(_nextClientId++, name, age);
        _clients.Add(client);
        return client;
    }

    public IReadOnlyList<Client> GetClients() => _clients.AsReadOnly();

    public Client? FindClient(int id)
    {
        return _clients.FirstOrDefault(c => c.Id == id);
    }

    public Subscription CreateSubscription(int clientId, SubscriptionPlan plan)
    {
        Client? client = _clients.FirstOrDefault(c => c.Id == clientId);
        if (client is null)
            throw new ArgumentException("Клиент с таким ID не найден.", nameof(clientId));

        decimal price = CalculatePrice(plan);
        Subscription subscription = new(
            _nextSubscriptionId++,
            client,
            plan,
            price,
            DateOnly.FromDateTime(DateTime.Today));

        _subscriptions.Add(subscription);
        return subscription;
    }

    public IReadOnlyList<Subscription> GetSubscriptions() => _subscriptions.AsReadOnly();

    public Subscription? FindSubscription(int id) =>
        _subscriptions.FirstOrDefault(s => s.Id == id);

    public decimal CalculatePrice(SubscriptionPlan plan) => plan switch
    {
        SubscriptionPlan.Monthly => 2000m,
        SubscriptionPlan.Quarterly => 5400m,
        SubscriptionPlan.Annual => 18000m,
        _ => throw new ArgumentException("Неизвестный тип абонемента.", nameof(plan))
    };

    public decimal CalculateDiscount(SubscriptionPlan plan)
    {
        return plan switch
        {
            SubscriptionPlan.Monthly => 0m,
            SubscriptionPlan.Quarterly => 600m,
            SubscriptionPlan.Annual => 6000m,
            _ => 0m
        };
    }
}
