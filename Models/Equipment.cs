using UniversityRentalSystem.Enums;

namespace UniversityRentalSystem.Models;

public abstract class Equipment
{
    public Guid Id { get; }
    public string Name { get; set; }
    public EquipmentStatus Status { get; private set; }

    protected Equipment(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
    {
        throw new ArgumentException(
        "Equipment name cannot be empty.",
        nameof(name));
    }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Status = EquipmentStatus.Available;
    }

    public void MarkAsRented()
{
    if (Status != EquipmentStatus.Available)
    {
        throw new InvalidOperationException(
            "Only available equipment can be rented.");
    }

    Status = EquipmentStatus.Rented;
}

    public void MarkAsReturned()
{
    if (Status != EquipmentStatus.Rented)
    {
        throw new InvalidOperationException(
            "Only rented equipment can be returned.");
    }

    Status = EquipmentStatus.Available;
}

    public void MarkAsUnavailable()
{
    if (Status != EquipmentStatus.Available)
    {
        throw new InvalidOperationException(
            "Only available equipment can be marked as unavailable.");
    }

    Status = EquipmentStatus.Unavailable;
}
}
