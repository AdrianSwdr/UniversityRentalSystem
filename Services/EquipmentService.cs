using UniversityRentalSystem.Models;

namespace UniversityRentalSystem.Services;

public class EquipmentService
{
    private readonly List<Equipment> _equipment = new();

    public void AddEquipment(Equipment equipment)
    {
        ArgumentNullException.ThrowIfNull(equipment);

        if (_equipment.Any(e => e.Id == equipment.Id))
        {
            throw new InvalidOperationException("Equipment with this ID already exists.");
        }

        _equipment.Add(equipment);
    }

    public Equipment? GetEquipmentById(Guid id)
    {
        return _equipment.FirstOrDefault(e => e.Id == id);
    }

    public IReadOnlyList<Equipment> GetAllEquipment()
    {
        return _equipment.AsReadOnly();
    }

    public IReadOnlyList<Equipment> GetAvailableEquipment()
    {
        return _equipment
            .Where(e => e.Status == Enums.EquipmentStatus.Available)
            .ToList()
            .AsReadOnly();
    }
}
