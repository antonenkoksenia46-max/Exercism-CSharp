public static class PhoneNumber
{
    public static string Clean(string phoneNumber)
    {
        string digits = "";

        foreach (char c in phoneNumber)
        {
            if (char.IsDigit(c))
            {
                digits += c;
            }
            else if (char.IsLetter(c))
            {
                throw new ArgumentException("letters not permitted");
            }
            else if (c != ' ' && c != '(' && c != ')' && c != '-' && c != '.' && c != '+')
            {
                throw new ArgumentException("punctuations not permitted");
            }
        }

        if (digits.Length < 10)
            throw new ArgumentException("must not be fewer than 10 digits");

        if (digits.Length > 11)
            throw new ArgumentException("must not be greater than 11 digits");

        if (digits.Length == 11)
        {
            if (digits[0] != '1')
                throw new ArgumentException("11 digits must start with 1");

            digits = digits.Substring(1);
        }

        if (digits[0] == '0')
            throw new ArgumentException("area code cannot start with zero");

        if (digits[0] == '1')
            throw new ArgumentException("area code cannot start with one");

        if (digits[3] == '0')
            throw new ArgumentException("exchange code cannot start with zero");

        if (digits[3] == '1')
            throw new ArgumentException("exchange code cannot start with one");

        return digits;
    }
}