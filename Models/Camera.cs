namespace UniversityRentalSystem.Models;

public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public bool HasInterchangeableLens { get; set; }

    public Camera(string name, int megapixels, bool hasInterchangeableLens)
        : base(name)
    {
        Megapixels = megapixels;
        HasInterchangeableLens = hasInterchangeableLens;
    }
}
