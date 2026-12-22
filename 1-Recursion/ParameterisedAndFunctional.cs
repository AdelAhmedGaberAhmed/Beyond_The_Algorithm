namespace DSAandAlgorithmPractice._1_Recursion;

public static class ParameterisedAndFunctional
{
    public static int Sum(int n)
    {
        if (n < 1) return n;
        return n + Sum(n - 1);
    }

    public static int Fact(int n)
    {
        if (n <= 1) return 1;
        return n * Fact(n - 1);
    }
}