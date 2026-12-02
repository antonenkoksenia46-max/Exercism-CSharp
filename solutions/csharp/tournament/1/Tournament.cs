using System.Text;

public static class Tournament
{
    private class TeamStats
    {
        public int Played;
        public int Won;
        public int Drawn;
        public int Lost;
        public int Points => Won * 3 + Drawn;
    }

    public static void Tally(Stream inStream, Stream outStream)
    {
        var teams = new Dictionary<string, TeamStats>();

        using var reader = new StreamReader(inStream, Encoding.UTF8, true, 1024, leaveOpen: true);
        string? line;
        while ((line = reader.ReadLine()) != null)
        {
            if (line.Trim().Length == 0)
                continue;

            string[] parts = line.Split(';');
            if (parts.Length != 3)
                continue;

            string first = parts[0];
            string second = parts[1];
            string result = parts[2];

            TeamStats a = GetTeam(teams, first);
            TeamStats b = GetTeam(teams, second);

            if (result == "win")
            {
                RecordWin(a, b);
            }
            else if (result == "loss")
            {
                RecordWin(b, a);
            }
            else if (result == "draw")
            {
                a.Played++;
                b.Played++;
                a.Drawn++;
                b.Drawn++;
            }
        }

        var sorted = teams
            .OrderByDescending(t => t.Value.Points)
            .ThenBy(t => t.Key, StringComparer.Ordinal);

        var lines = new List<string>();
        lines.Add(FormatRow("Team", "MP", "W", "D", "L", "P"));

        foreach (var pair in sorted)
        {
            TeamStats s = pair.Value;
            lines.Add(FormatRow(
                pair.Key,
                s.Played.ToString(),
                s.Won.ToString(),
                s.Drawn.ToString(),
                s.Lost.ToString(),
                s.Points.ToString()));
        }

        using var writer = new StreamWriter(outStream, new UTF8Encoding(false), 1024, leaveOpen: true);
        writer.Write(string.Join("\n", lines));
    }

    // Знаходить команду в словнику або створює нову
    private static TeamStats GetTeam(Dictionary<string, TeamStats> teams, string name)
    {
        if (!teams.ContainsKey(name))
            teams[name] = new TeamStats();
        return teams[name];
    }

    // Записує перемогу одній команді й поразку іншій
    private static void RecordWin(TeamStats winner, TeamStats loser)
    {
        winner.Played++;
        loser.Played++;
        winner.Won++;
        loser.Lost++;
    }

    // Один рядок таблиці: назва шириною 30, далі п'ять колонок шириною 2
    private static string FormatRow(string name, string mp, string w, string d, string l, string p)
    {
        return $"{name,-30} | {mp,2} | {w,2} | {d,2} | {l,2} | {p,2}";
    }
}