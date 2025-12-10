namespace Utilities.Tools;

public class CollectionHelper
{
    public static int BinarySearch(int[] nums, int target)
    {
        return BinarySearch(nums, 0, nums.Length - 1, target);
    }

    public static int BinarySearch(int[] nums, int start, int end, int target)
    {
        var middle = (end - start) / 2 + start;

        if (target == nums[middle])
            return middle;

        if (nums[end] < target)
            return end + 1;

        if (nums[start] > target)
            return start - 1;

        if (target > nums[middle])
            return BinarySearch(nums, middle + 1, end, target);

        if (target < nums[middle])
            return BinarySearch(nums, start, middle, target);

        return -1;
    }

    public static int[] GetRandArray(int len = 10, int min = 0, int max = 100)
    {
        var res = new int[len];

        for (var i = 0; i < len; i++)
            res[i] = new Random(DateTime.Now.Microsecond).Next(min, max);

        return res;
    }

    public static void Swap<T>(IList<T> collection, int i, int j)
    {
        var temp = collection[i];
        collection[i] = collection[j];
        collection[j] = temp;
    }
}
