public enum Allergen
{
    Eggs,
    Peanuts,
    Shellfish,
    Strawberries,
    Tomatoes,
    Chocolate,
    Pollen,
    Cats
}

public class Allergies
{
    private readonly int _mask;

    public Allergies(int mask)
    {
        _mask = mask;
    }

    // Чи є алергія на конкретний алерген
    public bool IsAllergicTo(Allergen allergen)
    {
        int bit = 1 << GetIndex(allergen);
        return (_mask & bit) != 0;
    }

    // Повний список алергенів людини
    public Allergen[] List()
    {
        var result = new List<Allergen>();

        foreach (Allergen allergen in Enum.GetValues<Allergen>())
        {
            if (IsAllergicTo(allergen))
                result.Add(allergen);
        }

        return result.ToArray();
    }

    // Номер алергена за порядком у переліку: 0, 1, 2 ...
    private static int GetIndex(Allergen allergen)
    {
        return Array.IndexOf(Enum.GetValues<Allergen>(), allergen);
    }
}
