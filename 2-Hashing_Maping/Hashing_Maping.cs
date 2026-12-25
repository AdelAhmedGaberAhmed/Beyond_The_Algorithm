using System;

namespace DSAandAlgorithmPractice._2_Hashing_Maping;

public static class Hashing_Maping
{
    public static int Nappears(int[] array,int number,int max)
    {
        if (array.Length<=0) return -1 ;
        int []Hash = Enumerable.Repeat(0, max).ToArray();

        for (int i = 0 ; i < array.Length ; i++)
        {
            Hash[array[i]]++; 
        }
        if (number > Hash.Length-1) return 0;
        return Hash[number];
        
        
    }

}
