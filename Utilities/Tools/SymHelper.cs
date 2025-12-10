namespace Utilities.Tools;

public static class SymHelper
{
    public static int RomanCharToInt(char c) =>
        c switch
        {
            'I' => 1,
            'V' => 5,
            'X' => 10,
            'L' => 50,
            'C' => 100,
            'D' => 500,
            'M' => 1000,
            _ => throw new NotImplementedException(),
        };

    public static bool IsOpenBracket(char bracket) =>
    bracket switch
    {
        '(' => true,
        '[' => true,
        '{' => true,
        _ => false
    };

    public static char GetBracketPair(char bracket) =>
        bracket switch
        {
            '(' => ')',
            '[' => ']',
            '{' => '}',
            _ => throw new NotImplementedException()
        };

    public static bool IsAlphabetic(char sym)
    {
        return sym >= 'a' && sym <= 'z';
    }

    public static bool IsVowel(char c) =>
            new HashSet<char> { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' }.Contains(c);
}
