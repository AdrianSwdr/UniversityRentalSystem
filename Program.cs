using UniversityRentalSystem.Models;
using UniversityRentalSystem.Services;

var equipmentService = new EquipmentService();
var userService = new UserService();

var rentalService = new RentalService(
    equipmentService,
    userService,
    finePerDay: 5m);

var reportService = new ReportService(
    equipmentService,
    userService,
    rentalService);

Console.WriteLine("==================================");
Console.WriteLine("   UNIVERSITY RENTAL SYSTEM");
Console.WriteLine("==================================");

Console.WriteLine("\n--- ADDING EQUIPMENT ---");

var laptop = new Laptop("Dell Latitude", 16, "Intel Core i5");
var projector = new Projector("Epson Projector", "1920x1080", 4000);
var camera = new Camera("Canon EOS", 24, true);

equipmentService.AddEquipment(laptop);
equipmentService.AddEquipment(projector);
equipmentService.AddEquipment(camera);

Console.WriteLine("Added: " + laptop.Name);
Console.WriteLine("Added: " + projector.Name);
Console.WriteLine("Added: " + camera.Name);

Console.WriteLine("\n--- ADDING USERS ---");

var student = new Student("Jan", "Kowalski");
var employee = new Employee("Adam", "Nowak");

userService.AddUser(student);
userService.AddUser(employee);

Console.WriteLine($"Added student: {student.FirstName} {student.LastName}");
Console.WriteLine($"Added employee: {employee.FirstName} {employee.LastName}");

Console.WriteLine("\n--- AVAILABLE EQUIPMENT ---");

foreach (var equipment in equipmentService.GetAvailableEquipment())
{
    Console.WriteLine($"{equipment.Name} | ID: {equipment.Id}");
}

Console.WriteLine("\n--- RENTING EQUIPMENT ---");

DateTime today = DateTime.Today;

var rental = rentalService.RentEquipment(
    student.Id,
    laptop.Id,
    today.AddDays(-10),
    today.AddDays(-5));

Console.WriteLine(
    $"{student.FirstName} rented {laptop.Name}.");

Console.WriteLine($"Rental ID: {rental.Id}");

Console.WriteLine("\n--- TESTING EQUIPMENT AVAILABILITY ---");

try
{
    rentalService.RentEquipment(
        employee.Id,
        laptop.Id,
        today,
        today.AddDays(7));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("Rental rejected: " + ex.Message);
}

Console.WriteLine("\n--- SECOND RENTAL ---");

var employeeRental = rentalService.RentEquipment(
    employee.Id,
    projector.Id,
    today,
    today.AddDays(7));

Console.WriteLine(
    $"{employee.FirstName} rented {projector.Name}.");

Console.WriteLine("\n--- RETURNING EQUIPMENT ---");

rentalService.ReturnEquipment(rental.Id, today);

Console.WriteLine($"Returned: {laptop.Name}");
Console.WriteLine($"Fine: {rental.FineAmount:F2} PLN");

Console.WriteLine("\n==================================");
Console.WriteLine("       RENTAL SYSTEM REPORT");
Console.WriteLine("==================================");

Console.WriteLine(
    $"Total equipment: {reportService.GetTotalEquipmentCount()}");

Console.WriteLine(
    $"Available equipment: {reportService.GetAvailableEquipmentCount()}");

Console.WriteLine(
    $"Rented equipment: {reportService.GetRentedEquipmentCount()}");

Console.WriteLine(
    $"Total users: {reportService.GetTotalUsersCount()}");

Console.WriteLine(
    $"Total rentals: {reportService.GetTotalRentalsCount()}");

Console.WriteLine(
    $"Active rentals: {reportService.GetActiveRentalsCount()}");

Console.WriteLine(
    $"Total fines: {reportService.GetTotalFines():F2} PLN");

Console.WriteLine("\n--- RENTAL HISTORY ---");

foreach (var item in reportService.GetRentalHistory())
{
    Console.WriteLine(
        $"{item.User.FirstName} {item.User.LastName} | " +
        $"{item.Equipment.Name} | " +
        $"Rental date: {item.RentalDate:yyyy-MM-dd} | " +
        $"Due date: {item.DueDate:yyyy-MM-dd} | " +
        $"Returned: {item.ReturnDate?.ToString("yyyy-MM-dd") ?? "No"} | " +
        $"Fine: {item.FineAmount:F2} PLN");
}

Console.WriteLine("\n==================================");
Console.WriteLine("       DEMO COMPLETED");
Console.WriteLine("==================================");
