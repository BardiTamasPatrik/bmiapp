using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bmi
{
        public class Diak
        {
            public string Név { get; set; }
            public int Életkor { get; set; }
            public int Magasság { get; set; }
            public int Testsúly { get; set; }

            public Diak(string név, int életkor, int magasság, int testsúly)
            {
                Név = név;
                Életkor = életkor;
                Magasság = magasság;
                Testsúly = testsúly;
            }
            public override string ToString()
            {
                return $"{Név}, {Életkor} éves, {Magasság} cm, {Testsúly} kg";
            }
        public string Bmi()
        {
            double magassagM = Magasság / 100.0;
            double bmi = Testsúly / (magassagM * magassagM);
            if (bmi < 18.5)
            {
                return "sovány";
            }
            else if (bmi >= 18.5 && bmi < 25)
            {
                return "normál";
            }
            else if (bmi >= 25 && bmi < 30)
            {
                return "túlsúlyos";
            }
            else
            {
                return "elhízott";
            }
        }
    }
}