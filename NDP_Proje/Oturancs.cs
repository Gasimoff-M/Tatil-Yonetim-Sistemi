using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_Proje
{
    public class Oturancs
    {
        public string AdSoyad { get; set; }
        public string TcNo { get; set; }
        public string DaireAdi { get; set; }

        public Oturancs(string adSoyad, string tcNo, string daireAdi)
        {
            AdSoyad = adSoyad;
            TcNo = tcNo;
            DaireAdi = daireAdi;
        }

        public Oturancs() { }
    }


    public class AileReisi : Oturancs
    {
        public string Telefon { get; set; }

        public AileReisi(string adSoyad, string tcNo, string daireAdi, string telefon)
            : base(adSoyad, tcNo, daireAdi)
        {
            Telefon = telefon;
        }

        public AileReisi() { }
    }


    public class Misafir : Oturancs
    {
        public DateTime GelisTarihi { get; set; }

        public Misafir(string adSoyad, string tcNo, string daireAdi, DateTime gelisTarihi)
            : base(adSoyad, tcNo, daireAdi)
        {
            GelisTarihi = gelisTarihi;
        }

        public Misafir() { }
    }

}
