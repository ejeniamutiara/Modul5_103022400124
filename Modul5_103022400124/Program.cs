// See https://aka.ms/new-console-template for more information
using System;
class PemrosesData
{
    public int DapatkanNilaiTerbesar<T>(T nilai1, T nilai2, T nilai3)
    {
        Console.WriteLine($"nilai1 : {nilai1}");
        Console.WriteLine($"nilai2 : {nilai2}");
        Console.WriteLine($"nilai3 : {nilai3}");

        dynamic max = nilai1;

        if (nilai2 > max)
        {
            max = nilai2;
        }
        if (nilai3 > max) {
            max = nilai3;
        }

        Console.WriteLine($"Nilai terbesar : {max}");
        return max;
    }
}

class Program
{
    static void Main(string[] args)
    {
        PemrosesData pemrosesData = new PemrosesData();
        double nilai1 = 40;
        double nilai2 = 01;
        double nilai3 = 24;
        double hasil = pemrosesData.DapatkanNilaiTerbesar(nilai1, nilai2, nilai3);
        Console.WriteLine("nilai terbesar : " + hasil);
    }
}
