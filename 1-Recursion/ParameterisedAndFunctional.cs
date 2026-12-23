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

   private static void Swap(int[] arr, int i, int j)
{
    int temp = arr[i];
    arr[i] = arr[j];
    arr[j] = temp;
}
   public static void ReverseArray(int[] arr, int left, int right)
{
    if (left >= right) return;

    Swap(arr, left, right);

    ReverseArray(arr, left + 1, right - 1);
}


}