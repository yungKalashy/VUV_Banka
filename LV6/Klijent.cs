using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VUV_Jednostavna_Banka
{
    public class Klijent : Osoba
    {
        private string _brojRacuna;
        private double _stanjeRacuna;


        public Klijent(string ime, string prezime, string oib, string brojRacuna, double stanjeRacuna) : base (ime, prezime, oib)
        {
            this._brojRacuna = brojRacuna;
            this._stanjeRacuna = stanjeRacuna;
        }

        public string brojRacuna
        {
            get { return _brojRacuna; }
            set { _brojRacuna = value; }
        }

        public double stanjeRacuna
        {
            get { return _stanjeRacuna; }
            set { _stanjeRacuna = value; }
        }

        public void Uplata(double iznos)
        {
            stanjeRacuna += iznos;
        }

        public void Isplata(double iznos)
        {
            if(stanjeRacuna >= iznos)
            {
                stanjeRacuna -= iznos;
            }
            else
            {
                Console.WriteLine("Nemate dovoljan iznos na računu!");
            }
        }


        public override void PrikaziPodatke()
        {
            Console.WriteLine("Klijent:");
            Console.WriteLine("\nIme: " + Ime);
            Console.WriteLine("Prezime: " + Prezime);
            Console.WriteLine("Oib: " + Oib);
            Console.WriteLine("Broj racuna: " + brojRacuna);
            Console.WriteLine("Stanje racuna: " + stanjeRacuna);
        }
    }
}
