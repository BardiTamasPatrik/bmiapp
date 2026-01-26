using System.Security.Cryptography.X509Certificates;
using bmi;

namespace BMI
{
    internal class BMI
    {
        static void Main(string[] args)
        {
            List<Diak> list = new List<Diak>();
            var sorok = File.ReadAllLines("bmi.txt", System.Text.Encoding.Latin1).Skip(1);
            foreach (var sor in sorok)
            {
                Console.WriteLine(sor);
                string[] adatok = sor.Split(';');
                string név = adatok[0];
                int életkor = int.Parse(adatok[1]);
                int magasság = int.Parse(adatok[2]);
                int testsúly = int.Parse(adatok[3]);
                Diak d = new Diak(név, életkor, magasság, testsúly);

                list.Add(d);
            }
                
                    foreach (var diak in list) { Console.WriteLine(diak); }
                
                Console.WriteLine("3. feladat: Diákok száma: " + list.Count);
                Diak legmagasabb = list[0];
                foreach (var diak in list)
                {
                    if (diak.Magasság > legmagasabb.Magasság)
                    {
                        legmagasabb = diak;
                    }
                }
                    Console.WriteLine($"B. feladat: A legmagasabb diák: {legmagasabb.Név}, {legmagasabb.Magasság} cm");
                    foreach (var diak in list)
                    {
                        Console.WriteLine($"{diak.Név}: {diak.Bmi()}"); 
                    }
                    double atlag = 0;
                    foreach (var diak in list)
                    {
                        atlag += diak.Testsúly;
                    }
                    atlag /= list.Count;
                    Console.WriteLine($"d. feladat_ A diakok atlag testsulya: {atlag} kg");

            string fajlba = "Név;Bmi/n";
            foreach (var diak in list)
            {
                double magassagM = diak.Magasság / 100.0;
                double bmi = diak.Testsúly / (magassagM * magassagM);
                fajlba += $"{diak.Név};{bmi:F2}/n";
            }
            File.WriteAllText("egeszseges_diakok.txt", fajlba);
        }
            } 
        }
    

