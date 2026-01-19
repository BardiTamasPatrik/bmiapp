using System.Security.Cryptography.X509Certificates;
using bmi;

namespace BMI
{
    internal class BMI
    {
        static void Main(string[] args)
        {
            List<Diak> list = new List<Diak>();
            string[] sorok = File.ReadAllLines("bmi.txt"
               , System.Text.Encoding.Latin1);
            foreach (var sor in sorok)
            {
                Console.WriteLine(sor);
                string[] adatok = sor.Split(';');
                string név = sorok[0];
                int életkor = int.Parse(adatok[1]);
                int magasság = int.Parse(adatok[2]);
                int testsúly = int.Parse(adatok[3]);
                Diak d = new Diak(név, életkor, magasság, testsúly);
                list.Add(d);

            }
        }
    }
}
