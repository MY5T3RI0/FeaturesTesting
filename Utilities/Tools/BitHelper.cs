namespace Utilities.Tools;

public class BitHelper
{
    public static int CountBits(int n)
    {
        var cnt = 0;

        for (; n > 0; n >>= 1)
            cnt += n & 1;

        return cnt;
    }

    public static int ReverseBits(int n)
    {
        uint res = 0;
        uint mask = 0;
        var separator = true;

        for (var i = 0; i < 32; i++)
        {
            mask = (uint)1 << i;
            uint temp = (uint)n & mask;

            if (temp == 0) continue;

            if (i < 16) temp <<= 31 - i * 2;
            else temp = temp >> 2 * i - 31;

            if (i >= 16 && separator)
                separator = false;

            res |= temp;
        }

        return (int)res;
    }
}
