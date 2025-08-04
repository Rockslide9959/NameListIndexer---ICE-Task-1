using System;

class Program
{
    static void Main(string[] args)
    {
        NameList nameList = new NameList();

        // Add names using the indexer
        nameList[0] = "Matthew";
        nameList[1] = "Jane";
        nameList[2] = "Pete";

        Console.WriteLine("Names in the list:");
        for (int i = 0; i < nameList.Count; i++)
        {
            Console.WriteLine($"Index {i}: {nameList[i]}");
        }

        // Add another name
        nameList[3] = "Reagan";

        Console.WriteLine("\nUpdated names in the list:");
        for (int i = 0; i < nameList.Count; i++)
        {
            Console.WriteLine($"Index {i}: {nameList[i]}");
        }

        // Attempt to access an invalid index
        Console.WriteLine("\nRetrieving name at index 5:");
        Console.WriteLine(nameList[5]);
    }
}
