namespace UniversityRentalSystem.Models;

public class Laptop : Equipment
{
    public int RamGb { get; set; }
    public string Processor { get; set; }

    public Laptop(string name, int ramGb, string processor)
        : base(name)
    {
        if (ramGb <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ramGb),
                "RAM must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(processor))
        {
            throw new ArgumentException(
                "Processor cannot be empty.",
                nameof(processor));
        }

        RamGb = ramGb;
        Processor = processor.Trim();
    }
}