public class Robot
{
    // Усі імена, які вже використовувались (щоб вони не повторювались)
    private static readonly HashSet<string> UsedNames = new HashSet<string>();
    private static readonly Random Rng = new Random();
    private static readonly object Lock = new object();

    private string _name;

    public Robot()
    {
        _name = GenerateUniqueName();
    }

    public string Name
    {
        get { return _name; }
    }

    // Скидання: нове унікальне ім'я
    public void Reset()
    {
        _name = GenerateUniqueName();
    }

    private static string GenerateUniqueName()
    {
        lock (Lock)
        {
            string name;
            do
            {
                name = RandomName();
            } while (!UsedNames.Add(name));

            return name;
        }
    }

    // Дві великі літери й три цифри, наприклад RX837
    private static string RandomName()
    {
        char first = (char)('A' + Rng.Next(26));
        char second = (char)('A' + Rng.Next(26));
        int number = Rng.Next(1000);

        return $"{first}{second}{number:000}";
    }
}