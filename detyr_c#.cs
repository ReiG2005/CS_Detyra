using System;

public class Llogarit
{
    public static int mbledhja(int nr)
    {
        int shuma = 0;

        while (nr > 0)
        {
            int shifra = nr % 10;
            shuma = shuma + shifra;

            Console.WriteLine("Shifra eshte: " + shifra);
            Console.WriteLine("Shuma aktuale eshte: " + shuma);

            nr = nr / 10;
        }

        return shuma;
    }

    public static void Main()
    {
        int nr = 532;

        Console.WriteLine("Numri eshte: " + nr);

        int shuma = mbledhja(nr);

        Console.WriteLine("Shuma perfundimtare eshte: " + shuma);
    }
}
