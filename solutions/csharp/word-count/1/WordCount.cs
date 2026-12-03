public static class WordCount
{
    public static IDictionary<string, int> CountWords(string phrase)
    {
        var counts = new Dictionary<string, int>();
        string text = phrase.ToLower();

        string current = "";

        foreach (char c in text)
        {
            // Літери, цифри й апостроф входять до слова
            if (char.IsLetterOrDigit(c) || c == '\'')
            {
                current += c;
            }
            else
            {
                AddWord(counts, current);
                current = "";
            }
        }

        // Останнє слово в тексті
        AddWord(counts, current);

        return counts;
    }

    // Прибирає лапки по краях слова й додає його до словника
    private static void AddWord(Dictionary<string, int> counts, string word)
    {
        string cleaned = word.Trim('\'');

        if (cleaned.Length == 0)
            return;

        if (counts.ContainsKey(cleaned))
            counts[cleaned]++;
        else
            counts[cleaned] = 1;
    }
}