using System.Text;

namespace FeaturesTesting;

public static partial class Program
{
    public static void Main(params string[] args)
    {
        var codec = new Codec();

        var str = "[1,2,3,null,null,4,5]";

        var tree = codec.deserialize(str);

        var result = codec.serialize(tree);

        tree = codec.deserialize(result);

        Console.WriteLine($"expected:\t{str}");
        Console.WriteLine($"actual:\t\t{result}");
    }

    public static string GetPermutation(int n, int k)
    {
        var nums = new HashSet<int>();
        var sb = new StringBuilder();
        var map = new int[n];

        var moves = k - 1;

        for (var i = n - 1; i >= 0; i--)
        {
            var curr = Math.Pow((n - 1), i);

            if (moves > curr)
            {
                map[i] = (int)Math.Floor(moves / curr);
                moves %= (int)curr;
            }
        }

        for (var i = 0; i < n; i++)
        {
            var j = 1;
            for (var steps = map[n - 1 - i]; steps > 0; j++)
                if (!nums.Contains(j))
                    steps--;

            nums.Add(j);
            sb.Append(j.ToString());
        }

        return sb.ToString();
    }
}
