using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_Proje
{
    public class Mekan
    {
        public string Ad { get; set; }
        public double Metrekare { get; set; }
        public int Kapasite { get; set; }

        public Mekan(string ad, double metrekare, int kapasite)
        {
            Ad = ad;
            Metrekare = metrekare;
            Kapasite = kapasite;
        }

        public Mekan() { } // Boş yapıcı metot
    }


    public class Dairecs : Mekan
    {
        public string Ad {  set; get; }
        public int OdaSayisi { get; set; }
        public int Boyut { get; set; }

        public Dairecs(string ad, double metrekare, int kapasite, int odaSayisi, int boyut)
            : base(ad, metrekare, kapasite)
        {
            OdaSayisi = odaSayisi;
            Boyut = boyut;
        }

        public Dairecs() { }
    }


    public class Fitnesscs : Mekan
    {
        public string Ad { set; get; }

        public int Kapasite { get; set; }

        public Fitnesscs(string ad, double metrekare, int kapasite, bool Kapasite)
            : base(ad, metrekare, kapasite)
        {
            Kapasite = Kapasite;
        }

        public Fitnesscs() { }
    }



    public class Havuzcs : Mekan
    {
        public string Ad { set; get; }

        public bool Kapasite { get; set; }

        public Havuzcs(string ad, double metrekare, int kapasite, bool cocuklaraUygunMu)
            : base(ad, metrekare, kapasite)
        {
            Kapasite = Kapasite;
        }

        public Havuzcs() { }
    }


}
