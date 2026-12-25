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


    public static int Nappears(char charach,string s)
    {
        if (s.Length <=0)return 0;
         if (charach < 'a' || charach > 'z') return 0;
        s = s.ToLower();
        charach = char.ToLower(charach);

         int[] Hash = new int[26];

        for (int i = 0 ; i < s.Length ; i++)
        {
           if (s[i] >= 'a' && s[i] <= 'z')
            Hash[s[i]-'a']++;
        }
        
        return Hash[charach-'a'];

    }

}
