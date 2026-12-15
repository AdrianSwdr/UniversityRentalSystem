
using UniversityRentalSystem.Models;
using UniversityRentalSystem.Services;

namespace UniversityRentalSystem.UI;

public class ConsoleMenu
{
    private readonly EquipmentService _equipmentService;
    private readonly UserService _userService;
    private readonly RentalService _rentalService;
    private readonly ReportService _reportService;

    public ConsoleMenu(
        EquipmentService equipmentService,
        UserService userService,
        RentalService rentalService,
        ReportService reportService)
    {
        _equipmentService = equipmentService;
        _userService = userService;
        _rentalService = rentalService;
        _reportService = reportService;
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("   UNIVERSITY RENTAL SYSTEM");
            Console.WriteLine("================================");
            Console.WriteLine("1. Equipment management");
            Console.WriteLine("2. User management");
            Console.WriteLine("3. Rent equipment");
            Console.WriteLine("4. Return equipment");
            Console.WriteLine("5. Reports");
            Console.WriteLine("0. Exit");
            Console.WriteLine("================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ManageEquipment();
                    break;

                case "2":
                    ManageUsers();
                    break;

                case "3":
                    RentEquipment();
                    break;

                case "4":
                    ReturnEquipment();
                    break;

                case "5":
                    DisplayReports();
                    break;

                case "0":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private void ManageEquipment()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("       EQUIPMENT MANAGEMENT");
            Console.WriteLine("================================");
            Console.WriteLine("1. Display all equipment");
            Console.WriteLine("2. Add laptop");
            Console.WriteLine("3. Add projector");
            Console.WriteLine("4. Add camera");
            Console.WriteLine("0. Back to main menu");
            Console.WriteLine("================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayEquipment();
                    break;

                case "2":
                    AddLaptop();
                    break;

                case "3":
                    AddProjector();
                    break;

                case "4":
                    AddCamera();
                    break;

                case "0":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private void ManageUsers()
{
    bool isRunning = true;

    while (isRunning)
    {
        Console.Clear();

        Console.WriteLine("================================");
        Console.WriteLine("         USER MANAGEMENT");
        Console.WriteLine("================================");
        Console.WriteLine("1. Display all users");
        Console.WriteLine("2. Add student");
        Console.WriteLine("3. Add employee");
        Console.WriteLine("0. Back to main menu");
        Console.WriteLine("================================");
        Console.Write("Choose an option: ");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                DisplayUsers();
                break;

            case "2":
                AddStudent();
                break;

            case "3":
                AddEmployee();
                break;

            case "0":
                isRunning = false;
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }

        if (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}

    private void DisplayUsers()
    {
        Console.WriteLine("\n--- USERS LIST ---");

     var users = _userService.GetAllUsers();

        if (users.Count == 0)
    {
        Console.WriteLine("No users available.");
        return;
    }

        foreach (var user in users)
    {
        Console.WriteLine($"ID: {user.Id}");
        Console.WriteLine($"Name: {user.FirstName} {user.LastName}");
        Console.WriteLine($"Type: {user.Type}");
        Console.WriteLine($"Maximum active rentals: {user.MaxActiveRentals}");
        Console.WriteLine("--------------------------------");
    }
    }

    private void AddStudent()
{
    Console.WriteLine("\n--- ADD STUDENT ---");

    Console.Write("First name: ");
    string firstName = Console.ReadLine() ?? "";

    Console.Write("Last name: ");
    string lastName = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(firstName) ||
        string.IsNullOrWhiteSpace(lastName))
    {
        Console.WriteLine("First name and last name cannot be empty.");
        return;
    }

    var student = new Student(firstName, lastName);
    _userService.AddUser(student);

    Console.WriteLine("Student added successfully.");
}

private void AddEmployee()
{
    Console.WriteLine("\n--- ADD EMPLOYEE ---");

    Console.Write("First name: ");
    string firstName = Console.ReadLine() ?? "";

    Console.Write("Last name: ");
    string lastName = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(firstName) ||
        string.IsNullOrWhiteSpace(lastName))
    {
        Console.WriteLine("First name and last name cannot be empty.");
        return;
    }

    var employee = new Employee(firstName, lastName);
    _userService.AddUser(employee);

    Console.WriteLine("Employee added successfully.");
}

private void RentEquipment()
{
    Console.WriteLine("\n--- RENT EQUIPMENT ---");

    var users = _userService.GetAllUsers();

    if (users.Count == 0)
    {
        Console.WriteLine("No users available. Add a user first.");
        return;
    }

    Console.WriteLine("\nAvailable users:");

    foreach (var user in users)
    {
        Console.WriteLine($"{user.Id} - {user.FirstName} {user.LastName} ({user.Type})");
    }

    Console.Write("\nEnter user ID: ");

    if (!Guid.TryParse(Console.ReadLine(), out Guid userId))
    {
        Console.WriteLine("Invalid user ID.");
        return;
    }

    var equipmentList = _equipmentService.GetAvailableEquipment();

    if (equipmentList.Count == 0)
    {
        Console.WriteLine("No available equipment.");
        return;
    }

    Console.WriteLine("\nAvailable equipment:");

    foreach (var equipment in equipmentList)
    {
        Console.WriteLine($"{equipment.Id} - {equipment.Name} ({equipment.GetType().Name})");
    }

    Console.Write("\nEnter equipment ID: ");

    if (!Guid.TryParse(Console.ReadLine(), out Guid equipmentId))
    {
        Console.WriteLine("Invalid equipment ID.");
        return;
    }

    Console.Write("Rental date (yyyy-MM-dd): ");

    if (!DateTime.TryParseExact(
        Console.ReadLine(),
        "yyyy-MM-dd",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out DateTime rentalDate))
    {
        Console.WriteLine("Invalid rental date.");
        return;
    }

    Console.Write("Due date (yyyy-MM-dd): ");

    if (!DateTime.TryParseExact(
        Console.ReadLine(),
        "yyyy-MM-dd",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out DateTime dueDate))
    {
        Console.WriteLine("Invalid due date.");
        return;
    }

    try
    {
        var rental = _rentalService.RentEquipment(
            userId,
            equipmentId,
            rentalDate,
            dueDate);

        Console.WriteLine("\nEquipment rented successfully!");
        Console.WriteLine($"Rental ID: {rental.Id}");
        Console.WriteLine($"User: {rental.User.FirstName} {rental.User.LastName}");
        Console.WriteLine($"Equipment: {rental.Equipment.Name}");
        Console.WriteLine($"Due date: {rental.DueDate:yyyy-MM-dd}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nRental failed: {ex.Message}");
    }
}

private void ReturnEquipment()
{
    Console.WriteLine("\n--- RETURN EQUIPMENT ---");

    var activeRentals = _rentalService.GetActiveRentals();

    if (activeRentals.Count == 0)
    {
        Console.WriteLine("No active rentals.");
        return;
    }

    Console.WriteLine("\nActive rentals:");

    foreach (var rental in activeRentals)
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Rental ID: {rental.Id}");
        Console.WriteLine($"User: {rental.User.FirstName} {rental.User.LastName}");
        Console.WriteLine($"Equipment: {rental.Equipment.Name}");
        Console.WriteLine($"Rental date: {rental.RentalDate:yyyy-MM-dd}");
        Console.WriteLine($"Due date: {rental.DueDate:yyyy-MM-dd}");
    }

    Console.WriteLine("--------------------------------");
    Console.Write("\nEnter rental ID: ");

    if (!Guid.TryParse(Console.ReadLine(), out Guid rentalId))
    {
        Console.WriteLine("Invalid rental ID.");
        return;
    }

    Console.Write("Return date (yyyy-MM-dd): ");

    if (!DateTime.TryParseExact(
        Console.ReadLine(),
        "yyyy-MM-dd",
        System.Globalization.CultureInfo.InvariantCulture,
        System.Globalization.DateTimeStyles.None,
        out DateTime returnDate))
    {
        Console.WriteLine("Invalid return date.");
        return;
    }

    try
    {
        _rentalService.ReturnEquipment(rentalId, returnDate);

        var rental = _rentalService.GetRentalById(rentalId);

        Console.WriteLine("\nEquipment returned successfully!");
        Console.WriteLine($"Equipment: {rental!.Equipment.Name}");
        Console.WriteLine($"Return date: {rental.ReturnDate:yyyy-MM-dd}");
        Console.WriteLine($"Fine: {rental.FineAmount:F2} PLN");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nReturn failed: {ex.Message}");
    }
}

private void DisplayReports()
{
    Console.WriteLine("\n================================");
    Console.WriteLine("          SYSTEM REPORTS");
    Console.WriteLine("================================");

    Console.WriteLine("\n--- EQUIPMENT STATISTICS ---");
    Console.WriteLine($"Total equipment: {_reportService.GetTotalEquipmentCount()}");
    Console.WriteLine($"Available equipment: {_reportService.GetAvailableEquipmentCount()}");
    Console.WriteLine($"Rented equipment: {_reportService.GetRentedEquipmentCount()}");

    Console.WriteLine("\n--- USER STATISTICS ---");
    Console.WriteLine($"Total users: {_reportService.GetTotalUsersCount()}");

    Console.WriteLine("\n--- RENTAL STATISTICS ---");
    Console.WriteLine($"Total rentals: {_reportService.GetTotalRentalsCount()}");
    Console.WriteLine($"Active rentals: {_reportService.GetActiveRentalsCount()}");

    Console.WriteLine("\n--- FINANCIAL STATISTICS ---");
    Console.WriteLine($"Total fines: {_reportService.GetTotalFines():F2} PLN");

    Console.WriteLine("\n--- OVERDUE RENTALS ---");

    var overdueRentals = _reportService.GetOverdueRentals();

    if (overdueRentals.Count == 0)
    {
        Console.WriteLine("No overdue rentals.");
    }
    else
    {
        foreach (var rental in overdueRentals)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Rental ID: {rental.Id}");
            Console.WriteLine($"User: {rental.User.FirstName} {rental.User.LastName}");
            Console.WriteLine($"Equipment: {rental.Equipment.Name}");
            Console.WriteLine($"Due date: {rental.DueDate:yyyy-MM-dd}");
        }
    }

    Console.WriteLine("\n================================");
}

