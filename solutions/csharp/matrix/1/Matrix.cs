public class Matrix
{
    private readonly int[][] _rows;

    public Matrix(string input)
    {
        string[] lines = input.Split('\n');
        _rows = new int[lines.Length][];

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _rows[i] = new int[parts.Length];

            for (int j = 0; j < parts.Length; j++)
                _rows[i][j] = int.Parse(parts[j]);
        }
    }

    // Рядок за номером (нумерація з 1)
    public int[] Row(int row)
    {
        return (int[])_rows[row - 1].Clone();
    }

    // Стовпець за номером (нумерація з 1)
    public int[] Column(int col)
    {
        int[] result = new int[_rows.Length];
        for (int i = 0; i < _rows.Length; i++)
            result[i] = _rows[i][col - 1];
        return result;
    }
}