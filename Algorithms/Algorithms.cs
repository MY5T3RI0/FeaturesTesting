using Utilities.Tools;

namespace Algorithms;

public static class Algorithms
{
    public static void BubleSort<T>(List<T> items) where T : IComparable
    {
        for(var i  = 0; i < items.Count - 1; i++)
            for(var j = 0;  j < items.Count - i - 1; j++)
                if (items[j].CompareTo(items[j + 1]) > 0)
                    CollectionHelper.Swap(items, j, j + 1);
    }

    public static void CoctailSort<T>(List<T> items) where T: IComparable
    {
        for(var i = 0;i < (items.Count / 2) - 1;i++)
        {
            for (var j = i; j < items.Count - i - 1; j++)
                if (items[j].CompareTo(items[j + 1]) > 0)
                    CollectionHelper.Swap(items, j, j + 1);

            for(var j = items.Count - i - 1; j > i; j--)
                if (items[j].CompareTo(items[j - 1]) < 0)
                    CollectionHelper.Swap(items, j, j - 1);
        }
    }

    public static void GnomeSort<T>(List<T> items) where T: IComparable
    {
        for( var i = 1; i < items.Count;)
        {
            if (i > 0 && items[i].CompareTo(items[i - 1]) < 0)
            {
                CollectionHelper.Swap(items, i, i - 1);
                i--;
            }
            else
                i++;
        }
    }

    public static void SelectionSort<T>(List<T> items) where T: IComparable
    {
        for(var i = 0; i < items.Count - 1; i++)
        {
            var min = i;

            for (var j = i + 1; j < items.Count; j++)
                if (items[min].CompareTo(items[j]) > 0)
                    min = j;

            CollectionHelper.Swap(items, min, i);
        }
    }

    public static void InsertSort<T>(List<T> items) where T: IComparable
    {
        for(var i = 0; i < items.Count - 1; i++)
            for(var j = i; j >= 0 && items[j].CompareTo(items[j + 1]) > 0; j--)
                CollectionHelper.Swap(items, j, j + 1);
    }

    public static void QuickSort<T>(IList<T> items) where T: IComparable
    {
        QuickSort(items, 0, items.Count - 1);
    }

    private static void QuickSort<T>(IList<T> arr, int low, int hight) where T : IComparable
    {
        if (low < hight)
        {
            var pivot = Partion(arr, low, hight);

            QuickSort(arr, low, pivot - 1);
            QuickSort(arr, pivot, hight);
        }
    }

    private static int Partion<T>(IList<T> arr, int low, int hight) where T : IComparable
    {
        var pivot = arr[low + (hight - low) / 2];

        while (low <= hight)
        {
            for (; arr[low].CompareTo(pivot) < 0; low++) ;
            for (; arr[hight].CompareTo(pivot) > 0; hight--) ;

            if (low <= hight)
            {
                CollectionHelper.Swap(arr, low, hight);
                low++;
                hight--;
            }
        }

        return low;
    }


}
