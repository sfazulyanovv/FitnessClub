namespace FitnessClub.Models;

public enum SubscriptionPlan
{
    Monthly = 1,
    Quarterly = 2,
    Annual = 3
}

public sealed class Subscription
{
    public int Id { get; }
    public int ClientId { get; }
    public string ClientName { get; }
    public SubscriptionPlan Plan { get; }
    public string PlanName => Plan switch
    {
        SubscriptionPlan.Monthly => "На 1 месяц",
        SubscriptionPlan.Quarterly => "На 3 месяца",
        SubscriptionPlan.Annual => "На 12 месяцев",
        _ => "Неизвестный план"
    };
    public decimal Price { get; }

    public int DurationMonths => Plan switch
    {
        SubscriptionPlan.Monthly => 1,
        SubscriptionPlan.Quarterly => 3,
        SubscriptionPlan.Annual => 12,
        _ => 0
    };

    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }

    public Subscription(int id, Client client, SubscriptionPlan plan, decimal price, DateOnly startDate)
    {
        Id = id;
        ClientId = client.Id;
        ClientName = client.Name;
        Plan = plan;
        Price = price;
        StartDate = startDate;
        EndDate = plan switch
        {
            SubscriptionPlan.Monthly => startDate.AddMonths(1),
            SubscriptionPlan.Quarterly => startDate.AddMonths(3),
            SubscriptionPlan.Annual => startDate.AddMonths(12),
            _ => throw new ArgumentException("Неизвестный тип абонемента.", nameof(plan))
        };

        public bool IsAnnual()
    {
        return Plan == SubscriptionPlan.Annual;
    }
    }

    public bool IsActive(DateOnly date) => date >= StartDate && date <= EndDate;
    public int GetRemainingDays(DateOnly date)
    {
        if (date > EndDate)
            return 0;

        return date.DayNumber > EndDate.DayNumber
            ? 0
            : EndDate.DayNumber - date.DayNumber;
    }
    public bool IsExpiringSoon(DateOnly date)
    {
        int remainingDays = GetRemainingDays(date);

        return remainingDays > 0 && remainingDays <= 7;
    }
}