    private void DisplayEquipment()
    {
        Console.WriteLine("\n--- EQUIPMENT LIST ---");

        var equipmentList = _equipmentService.GetAllEquipment();

        if (equipmentList.Count == 0)
        {
            Console.WriteLine("No equipment available.");
            return;
        }

        foreach (var equipment in equipmentList)
        {
            Console.WriteLine($"ID: {equipment.Id}");
            Console.WriteLine($"Name: {equipment.Name}");
            Console.WriteLine($"Status: {equipment.Status}");

            switch (equipment)
            {
                case Laptop laptop:
                    Console.WriteLine($"RAM: {laptop.RamGb} GB");
                    Console.WriteLine($"Processor: {laptop.Processor}");
                    break;

                case Projector projector:
                    Console.WriteLine($"Resolution: {projector.Resolution}");
                    Console.WriteLine($"Lumens: {projector.Lumens}");
                    break;

                case Camera camera:
                    Console.WriteLine($"Megapixels: {camera.Megapixels}");
                    Console.WriteLine($"Interchangeable lens: {camera.HasInterchangeableLens}");
                    break;
            }

            Console.WriteLine("--------------------------------");
        }
    }

    private void AddLaptop()
    {
        Console.WriteLine("\n--- ADD LAPTOP ---");

        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("RAM (GB): ");
        if (!int.TryParse(Console.ReadLine(), out int ramGb) || ramGb <= 0)
        {
            Console.WriteLine("Invalid RAM value.");
            return;
        }

        Console.Write("Processor: ");
        string processor = Console.ReadLine() ?? "";

        var laptop = new Laptop(name, ramGb, processor);
        _equipmentService.AddEquipment(laptop);

        Console.WriteLine("Laptop added successfully.");
    }

    private void AddProjector()
    {
        Console.WriteLine("\n--- ADD PROJECTOR ---");

        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Resolution: ");
        string resolution = Console.ReadLine() ?? "";

        Console.Write("Lumens: ");
        if (!int.TryParse(Console.ReadLine(), out int lumens) || lumens <= 0)
        {
            Console.WriteLine("Invalid lumens value.");
            return;
        }

        var projector = new Projector(name, resolution, lumens);
        _equipmentService.AddEquipment(projector);

        Console.WriteLine("Projector added successfully.");
    }

    private void AddCamera()
    {
        Console.WriteLine("\n--- ADD CAMERA ---");

        Console.Write("Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Megapixels: ");
        if (!int.TryParse(Console.ReadLine(), out int megapixels) || megapixels <= 0)
        {
            Console.WriteLine("Invalid megapixels value.");
            return;
        }

        Console.Write("Has interchangeable lens? (y/n): ");
        string? answer = Console.ReadLine();

        bool hasInterchangeableLens = answer?.ToLower() == "y";

        var camera = new Camera(name, megapixels, hasInterchangeableLens);
        _equipmentService.AddEquipment(camera);

        Console.WriteLine("Camera added successfully.");
    }
}
