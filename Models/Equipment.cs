using UniversityRentalSystem.Enums;

namespace UniversityRentalSystem.Models;

public abstract class Equipment
{
    public Guid Id { get; }
    public string Name { get; set; }
    public EquipmentStatus Status { get; private set; }

    protected Equipment(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        Status = EquipmentStatus.Available;
    }

    public void MarkAsRented()
    {
        Status = EquipmentStatus.Rented;
    }

    public void MarkAsReturned()
    {
        Status = EquipmentStatus.Available;
    }

    public void MarkAsUnavailable()
    {
        Status = EquipmentStatus.Unavailable;
    }
}
