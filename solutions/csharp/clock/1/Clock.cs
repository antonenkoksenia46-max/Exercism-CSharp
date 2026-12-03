public class Clock
{
    private const int MinutesPerDay = 24 * 60;

    // Час доби в хвилинах від 0 до 1439
    private readonly int _totalMinutes;

    public Clock(int hours, int minutes)
    {
        int total = hours * 60 + minutes;
        _totalMinutes = Normalize(total);
    }

    public Clock Add(int minutesToAdd)
    {
        return new Clock(0, _totalMinutes + minutesToAdd);
    }

    public Clock Subtract(int minutesToSubtract)
    {
        return new Clock(0, _totalMinutes - minutesToSubtract);
    }

    public override string ToString()
    {
        int hours = _totalMinutes / 60;
        int minutes = _totalMinutes % 60;
        return $"{hours:00}:{minutes:00}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Clock other && _totalMinutes == other._totalMinutes;
    }

    public override int GetHashCode()
    {
        return _totalMinutes.GetHashCode();
    }

    // Зводить будь-яке число хвилин (навіть від'ємне) до діапазону 0..1439
    private static int Normalize(int total)
    {
        int result = total % MinutesPerDay;
        if (result < 0)
            result += MinutesPerDay;
        return result;
    }
}