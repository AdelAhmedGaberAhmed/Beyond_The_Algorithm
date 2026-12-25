using System;

namespace DSAandAlgorithmPractice._1_Recursion;

public static class MultipleRecursionCalls
{
    /// <summary>
    /// Calculates the total price including tax.
    /// </summary> Know Number of N Fabonaccie
    
    public static int FabbNumber(int n)
    {
        if (n<=1) return n ;

        return FabbNumber(n-1) + FabbNumber (n-2);
    }

    private static void _Print(List<int> val)
    {
        foreach (var value in  val)
        {
            Console.WriteLine(value);
        }
        
    }

    public static void SubSequnece(int index , List<int> Ds, int[]arr)
    {
        if (index == arr.Length)
        {
            _Print(Ds);
            Console.WriteLine("------");
            return;
        }

        // Take the current element
        Ds.Add(arr[index]);
        SubSequnece(index + 1, Ds, arr);

        // Don't take the current element
        Ds.RemoveAt(Ds.Count - 1);
        SubSequnece(index + 1, Ds, arr);
    }

}
