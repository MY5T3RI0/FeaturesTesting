namespace Utilities.Tools;

public static class NumericHelper
{
    public static bool IsPalindrome(int x)
    {
        if (x < 0)
            return false;

        var maxRank = MaxRank(x);
        var count = 0;

        var isEven = maxRank % 2 == 0;

        if (isEven)
            count = maxRank / 2;
        else
            count = --maxRank / 2;

        var leftPower = Math.Pow(10, count + (isEven ? 0 : 1));
        var rightPower = Math.Pow(10, count);

        var left = (int)Math.Floor(x / leftPower);
        var right = x % (int)rightPower;

        var leftStr = left.ToString();
        var rightStr = new string(right.ToString().Reverse().ToArray());
        if (rightStr.Length < count)
            rightStr += new string('0', count - rightStr.Length);

        return leftStr == rightStr;
    }

    public static double Factorial(int num)
    {
        var ans = 1;

        for (var i = 2; i <= num; i++)
            ans *= i;

        return ans;
    }

    #region private methods

    private static int MaxRank(int value)
    {
        var i = 1;

        while ((int)(value / Math.Pow(10, i)) > 0)
            i++;

        return i;
    }

    #endregion
}
