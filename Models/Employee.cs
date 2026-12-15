using UniversityRentalSystem.Enums;

namespace UniversityRentalSystem.Models;

public class Employee : User
{
    public override int MaxActiveRentals => 5;

    public Employee(string firstName, string lastName)
        : base(firstName, lastName, UserType.Employee)
    {
    }
}
