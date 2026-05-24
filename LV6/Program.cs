using System;

namespace VUV_Jednostavna_Banka
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Klijent klijent1 = new Klijent("Ivan","Horvat","12345678901","HR1210010051863000160", 1500.75);

            Bankar bankar1 = new Bankar("Marko","Novak","98765432109","Osobni bankar",2200);

            klijent1.PrikaziPodatke();
            Console.WriteLine();

            bankar1.PrikaziPodatke();
        }
    }
}