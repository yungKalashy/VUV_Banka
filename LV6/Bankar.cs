using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VUV_Jednostavna_Banka
{
    public class Bankar : Osoba
    {
        private string _pozicija;
        private double _placa;

        public Bankar(string ime, string prezime, string oib, string pozicija, double placa) : base(ime, prezime, oib)
        {
            this._pozicija = pozicija;
            this._placa = placa;
        }

        public string Pozicija
        {
            get { return _pozicija; }
            set { _pozicija = value; }
        }

        public double Placa
        {
            get { return _placa; }
            set { _placa = value; }
        }

        public override void PrikaziPodatke()
        {
            Console.WriteLine("Bankar:");
            Console.WriteLine("\nIme: " + Ime);
            Console.WriteLine("Prezime: " + Prezime);
            Console.WriteLine("Oib: " + Oib);
            Console.WriteLine("Pozicija: " + Pozicija);
            Console.WriteLine("Placa: " + Placa);
        }
    }
}
