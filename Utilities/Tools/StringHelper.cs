using System.Numerics;
using System.Text;

namespace Utilities.Tools;

public static class StringHelper
{
    public static int RomanToInt(string s)
    {
        var prev = int.MaxValue;
        var ans = 0;

        foreach (var sym in s)
        {
            var curr = SymHelper.RomanCharToInt(sym);
            ans += curr < prev ? curr : -curr;
            prev = curr;
        }

        return ans;
    }
    
    public static bool IsValidBrackets(string s)
    {
        var stack = new Stack<char>();

        foreach (var sym in s)
        {
            if (SymHelper.IsOpenBracket(sym))
            {
                stack.Push(sym);
                continue;
            }

            if (stack.TryPop(out char curr))
            {
                if (SymHelper.GetBracketPair(curr) != sym)
                    return false;
            }
            else
                return false;
        }

        return !stack.TryPop(out char _); ;
    }

    public static int StrStr(string haystack, string needle)
    {
        var idx = 0;
        var needleLen = needle.Length;

        for (var i = 0; i < haystack.Length; i++)
        {
            if (haystack[i] == needle[idx])
            {
                idx++;
                if (idx == needleLen)
                    return i - needleLen + 1;
            }
            else
                idx = 0;
        }

        return -1;
    }

    public static int LengthOfLastWord(string s)
    {
        var len = s.Length;
        var spaces = 0;

        for (var i = len - 1; i > 0; i--)
            if (s[i] == ' ')
                spaces++;
            else
                break;

        for (var i = len - 1 - spaces; i >= 0; i--)
            if (s[i] == ' ')
                return len - i - 1 - spaces;

        return len;
    }
    
    public static string LongestPalindrome(string s)
    {
        var res = string.Empty;

        for (var i = 0; i < s.Length; i++)
        {
            var left = i;
            var right = i;

            for (var j = 0; left >= 0 && right < s.Length; j++)
            {
                var len = right - left + 1;
                if (len > res.Length && IsPalindrome(s, left, right))
                    res = s.Substring(left, len);

                if (j % 2 == 0)
                    left--;
                else
                    right++;
            }
        }

        return res;
    }

    public static bool IsPalindrome(string s)
    {
        return IsPalindrome(s.ToLower(), 0, s.Length - 1);
    }

    public static bool IsPalindrome(string s, int from, int to)
    {
        if (from >= to) return true;
        if (s[from] != s[to]) return false;

        return IsPalindrome(s, from + 1, to - 1);
    }

    public static string GetExcelCol(int columnNumber)
    {
        var sb = new StringBuilder();
        var rem = 0;

        while (columnNumber != 0)
        {
            rem = columnNumber % 26;

            if (rem == 0)
            {
                rem = 26;
                columnNumber--;
            }

            columnNumber /= 26;

            sb.Append((char)(rem + '@'));
        }

        var reverse = sb.ToString();

        sb = new StringBuilder();

        for (var i = reverse.Length - 1; i >= 0; i--)
            sb.Append(reverse[i]);

        return sb.ToString();
    }

    public static int Atoi(string s)
    {
        var i = 0;

        s = s.Trim(' ');

        var firstSym = s[0];

        if (firstSym == '-' || firstSym == '+')
            i++;
        else
            firstSym = '\0';

        for (; i < s.Length; i++)
            if (s[i] > 57 || s[i] < 48)
                break;

        if (i == 0 || i == 1 && (firstSym == '-' || firstSym == '+'))
            return 0;

        if (firstSym == '-' || firstSym == '+')
            s += firstSym;
        else if (firstSym != '\0')
            return 0;

        var res = BigInteger.Parse(s.Substring(0, i));

        var intRes = 0;

        if (res > int.MaxValue)
            intRes = int.MaxValue;
        else if (res < int.MinValue)
            intRes = int.MinValue;
        else
            intRes = (int)res;

        return intRes;
    }
    
    public static int LengthOfLongestSubstring(string s)
    {
        if (s.Length == 1) return 1;

        var j = 0;
        var max = 0;
        var count = 0;

        Span<int?> chars = stackalloc int?[128];

        for (; j < s.Length; j++)
            if (chars[s[j]] != null)
            {
                max = Math.Max(max, count);
                j = (int)chars[s[j]]!;
                chars.Clear();
                count = 0;
            }
            else
            {
                chars[s[j]] = j;
                count++;
            }

        return Math.Max(max, count);
    }

    public static int FirstUniqChar(string s)
    {
        Span<int> span = stackalloc int[26];

        foreach (var sym in s)
            span[sym - 'a']++;

        for (var i = 0; i < 26; i++)
            if (span[i] == 1)
                for (var j = 0; j < s.Length; j++)
                    if (s[j] == 'a' + i)
                        return j;

        return -1;
    }
}
