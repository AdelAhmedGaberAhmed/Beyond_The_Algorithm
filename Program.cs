using DSAandAlgorithmPractice._2_Hashing_Maping;

class Program
{
    static void Main(string[] args)
    {
      int [] arr = {3,1,2,2,2,2,2,2,2};
      int count = Hashing_Maping.Nappears(arr,2,10);
      Console.WriteLine(count);
      
    }
}
