using UniversityRentalSystem.Enums;

namespace UniversityRentalSystem.Models;

public abstract class User
{
    public Guid Id { get; }
    public string FirstName { get; }
    public string LastName { get; }
    public UserType Type { get; }

    public abstract int MaxActiveRentals { get; }

    protected User(string firstName, string lastName, UserType type)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException(
                "First name cannot be empty.",
                nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException(
                "Last name cannot be empty.",
                nameof(lastName));
        }

        Id = Guid.NewGuid();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Type = type;
    }
}