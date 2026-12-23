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

}
