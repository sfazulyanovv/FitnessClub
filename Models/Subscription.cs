
namespace FitnessClub.Models;

public enum SubscriptionPlan
{
    Monthly,
    Quarterly,
    Annual
}

public sealed class Subscription
{
    public int Id { get; }
    public int ClientId { get; }
    public string ClientName { get; }
    public SubscriptionPlan Plan { get; }
    public string PlanName => Plan switch
    {
        SubscriptionPlan.Monthly => "Месячный",
        SubscriptionPlan.Quarterly => "Квартальный",
        SubscriptionPlan.Annual => "Годовой",
        _ => "Неизвестный"
    };

    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
    public decimal Price { get; }

    public int DurationMonths => Plan switch
    {
        SubscriptionPlan.Monthly => 1,
        SubscriptionPlan.Quarterly => 3,
        SubscriptionPlan.Annual => 12,
        _ => 0
    };

    public Subscription(
        int id,
        Client client,
        SubscriptionPlan plan,
        decimal price,
        DateOnly startDate)
    {
        Id = id;
        ClientId = client.Id;
        ClientName = client.Name;
        Plan = plan;
        Price = price;
        StartDate = startDate;
        EndDate = startDate.AddMonths(DurationMonths);
    }

    public bool IsActive(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }

    public bool IsAnnual()
    {
        return Plan == SubscriptionPlan.Annual;
    }

    public int GetRemainingDays(DateOnly date)
    {
        if (date > EndDate)
            return 0;

        return EndDate.DayNumber - date.DayNumber;
    }

    public bool IsExpiringSoon(DateOnly date)
    {
        int remainingDays = GetRemainingDays(date);
        return remainingDays > 0 && remainingDays <= 7;
    }
}
