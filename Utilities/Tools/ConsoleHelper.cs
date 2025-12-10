namespace Utilities.Tools;

public static class ConsoleHelper
{
    public static void WriteCollection<T>(ICollection<T> list)
    {
        var i = 0;

        foreach (var item in list)
        {
            Console.Write(item);

            if (i < list.Count - 1)
                Console.Write(", ");

            i++;
        }
        
        Console.WriteLine();
    }

    public static void WriteCollection(System.Collections.ICollection list)
    {
        var i = 0;

        foreach (var item in list)
        {
            Console.Write(item);

            if (i < list.Count - 1)
                Console.Write(", ");

            i++;
        }

        Console.WriteLine();
    }
}
