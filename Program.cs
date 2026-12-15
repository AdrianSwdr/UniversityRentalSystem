using UniversityRentalSystem.Services;
using UniversityRentalSystem.UI;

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

var menu = new ConsoleMenu(
    equipmentService,
    userService,
    rentalService,
    reportService);

menu.Run();