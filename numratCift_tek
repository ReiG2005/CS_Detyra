using System;
using System.Collections.Generic;
class tek_cift
{
    static void Main()
    {
        int[] numrat = {73, 12, 45, 89, 6, 31, 94, 22,
                58, 17, 81, 3, 66, 39, 100, 14, 52, 77,
                28, 91, 9, 63, 35, 48, 2, 86, 19, 70, 41,
                97, 25, 55, 11, 83, 33, 60, 7, 92, 46, 16,
                75, 30, 99, 21, 64, 4, 87, 50, 13, 68};
        int shuma_cift = 0;
        int shuma_tek = 0;
        List<int> numrat_cift = new List<int>();
        List<int> numrat_tek = new List<int>();
        for(int i = 0; i < numrat.Length; i++){
            if (numrat[i] % 2 == 0){
                numrat_cift.Add(numrat[i]);
                shuma_cift += numrat[i];
            }
        }
        for(int i = 0; i < numrat.Length; i += 2){
            if (i % 2 == 0){
                numrat_tek.Add(numrat[i]);
                shuma_tek += numrat[i];
            }
        }
        Console.WriteLine(string.Join(", ", shuma_cift));
        Console.WriteLine(string.Join(", ", shuma_tek));
        Console.WriteLine(string.Join(", ", numrat_cift));
        Console.WriteLine(string.Join(", ", numrat_tek));
    }
}
