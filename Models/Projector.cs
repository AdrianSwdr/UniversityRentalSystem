namespace UniversityRentalSystem.Models;

public class Projector : Equipment
{
    public string Resolution { get; set; }
    public int Lumens { get; set; }

    public Projector(string name, string resolution, int lumens)
        : base(name)
    {
        if (string.IsNullOrWhiteSpace(resolution))
        {
            throw new ArgumentException(
                "Resolution cannot be empty.",
                nameof(resolution));
        }

        if (lumens <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(lumens),
                "Lumens must be greater than zero.");
        }

        Resolution = resolution.Trim();
        Lumens = lumens;
    }
}