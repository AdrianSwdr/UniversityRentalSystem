using UniversityRentalSystem.Models;

namespace UniversityRentalSystem.Services;

public class ReportService
{
    private readonly EquipmentService _equipmentService;
    private readonly UserService _userService;
    private readonly RentalService _rentalService;

    public ReportService(
        EquipmentService equipmentService,
        UserService userService,
        RentalService rentalService)
    {
        ArgumentNullException.ThrowIfNull(equipmentService);
        ArgumentNullException.ThrowIfNull(userService);
        ArgumentNullException.ThrowIfNull(rentalService);

        _equipmentService = equipmentService;
        _userService = userService;
        _rentalService = rentalService;
    }

    public int GetTotalEquipmentCount()
    {
        return _equipmentService.GetAllEquipment().Count;
    }

    public int GetAvailableEquipmentCount()
    {
        return _equipmentService.GetAvailableEquipment().Count;
    }

    public int GetRentedEquipmentCount()
    {
        return _equipmentService.GetAllEquipment()
            .Count(e => e.Status == Enums.EquipmentStatus.Rented);
    }

    public int GetTotalUsersCount()
    {
        return _userService.GetAllUsers().Count;
    }

    public int GetTotalRentalsCount()
    {
        return _rentalService.GetAllRentals().Count;
    }

    public int GetActiveRentalsCount()
    {
        return _rentalService.GetActiveRentals().Count;
    }

    public decimal GetTotalFines()
    {
        return _rentalService.GetAllRentals()
            .Sum(r => r.FineAmount);
    }

    public IReadOnlyList<Rental> GetOverdueRentals()
    {
        return _rentalService.GetActiveRentals()
            .Where(r => DateTime.Today > r.DueDate.Date)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Rental> GetRentalHistory()
    {
        return _rentalService.GetAllRentals();
    }
}
