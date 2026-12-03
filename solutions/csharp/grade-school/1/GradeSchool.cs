public class GradeSchool
{
    // Ім'я учня -> номер класу
    private readonly Dictionary<string, int> _students = new Dictionary<string, int>();

    // Додає учня. Якщо він уже є в школі, повертає false
    public bool Add(string student, int grade)
    {
        if (_students.ContainsKey(student))
            return false;

        _students[student] = grade;
        return true;
    }

    // Усі учні: спочатку за класом, потім за іменем
    public IEnumerable<string> Roster()
    {
        return _students
            .OrderBy(s => s.Value)
            .ThenBy(s => s.Key, StringComparer.Ordinal)
            .Select(s => s.Key)
            .ToList();
    }

    // Учні одного класу за алфавітом
    public IEnumerable<string> Grade(int grade)
    {
        return _students
            .Where(s => s.Value == grade)
            .Select(s => s.Key)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList();
    }
}