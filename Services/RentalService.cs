
using UniversityRentalSystem.Models;

namespace UniversityRentalSystem.Services;

public class RentalService
{
    private readonly List<Rental> _rentals = new();
    private readonly EquipmentService _equipmentService;
    private readonly UserService _userService;
    private readonly decimal _finePerDay;

    public RentalService(
        EquipmentService equipmentService,
        UserService userService,
        decimal finePerDay = 5m)
    {
        ArgumentNullException.ThrowIfNull(equipmentService);
        ArgumentNullException.ThrowIfNull(userService);

        if (finePerDay < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(finePerDay));
        }

        _equipmentService = equipmentService;
        _userService = userService;
        _finePerDay = finePerDay;
    }

    public Rental RentEquipment(
        Guid userId,
        Guid equipmentId,
        DateTime rentalDate,
        DateTime dueDate)
    {
        if (dueDate.Date <= rentalDate.Date)
        {
            throw new ArgumentException(
                "Due date must be later than rental date.");
        }

        User? user = _userService.GetUserById(userId);

        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        Equipment? equipment =
            _equipmentService.GetEquipmentById(equipmentId);

        if (equipment is null)
        {
            throw new InvalidOperationException("Equipment not found.");
        }

        if (equipment.Status != Enums.EquipmentStatus.Available)
        {
            throw new InvalidOperationException(
                "Equipment is not available.");
        }

        int activeRentals = _rentals.Count(r =>
            r.User.Id == userId && r.IsActive);

        if (activeRentals >= user.MaxActiveRentals)
        {
            throw new InvalidOperationException(
                "User has reached the maximum number of active rentals.");
        }

        var rental = new Rental(
            equipment,
            user,
            rentalDate,
            dueDate);

        equipment.MarkAsRented();
        _rentals.Add(rental);

        return rental;
    }

    public void ReturnEquipment(Guid rentalId, DateTime returnDate)
    {
        Rental? rental = _rentals.FirstOrDefault(r => r.Id == rentalId);

        if (rental is null)
        {
            throw new InvalidOperationException("Rental not found.");
        }
        if (returnDate < rental.RentalDate)
        {
            throw new ArgumentException(
            "Return date cannot be earlier than rental date.");
        }
        int overdueDays = Math.Max(
            0,
            (returnDate.Date - rental.DueDate.Date).Days);

        decimal fineAmount = overdueDays * _finePerDay;

        rental.RegisterReturn(returnDate, fineAmount);
        rental.Equipment.MarkAsReturned();
    }

    public Rental? GetRentalById(Guid id)
    {
        return _rentals.FirstOrDefault(r => r.Id == id);
    }

    public IReadOnlyList<Rental> GetAllRentals()
    {
        return _rentals.AsReadOnly();
    }

    public IReadOnlyList<Rental> GetActiveRentals()
    {
        return _rentals
            .Where(r => r.IsActive)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Rental> GetRentalsByUser(Guid userId)
    {
        return _rentals
            .Where(r => r.User.Id == userId)
            .ToList()
            .AsReadOnly();
    }
}
