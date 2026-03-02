using System;

public class MyGenericClass<T>
{
    public static void Display(T[] inputArray)
    {
        foreach (T element in inputArray)
        {
            Console.Write(element + " ");
        }
        Console.WriteLine();
    }

    public static T[] Sort(T[] inputArray)
    {
        Array.Sort(inputArray);
        return inputArray;
    }
}

class Program
{
    static void Main(string[] args)
    {
        int[] intArray = { 5, 2, 9, 1 };
        string[] stringArray = { "Banana", "Apple", "Cherry" };

        // Gọi với kiểu int
        MyGenericClass<int>.Display(intArray);
        MyGenericClass<int>.Sort(intArray);
        MyGenericClass<int>.Display(intArray);

        Console.WriteLine("-----");

        // Gọi với kiểu string
        MyGenericClass<string>.Display(stringArray);
        MyGenericClass<string>.Sort(stringArray);
        MyGenericClass<string>.Display(stringArray);
    }
}