using DSAandAlgorithmPractice._1_Recursion;

class Program
{
    static void Main(string[] args)
    {

     int[] arr = { 1, 2, 4, 2, 14 };

        ParameterisedAndFunctional.ReverseArray(arr, 0, arr.Length - 1);

        Console.WriteLine(string.Join(", ", arr));
    }
}
