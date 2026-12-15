namespace UniversityRentalSystem.Models;

public class Rental
{
    public Guid Id { get; }

    public Equipment Equipment { get; }

    public User User { get; }

    public DateTime RentalDate { get; }

    public DateTime DueDate { get; }

    public DateTime? ReturnDate { get; private set; }

    public decimal FineAmount { get; private set; }

    public bool IsActive => ReturnDate == null;

    public Rental(
        Equipment equipment,
        User user,
        DateTime rentalDate,
        DateTime dueDate)
    {
        ArgumentNullException.ThrowIfNull(equipment);
        ArgumentNullException.ThrowIfNull(user);

        if (dueDate.Date <= rentalDate.Date)
        {
            throw new ArgumentException(
            "Due date must be later than rental date.");
        }

        Id = Guid.NewGuid();
        Equipment = equipment;
        User = user;
        RentalDate = rentalDate;
        DueDate = dueDate;
        FineAmount = 0;
    }

    public void RegisterReturn(DateTime returnDate, decimal fineAmount)
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "This rental has already been returned.");
        }

        if (returnDate < RentalDate)
        {
            throw new ArgumentException(
                "Return date cannot be earlier than rental date.");
        }

        if (fineAmount < 0)
        {
            throw new ArgumentException(
                "Fine amount cannot be negative.");
        }

        ReturnDate = returnDate;
        FineAmount = fineAmount;
    }
}
