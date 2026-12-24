namespace FitnessClub.Models;

public sealed class Client
{
    public int Id { get; }
    public string Name { get; }
    public int Age { get; }
    public DateOnly RegistrationDate { get; }

    public Client(int id, string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя клиента не может быть пустым.");

        if (age < 14 || age > 100)
            throw new ArgumentException("Возраст должен быть от 14 до 100 лет.");

        Id = id;
        Name = name.Trim();
        Age = age;

        RegistrationDate = DateOnly.FromDateTime(DateTime.Today);
    }
}