using System;
class Program
{
    static string Zangvac(int[] tver)
    {
        return string.Join(", ", tver);
    }
    static void Main()
    {
        var rnd = new Random();
        int[] tivZangvac =new int [10];
        for (int i = 0; i < tivZangvac.Length; i++)
            tivZangvac[i] = rnd.Next(0,77);

        Console.WriteLine("skzbnakan zangvac " + string.Join(" ", tivZangvac));
        Console.WriteLine("storaketnerov zangvac " + Zangvac(tivZangvac));
    }
}