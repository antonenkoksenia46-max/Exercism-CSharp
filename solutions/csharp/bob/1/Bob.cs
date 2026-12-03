public static class Bob
{
    public static string Response(string statement)
    {
        string text = statement.Trim();

        if (text.Length == 0)
            return "Fine. Be that way!";

        bool isQuestion = text[text.Length - 1] == '?';
        bool isYelling = IsYelling(text);

        if (isYelling && isQuestion)
            return "Calm down, I know what I'm doing!";

        if (isYelling)
            return "Whoa, chill out!";

        if (isQuestion)
            return "Sure.";

        return "Whatever.";
    }

    // Крик: є хоча б одна велика літера й немає жодної малої
    private static bool IsYelling(string text)
    {
        bool hasUpper = false;

        foreach (char c in text)
        {
            if (char.IsLower(c))
                return false;
            if (char.IsUpper(c))
                hasUpper = true;
        }

        return hasUpper;
    }
}