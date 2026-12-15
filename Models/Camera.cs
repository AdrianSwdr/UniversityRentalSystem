namespace UniversityRentalSystem.Models;

public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public bool HasInterchangeableLens { get; set; }

    public Camera(string name, int megapixels, bool hasInterchangeableLens)
        : base(name)
    {
        if (megapixels <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(megapixels),
                "Megapixels must be greater than zero.");
        }

        Megapixels = megapixels;
        HasInterchangeableLens = hasInterchangeableLens;
    }
}
