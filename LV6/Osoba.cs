using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VUV_Jednostavna_Banka
{
    public abstract class Osoba
    {
        private string _ime;
        private string _prezime;
        private string _oib;


        public Osoba(string ime, string prezime, string oib)
        {
            this._ime = ime;
            this._prezime = prezime;
            this._oib = oib;
        }

        public string Ime
        {
            get { return _ime; }
            set { _ime = value; }
        }

        public string Prezime
        {
            get { return _prezime; }
            set { _prezime = value; }
        }

        public string Oib
        {
            get { return _oib; }
            set { _oib = value; }
        }

        public abstract void PrikaziPodatke();
    }

   
}
